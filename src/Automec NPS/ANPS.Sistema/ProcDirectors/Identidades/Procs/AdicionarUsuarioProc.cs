using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Lib.SvcsDedicados;
using ANPS.Shared.DTOs.Identidades;
using Pnukee.Framework.Net;
using Pnukee.TemplateParser;

namespace ANPS.Sistema.ProcDirectors.Identidades.Procs
{
    internal class AdicionarUsuarioProc : DirectorProcessadorBase<AdicionarUsuarioProc.SkeletonObj, ResultSet>
    {
        private readonly UsuarioData _UsuarioData;

        internal class SkeletonObj : SkeletonBase
        {
            public OperadorReg Usuario { get; set; }
            public EMail Email { get; set; }
        }

        public AdicionarUsuarioProc(Sistema Sistema, UsuarioData UsuarioData) : base(Sistema, new SkeletonObj())
        {
            _UsuarioData = UsuarioData ?? throw new ArgumentNullException(nameof(UsuarioData));
        }

        #region Overrides of DirectorProcessadorBase<SkeletonObj,ResultSet>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {
            return ObterResultadoAsync().GetAwaiter().GetResult();
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> ObterResultadoInternoAsync()
        {

            var Ret = new ResultSet();

            Ret.Adicionar("Operador", new
            {
                Skeleton.Usuario.RegistroID,
                Skeleton.Usuario.Nome,
                _UsuarioData.ClasseDeAcesso,
                Username = _UsuarioData.Username.ToLowerInvariant()
            });

            var RetEmail = await Sistema.EnviarEmail(Skeleton.Email).IgnoreCtx();
            if (!RetEmail) Log.Warning(RetEmail.Exception, "Ocorreu um erro ao enviar o e-mail de boas vindas para o usuário");

            return new RetornoDeOperacao<ResultSet>(Ret);
        }

        #endregion

        public async Task ValidarUsername()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ValidarUsername));
            //CheckExec(nameof());

            var UsernameCheck = await Sistema.Services.Identidades.ValidarUsernameUnico(_UsuarioData.ClienteID, _UsuarioData.Username, 0);
            if (UsernameCheck != ExclusividadesUsername.UNICO) SetErro(new InvalidOperationException("Username indisponível para uso"));

        }

        public async Task SalvarNovoUsuario()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(SalvarNovoUsuario));
            CheckExec(nameof(ValidarUsername));

            var Ret = await DServices.Identidades.SalvarOperador(_UsuarioData.ToOperadorReg()).IgnoreCtx();
            if (!Ret)
            {
                SetErro("Ocorreu um erro no processo de salvar o operador", Ret.Exception);
                return;
            }

            Skeleton.Usuario = Ret.Retorno;
        }

        public async Task CriarContaDeUsuario()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CriarContaDeUsuario));
            CheckExec(nameof(SalvarNovoUsuario));

            var Ret = await DServices.Identidades.CriarContaDeOperador(_UsuarioData.ToContaReg(Skeleton.Usuario.RegistroID)).IgnoreCtx();
            if (!Ret) SetErro("Ocorreu um erro criando a conta do operador", Ret.Exception);
        }

        public async Task AssociarUsuarioCliente()
        {

            if (!Skeleton.EhValido) return;
            SetExec(nameof(AssociarUsuarioCliente));
            CheckExec(nameof(SalvarNovoUsuario));

            var Ret = await DServices.Identidades.AssociarOperadorAoCliente(_UsuarioData.ToVinculoReg(Skeleton.Usuario.RegistroID)).IgnoreCtx();
            if (!Ret) SetErro("Ocorreu um erro associando o operado ao cliente", Ret.Exception);

        }

        public void EnviarEmailInicial()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(EnviarEmailInicial));
            CheckExec(nameof(AssociarUsuarioCliente));

            var Params = new
            {
                APPNome = Sistema.Configs.AppNome,
                APPUrl = Sistema.Configs.Gerais.AppUrl,
                Username = _UsuarioData.Username.ToLowerInvariant().Trim(),
                Nome = _UsuarioData.Nome.PCase()
            };

            var EmailBody = TemplateParser.Parse(Properties.Resources.email_boas_vindas_template, new ParserData(Params), new ParserConfigs() { PermitirVariaveisInexistentes = false });

            var Envelope = new MailEnvelope()
            {
                Assunto = $"Acesso ao sistema {Sistema.Configs.AppNome}",
                Destino = new System.Net.Mail.MailAddress(_UsuarioData.Username.ToLowerInvariant().Trim(), _UsuarioData.Nome),
            };

            var Conteudo = new MailConteudo()
            {
                Body = EmailBody
            };


            Skeleton.Email = new EMail()
            {
                Envelope = Envelope,
                Conteudo = Conteudo
            };

        }


    }
}
