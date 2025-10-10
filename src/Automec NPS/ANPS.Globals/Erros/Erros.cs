using Pnukee.Framework.Net;

namespace ANPS.Globals.Erros
{
    public static class SiteErros
    {
        //############# ERROS 400
        public const int BAD_REQUEST = 400;
        public const int CODE_SELO_INVALIDO = 4000;

        /// <summary>
        /// Foi solicitado um pré cadastro porem é localizador é inválido
        /// </summary>
        public const int LOCALIZADOR_PC_INVALIDO = 4001;
        /// <summary>
        /// Foi solicitado um pré cadastro porem o hash de validação não foi informado ou é inválido;
        /// </summary>
        public const int HASH_PC_INVALIDO = 4002;
        /// <summary>
        /// De alguma forma foi tentado o cadastro com um e-mail duplicado
        /// </summary>

        public const int EMAIL_UNICO_DUPLICADO = 4003;

        /// <summary>
        /// O email informado para validação não possui código disponível para validar. Pode ter expirado
        /// </summary>
        public const int EMAIL_VALID_EMAIL_INVALIDO = 4004;

        public const int EMAIL_VALID_CODE_INVALIDO = 4005;
        public const int FONE_UNICO_DUPLICADO = 4006;
        public const int FONE_NAO_CELULAR = 4007;
        public const int FONE_VALID_CODE_INVALIDO = 4008;
        public const int FONE_VALID_KEY_INVALIDO = 4009;


        /// <summary>
        /// O telefone informado para validação não possui código disponível para validar. Pode ter expirado
        /// </summary>
        public const int FONE_VALID_FONE_INVALIDO = 40010;

        /// <summary>
        /// Inconsistência na palavra única
        /// </summary>
        public const int PALAVRA_UNICA_INVALIDA = 40011;

        public const int CATEGORIA_REQUERIDA = 40012;
        public const int CATEGORIA_INVALIDA = 40013;
        public const int METODO_RECSENHA_INDISPONIVEL = 40014;
        public const int CODE_REC_SENHA_INVALIDO = 40015;
        public const int CODE_REC_SENHA_INEXISTENTE = 40016;
        public const int AUTO_PONTUACAO = 40017;
        public const int INTERATIVIDADE_EXCESSIVA = 40018;
        public const int RECURSO_DUPLICADO_NAO_PERMITIDO = 40019;

        //############# ERROS 401

        public const int AUTENTICACAO_REQUERIDA = 401;
        public const int USERNAME_INVALIDO = 4010;
        public const int SENHA_INVALIDA = 4011;
        public const int USUARIO_BLOQUEADO = 4012;
        public const int SID_NOT_FOUND = 4013;

        //############# ERROS 403
        /// <summary>
        /// Algum código de validação de segurança não passou na regra de validação
        /// </summary>
        public const int SEC_VALIDACAO_ERRO = 4030;

        public const int RELATOS_2_X_1_NIVEL_0 = 4031;
        public const int RELATOS_1_X_1_NIVEL_1 = 4032;
        public const int RELATO_UNICO = 4033;
        public const int SEM_PERMISSAO = 4035;
        public const int NAO_DONO = 4036;

        //############# ERROS 404
        public const int NOT_FOUND = 4040;


        //############# ERROS 500
        public const int SERVER_ERROR = 500;
        public const int CRIANDO_SESSAO = 504011;
        public const int PERSISTINDO_SESSAO = 504012;
        public const int API_PROTO_ERRO = 5000;                                             //<=====

        /// <summary>
        /// Ocorreu um erro transformando um pré cadastro em cadasto
        /// </summary>
        public const int ERRO_PC_CAD = 5001;
        public const int REDUTO_INDISPONIVEL = 5002;
        /// <summary>
        /// Foi encontrada duplicidade no código de recuperação de senha
        /// </summary>
        public const int COD_RECSENHA_DUPLICADO = 5003;



        public const int NOT_IMPLEMENTED = 50010;

        //############# ERROS 600
        /// <summary>
        /// Foi especificado um template que não foi definido para envio de e-mail
        /// </summary>
        public const int TEMPLATE_EMAIL_INVALIDO = 6000;

        /// <summary>
        /// Apesar do template de email ser válido, não foi possível enviar por nenhum gateway
        /// </summary>
        public const int EMAIL_GATEWAYS_FAIL = 6001;

        /// <summary>
        /// Houve falha de envio em todos os Gateways SMS
        /// </summary>
        public const int SMS_GATEWAYS_FAIL = 6002;

        public const int MULTIPLOS_ERROS = 6003;
        public const int REFRESHTOKEN_CRYPTO_INVALIDO = 6004;
        public const int REFRESHTOKEN_SEGMENTO_INVALIDO = 6005;
        public const int REFRESHTOKEN_ERRO_PARSEANDO = 6006;

        /// <summary>
        /// O token não tem o mínimo de caracteres necessários
        /// </summary>
        public const int TOKEN_MIN_LEN = 6007;

        public const int TOKEN_SEGMENTO_INVALIDO = 6008;
        public const int TOKEN_ERRO_PARSEANDO = 6009;
        /// <summary>
        /// A sessaoid do refresh token deve ser a mesma do token na troca (exchange)
        /// </summary>
        public const int REFRESHTOKEN_SESSAO_DIFERE = 6010;

        public const int REFRESHTOKEN_EXPIRADO = 6011;
        public const int EXCHANGE_ERRO_GERANDO_TOKEN = 6012;
        public const int FLOOD_DETECTADO = 6013;



        /// <exclude />
        public static readonly Dictionary<int, ErroInfo> ErrosDic = new()
        {
            {BAD_REQUEST, new (BAD_REQUEST, "Requisição inválida", 400, "Verifique os campos com erros e refaça a solicitação, atendendo aos requisitos especificados." ) },
            {CODE_SELO_INVALIDO, new (CODE_SELO_INVALIDO, "Código de selo inválido", 400, "Certifique-se que o código do selo é um código válido." ) },
            {USERNAME_INVALIDO, new (USERNAME_INVALIDO, "Credenciais inválidas", 401, "Username ou senha inválido." ) },
            {SENHA_INVALIDA, new (SENHA_INVALIDA, "Credenciais inválidas", 401 , "Username ou senha inválido.") },
            {USUARIO_BLOQUEADO, new (USUARIO_BLOQUEADO, "Usuário bloqueado", 401, "O usuário foi bloqueado administrativamente, entre em contato com o suporte técnico para mais detalhes." ) },
            {SERVER_ERROR, new (SERVER_ERROR, "Não foi possível completar a operação. Erro Interno", 500 ) },
            {CRIANDO_SESSAO, new (CRIANDO_SESSAO, "Não foi possível completar a operação. Erro Interno", 500, "Ocorreu um erro criando a sessão do usuário." ) },
            {PERSISTINDO_SESSAO, new (PERSISTINDO_SESSAO, "Não foi possível completar a operação. Erro Interno", 500, "Ocorreu um erro persitindo a sessão do usuário." ) },
            {API_PROTO_ERRO, new (API_PROTO_ERRO, "Protocolo de comunicação inválido", 500, "O protocolo de comunicação da API não corresponde a um protocolo de comunicação válido." ) },
            {HASH_PC_INVALIDO, new (HASH_PC_INVALIDO,  "Parâmetro inválido", 400 ) },
            {EMAIL_UNICO_DUPLICADO, new (EMAIL_UNICO_DUPLICADO,  "O e-mail já está em uso", 400, "O e-mail já está sendo utilizado por outro usuário." ) },
            {TEMPLATE_EMAIL_INVALIDO, new (TEMPLATE_EMAIL_INVALIDO,  "Ocorreu um erro no envio de e-mail", 500) },
            {LOCALIZADOR_PC_INVALIDO, new (LOCALIZADOR_PC_INVALIDO, "Parâmetro inválido", 400 ) },
            {EMAIL_VALID_CODE_INVALIDO, new (EMAIL_VALID_CODE_INVALIDO, "Código inválido", 400 ) },
            {SEC_VALIDACAO_ERRO, new (SEC_VALIDACAO_ERRO, "Erro de validação de segurança", 403 ) },
            {FONE_UNICO_DUPLICADO, new (FONE_UNICO_DUPLICADO, "O telefone já está em uso", 400, "O telefone informado já está sendo utilizado por outro usuári da aplicação." ) },
            {FONE_NAO_CELULAR, new (FONE_NAO_CELULAR, "O telefone não é um dispositívo móvel", 400 ) },
            {EMAIL_GATEWAYS_FAIL, new (EMAIL_GATEWAYS_FAIL, "Ocorreu um erro no envio da mensagem de e-mail", 500, "Houve falha no gateway de e-mail." ) },
            {SMS_GATEWAYS_FAIL, new (SMS_GATEWAYS_FAIL, "Ocorreu um erro no envio da mensagem de SMS", 500, "Houve falha no gateway de SMS." ) },
            {FONE_VALID_KEY_INVALIDO, new (FONE_VALID_KEY_INVALIDO, "Código de segurança inválido", 400, "O código informado para confirmação do telefone é inválido." ) },
            {EMAIL_VALID_EMAIL_INVALIDO, new (EMAIL_VALID_EMAIL_INVALIDO, "Falha de validação", 400 ,"O código informado para confirmação do e-mail é inválido.") },
            {FONE_VALID_FONE_INVALIDO, new (FONE_VALID_FONE_INVALIDO, "Falha de validação", 400, "Houve falha na validação do telefone" ) },
            {MULTIPLOS_ERROS, new (MULTIPLOS_ERROS, "Múltiplos Erros", 500 ) },
            {ERRO_PC_CAD, new (ERRO_PC_CAD, "Ocorreu um erro no processo de cadastro", 500 ) },
            {SID_NOT_FOUND, new (SID_NOT_FOUND, "SID não localizado", 401 ) },
            {NOT_FOUND, new (NOT_FOUND, "Objeto não encontrado", 404 ) },
            {REFRESHTOKEN_CRYPTO_INVALIDO, new (REFRESHTOKEN_CRYPTO_INVALIDO, "Refresh token inválido", 400 ) },
            {REFRESHTOKEN_SEGMENTO_INVALIDO, new (REFRESHTOKEN_SEGMENTO_INVALIDO, "Refresh token inválido", 400 ) },
            {REFRESHTOKEN_ERRO_PARSEANDO, new (REFRESHTOKEN_ERRO_PARSEANDO, "Refresh token inválido", 400 ) },
            {TOKEN_SEGMENTO_INVALIDO, new (TOKEN_SEGMENTO_INVALIDO, "Token inválido", 400 ) },
            {TOKEN_ERRO_PARSEANDO, new (TOKEN_ERRO_PARSEANDO, "Token inválido", 400 ) },
            {TOKEN_MIN_LEN, new (TOKEN_MIN_LEN, "Token inválido", 400 ) },
            {FONE_VALID_CODE_INVALIDO, new (FONE_VALID_CODE_INVALIDO, "Refresh token com segmento inválido", 400 ) },
            {REFRESHTOKEN_EXPIRADO, new (REFRESHTOKEN_EXPIRADO, "Refresh  Token expirado", 400 ) },
            {EXCHANGE_ERRO_GERANDO_TOKEN, new (EXCHANGE_ERRO_GERANDO_TOKEN, "Ocorreu um erro gerando o novo token", 500 ) },
            {REFRESHTOKEN_SESSAO_DIFERE, new (REFRESHTOKEN_SESSAO_DIFERE, "Refresh token incompatível com o token", 400 ) },
            {REDUTO_INDISPONIVEL, new (REDUTO_INDISPONIVEL, "Não foi possível determinar o reduto", 500 ) },
            {AUTENTICACAO_REQUERIDA, new (AUTENTICACAO_REQUERIDA, "Autenticação Requerida", 401 ) },
            {FLOOD_DETECTADO, new (FLOOD_DETECTADO, "Flood de interação detectado", 429 ) },
            {PALAVRA_UNICA_INVALIDA, new (PALAVRA_UNICA_INVALIDA, "Palavra única inválida", 400 ) },
            {CATEGORIA_REQUERIDA, new (CATEGORIA_REQUERIDA, "Categoria requerida", 400, "Uma categoria deve ser especificada" ) },
            {COD_RECSENHA_DUPLICADO, new (COD_RECSENHA_DUPLICADO, "Erro interno", 500, "Inconsistência no código de recuperação de senha" ) },
            {METODO_RECSENHA_INDISPONIVEL, new (METODO_RECSENHA_INDISPONIVEL, "Método de recuperação indisponível", 400, "O método de recuperação de senha solicitado não está disponível para o usuário" ) },
            {CODE_REC_SENHA_INVALIDO, new (CODE_REC_SENHA_INVALIDO, "Código inválido", 400, "O código fornecido não é válido" ) },
            {CODE_REC_SENHA_INEXISTENTE, new (CODE_REC_SENHA_INEXISTENTE, "Código de identificação inválido", 400, "O código de identificação fornecido não é válido" ) },
            {RELATOS_2_X_1_NIVEL_0, new (RELATOS_2_X_1_NIVEL_0, "É necessário criar 2 relatos positivos para criar 1 relato negativo", 403, "É necessário criar 2 relatos positivos para criar 1 relato negativo" ) },
            {RELATOS_1_X_1_NIVEL_1, new (RELATOS_1_X_1_NIVEL_1, "É necessário criar 1 relato positivo para poder criar 1 relato negativo", 403, "É necessário criar 1 relato positivo para poder criar 1 relato negativo" ) },
            {RELATO_UNICO, new (RELATO_UNICO, "O usuário já possui um relato aberto aguardando publicação", 403, "Já existe um relato aguardando publicação." ) },
            {SEM_PERMISSAO, new (SEM_PERMISSAO, "Nível inferior ao requerido", 403, "O nível do usuário é abaixo do nível requerido." ) },
            {AUTO_PONTUACAO, new (AUTO_PONTUACAO, "Auto pontuação não permitida", 400, "A auto pontuação não é permitida." ) },
            {NAO_DONO, new (NAO_DONO, "Operação permitida apenas ao dono do recurso", 403, "Operação permitida apenas ao dono do recurso." ) },
            {RECURSO_DUPLICADO_NAO_PERMITIDO, new (RECURSO_DUPLICADO_NAO_PERMITIDO, "Tentativa de cadastro de recurso único em duplicidade", 400, "Não é possível criar duplicidade do registro único." ) },
            {CATEGORIA_INVALIDA, new (CATEGORIA_REQUERIDA, "Categoria inválida", 400, "A categoria informada é inválida" ) },

        };

    }

    public class ErroInfo : IErrorInfo
    {
        public ErroInfo(int Codigo) : this(Codigo, SiteErros.ErrosDic[Codigo].Titulo, SiteErros.ErrosDic[Codigo].HttpStatus)
        {

        }

        internal ErroInfo(int Codigo, string Titulo, int HttpStatus, string Detalhes = null, string ErroInfoEndPoint = null)
        {
            this.Codigo = Codigo;
            this.Titulo = Titulo;
            this.HttpStatus = HttpStatus;
            this.Detalhes = Detalhes;
            if (!ErroInfoEndPoint.IsNullOrEmpty()) this.ErroInfoEndPoint = new Uri(ErroInfoEndPoint);

        }

        public int Codigo { get; }
        public string Titulo { get; }
        public int HttpStatus { get; }
        public string Detalhes { get; }
        public Uri ErroInfoEndPoint { get; }
    }
}
