using System.Net.Mail;
using System.Text;
using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Lib.SvcsDedicados;
using ANPS.Shared.DTOs.Auth;
using ANPS.Shared.DTOs.Identidades;
using ANPS.Shared.Sessao;
using Pnukee.Framework.Net;
using Pnukee.TemplateParser;

namespace ANPS.Sistema.ProcDirectors.Identidades.Procs
{
    internal class ResetSenhaProc : DirectorProcessadorBase<ResetSenhaProc.SkeletonObj, ResultSet>
    {
        private readonly int _OperadorID;
        private readonly int _SolicitanteID;
        private readonly int _ClienteID;

        internal class SkeletonObj : SkeletonBase
        {
            public ClassesDeAcesso ClasseSolicitante { get; set; }
            public ContaDeOperadorReg ContaOperador { get; set; }
            public OperadorReg Solicitante { get; set; }
        }

        public ResetSenhaProc(Sistema Sistema, int OperadorID, int SolicitanteID, int ClienteID) : base(Sistema, new SkeletonObj())
        {
            _OperadorID = OperadorID;
            _SolicitanteID = SolicitanteID;
            _ClienteID = ClienteID;
        }

        #region Overrides of DirectorProcessadorBase<SkeletonObj,bool>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {
            var Ret = new ResultSet();
            Ret.Adicionar("Username", Skeleton.ContaOperador.Username);

            return new RetornoDeOperacao<ResultSet>(Ret);

        }

        #endregion

        public async Task ValidarSolicitante()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ValidarSolicitante));

            Skeleton.Solicitante = await DServices.Identidades.ObterOperador(_SolicitanteID).IgnoreCtx();
            if (Skeleton.Solicitante is null)
            {
                SetErro(new InvalidOperationException("Solicitante inválido"));
                return;
            }

            var Associacao = await DServices.Identidades.ObterAssociacaoOperadorReg(_SolicitanteID, _ClienteID);
            if (Associacao is null)
            {
                SetErro(new InvalidOperationException("Solicitante inválido"));
                return;
            }

            if (Associacao.AssociacaoBloqueada)
            {
                SetErro(new InvalidOperationException("Associação bloqueada"));
                return;
            }

            Skeleton.ClasseSolicitante = Associacao.ClassesDeAcesso;

        }

        public async Task CarregarOperador()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarOperador));
            CheckExec(nameof(ValidarSolicitante));

            Skeleton.ContaOperador = await DServices.Identidades.ObterContaDeOperador(_OperadorID).IgnoreCtx();
            if (Skeleton.ContaOperador is null)
            {
                SetErro(new NotFoundException("Operador não encontrado"));
                return;
            }

            var Associacao = await DServices.Identidades.ObterAssociacaoOperadorReg(_OperadorID, _ClienteID);
            if (Associacao is null)
            {
                SetErro(new NotFoundException("Operador não encontrado"));
                return;
            }

            if (Associacao.ClassesDeAcesso >= Skeleton.ClasseSolicitante)
            {
                SetErro(new InvalidOperationException("O reset de senha só é permitido para operadores com classe de acesso inferior ao operador atual."));
            }

        }

        public async Task AlterarSenha()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(AlterarSenha));
            CheckExec(nameof(CarregarOperador));

            Skeleton.ContaOperador.Senha = Skeleton.ContaOperador.Username;
            Skeleton.ContaOperador.AuthFlags = AutenticacaoFlags.REQUER_TROCAR_SENHA;

            var Ret = await DServices.Identidades.AlterarContaDeOperador(Skeleton.ContaOperador);
            if (!Ret) SetErro(new InvalidOperationException("Não foi possivel alterar a senha", Ret.Exception));

        }

        public async Task EnviarEmail()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(EnviarEmail));
            CheckExec(nameof(AlterarSenha));
            CheckExec(nameof(ValidarSolicitante));

            var EmailObj = new EMail
            {
                Envelope = new MailEnvelope()
                {
                    Assunto = "Sua senha foi resetada",
                    Destino = new MailAddress(Skeleton.ContaOperador.Username),
                },
                Conteudo = new MailConteudo()
                {
                    Body = MontarConteudoDeEmail(),
                }
            };

            await Sistema.EnviarEmail(EmailObj).IgnoreCtx();
        }

        private string MontarConteudoDeEmail()
        {
            var Dados = new ParserData(new
            {
                NomeSolicitante = Skeleton.Solicitante.Nome,
                Data = DateTime.Now.ToString("g"),
                APPNome = Sistema.Configs.AppNome,
                APPUrl = Sistema.Configs.Gerais.AppUrl,
                Skeleton.ContaOperador.Username
            });

            try
            {
                return TemplateParser.Parse(Encoding.UTF8.GetString(Properties.Resources.email_reset), Dados, new ParserConfigs() { PermitirVariaveisInexistentes = false });
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }



        }
    }
}
