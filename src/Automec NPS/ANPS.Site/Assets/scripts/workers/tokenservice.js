const TokenService = function (ExchangeTokenAntecipacaoIntervaloMs = 10000) {

    const TIMER_NAME = 'ExchangeToken';
    const LOCAL_STORAGE_KEY = 'Tokens';

    let _TokensData = null;
    let _ProximoExchange = null;
    let _AtualizandoToken = false;
    let _RetentativasCount = 0;

    const Me = {

        GerenciarTokens: (TokensData) => {

            if (!Me.ValidarTokens(TokensData)) {
                _TokensData = null;
                localStorage.removeItem(LOCAL_STORAGE_KEY);
                document.cookie = '@@@TOKEN_NOME@@@=; expires=Thu, 01 Jan 1970 00:00:01 GMT;';
                return;
            }

            localStorage.setItem(LOCAL_STORAGE_KEY, JSON.stringify(TokensData));
            _TokensData = TokensData;

            if (new Date(TokensData.tokenExpiracao) < new Date()) {
                console.log('Token Expirado!');
                _ProximoExchange = new Date();
                return;
            }

            var Expiracao = new Date(TokensData.refreshTokenExpiracao);
            var CookieVal = encodeURIComponent(TokensData.token) + '; expires=' + Expiracao.toUTCString() + "; path=/; domain=" + '.' + location.hostname.split('.').slice(1).join('.');

            if (!Me.CheckCookieExiste()) {
                window.location.reload();
            };

            document.cookie = `@@@TOKEN_NOME@@@=${CookieVal}`;
            _ProximoExchange = new Date(new Date(TokensData.tokenExpiracao) - ExchangeTokenAntecipacaoIntervaloMs);

        },
        CheckCookieExiste: () => {
            const CkNome = '@@@TOKEN_NOME@@@=';
            const DecodedCookie = decodeURIComponent(document.cookie);
            const Cookies = DecodedCookie.split(';');
            for (let i = 0; i < Cookies.length; i++) {
                let Ck = Cookies[i];
                while (Ck.charAt(0) === ' ') {
                    Ck = Ck.substring(1);
                }
                if (Ck.indexOf(CkNome) === 0) {
                    return true;
                }
            }

            return false;
        },
        ValidarTokens: (Tokens) => {

            if (!Tokens) return Me.LogValidacaoErro('Objeto de Tokens nulo ou inválido');
            if (!Tokens.token || Tokens.token.length === 0) return Me.LogValidacaoErro('Token nulo ou vazio');
            if (!Tokens.refreshToken || Tokens.refreshToken.length === 0) return Me.LogValidacaoErro('RefreshToken nulo ou vazio');

            if (!Tokens.tokenExpiracao) return Me.LogValidacaoErro('Expiração de token não informada ou nula');
            if (isNaN(new Date(Tokens.tokenExpiracao))) return Me.LogValidacaoErro('Data de expiração do token inválida');
            //if (new Date(Tokens.tokenExpiracao) <= new Date()) return Me.LogValidacaoErro('A data de expiração do token já expirada');

            if (!Tokens.refreshTokenExpiracao) return Me.LogValidacaoErro('Expiração do RefreshToken não informada ou nula');
            if (isNaN(new Date(Tokens.refreshTokenExpiracao))) return Me.LogValidacaoErro('Data de expiração do RefreshToken inválida');
            if (new Date(Tokens.refreshTokenExpiracao) <= new Date()) return Me.LogValidacaoErro('A data de expiração do RefreshToken já expirada');

            return true;

        },
        LogValidacaoErro: (Mensagem) => {
            console.error('Validação de Token Error: ' + Mensagem);
            return false;
        },
        OnTimerTick: (e) => {


            if (e.Nome !== TIMER_NAME) return;
            if (!_TokensData) return;
            if (!_ProximoExchange) return;
            if (new Date() < _ProximoExchange) return;
            if (_AtualizandoToken) return;

            Me.ExchangeToken(_TokensData);

        },
        LoadToken: () => {

            const CurToken = localStorage.getItem(LOCAL_STORAGE_KEY);
            if (!CurToken) return;

            const CurTokens = JSON.parse(CurToken);

            CurTokens.tokenExpiracao = new Date(CurTokens.tokenExpiracao);
            CurTokens.refreshTokenExpiracao = new Date(CurTokens.refreshTokenExpiracao);

            if (!CurTokens.refreshTokenExpiracao) {
                Me.DestruirDados();
                return;
            }

            if (isNaN(new Date(CurTokens.refreshTokenExpiracao))) {
                Me.DestruirDados();
                return;
            }

            if (CurTokens.refreshTokenExpiracao <= new Date()) {
                Me.DestruirDados();
                return;
            }

            if (CurTokens.expiracao <= (new Date(new Date() - ExchangeTokenAntecipacaoIntervaloMs))) {
                Me.ExchangeToken(CurToken);
                return;
            }

            Me.GerenciarTokens(CurTokens);
        },
        ExchangeToken: (TokensData) => {

            _AtualizandoToken = true;

            console.log('Aplicando Exchange');

            var Token = encodeURIComponent(TokensData.token);
            var RToken = encodeURIComponent(TokensData.refreshToken);

            const EndPoint = `/v1/auth/exchangetoken?token=${Token}&refreshtoken=${RToken}`;

            JSCore.API.Get(EndPoint,
                null,
                null,
                (sucesso, dados) => {

                    _AtualizandoToken = false;

                    if (!sucesso) {

                        _ProximoExchange = new Date(new Date(TokensData.tokenExpiracao) - ExchangeTokenAntecipacaoIntervaloMs / 2);

                        console.error('Ocorreu um erro atualizando o Token');
                        if (_RetentativasCount >= 1) Me.DestruirDados();
                    }

                    _RetentativasCount = 0;

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    Me.GerenciarTokens(dados);
                    console.log('Proximo Exchange: ', _ProximoExchange);

                });


        },
        ObterToken: () => {

            const CurToken = localStorage.getItem(LOCAL_STORAGE_KEY);
            if (!CurToken) return null;

            const CurTokens = JSON.parse(CurToken);
            _TokensData = CurTokens;

            return CurTokens.token;

        },
        DestruirDados: () => {
            _TokensData = null;
            localStorage.removeItem(LOCAL_STORAGE_KEY);
        }

    }

    const GlobalTimer = new InterTabsTimers();
    GlobalTimer.InitTimer(5000, TIMER_NAME);
    GlobalTimer.OnTimer(Me.OnTimerTick);

    Me.LoadToken();

    return {
        GerenciarTokens: Me.GerenciarTokens,
        ObterToken: Me.ObterToken,
        SyncToken: Me.LoadToken
    }


}