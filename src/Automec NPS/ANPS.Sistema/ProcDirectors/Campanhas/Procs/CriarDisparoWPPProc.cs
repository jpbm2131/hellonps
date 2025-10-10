using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Sistema.Disparos;
using Newtonsoft.Json;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Campanhas
{
    internal class CriarDisparoWPPProc : DirectorProcessadorBase<CriarDisparoWPPProc.SkeletonObj, ResultSet>
    {
        private readonly int _ClienteID;
        private readonly int _OperadorID;
        private readonly string[] _Dados;
        private readonly int _CampanhaID;
        private readonly string _TemplateID;
        private readonly DateTime _Agendamento;


        internal class SkeletonObj : SkeletonBase
        {
            public CampanhaReg CampanhaReg { get; set; }
            public DisparoReg Disparo { get; set; }
            public EnvioReg[] Envios { get; set; }
        }


        public CriarDisparoWPPProc(Sistema Sistema, int ClienteID, int OperadorID, string[] Dados, int CampanhaID, string TemplateID, DateTime Agendamento) : base(Sistema, new SkeletonObj())
        {
            _ClienteID = ClienteID;
            _OperadorID = OperadorID;
            _Dados = Dados;
            _CampanhaID = CampanhaID;
            _TemplateID = TemplateID;
            _Agendamento = Agendamento;
        }

        #region Overrides of DirectorProcessadorBase<SkeletonObj,ResultSet>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {

            var Ret = new ResultSet();
            Ret.Adicionar("Disparo", new
            {
                Skeleton.Disparo.RegistroID
            });

            return new RetornoDeOperacao<ResultSet>(Ret);

        }

        #endregion

        public async Task CriarDisparo()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CriarDisparo));
            CheckExec(nameof(ValidarCampanha));

            var Reg = new DisparoReg()
            {
                CampanhaID = _CampanhaID,
                Agendamento = _Agendamento,
                OperadorID = _OperadorID,
                Criacao = DateTime.Now,
                Canal = CanaisDeDisparo.WHATS_FUSION,
                QuantDisparos = _Dados.Length,
                Status = StatusDeDisparos.AGENDADO,
                MetaDataCanal = ObterCanalMetaData(),
            };


            var Ret = await DServices.Campanhas.SalvarDisparo(Reg).IgnoreCtx();
            if (!Ret)
            {
                SetErro(new InvalidOperationException("Ocorreu um erro salvando o disparo", Ret.Exception));
                return;
            }

            Skeleton.Disparo = Ret.Retorno;


        }

        private string ObterCanalMetaData()
        {
            return JsonConvert.SerializeObject(new
            {
                TemplateID = _TemplateID,
            });

        }

        public async Task ValidarCampanha()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ValidarCampanha));

            var Campanha = await DServices.Campanhas.ObterCampanha(_CampanhaID).IgnoreCtx();
            if (Campanha is null)
            {
                SetErro(new NotFoundException("Campanha não encontrada"));
                return;
            }

            var CampClienteID = await DServices.Campanhas.ObterClienteIDDaCampanha(_CampanhaID).IgnoreCtx();

            if (CampClienteID != _ClienteID)
            {
                SetErro(new NotFoundException("Campanha não encontrada"), "A campanha pertence a outro cliente");
                return;
            }

            Skeleton.CampanhaReg = Campanha;

        }

        public async Task CriarEnviosDoDisparo()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CriarEnviosDoDisparo));
            CheckExec(nameof(CriarEnviosDoDisparo));

            var Dados = _Dados.Select(this.ConverterLinha);
            if (!Skeleton.EhValido) return;

            var Ret = await DServices.Campanhas.SalvarEnvios(Dados.ToArray()).IgnoreCtx();
            if (!Ret)
            {
                SetErro(new NotFoundException("Erro salvando os envios", Ret.Exception));
                return;
            }

            Skeleton.Envios = Ret.Retorno;

        }

        private EnvioReg ConverterLinha(string Linha)
        {
            if (!Skeleton.EhValido) return null;

            var Campos = Linha.Split(',');

            if (Campos.Length < 2)
            {
                SetErro(new InvalidOperationException("Dados inconsistentes ou fora do padrão"));
                return null;
            }

            string Variaveis = null;

            if (Campos.Length > 2)
            {
                Variaveis = string.Join(',', Campos.Skip(2));
            }

            var FoneCheck = ExtratorDeDados.ParseFone(Campos[1], out var Fone);
            if (!FoneCheck)
            {
                SetErro(FoneCheck.Exception);
                return null;
            }

            return new EnvioReg()
            {
                Destino = Fone,
                DisparoID = Skeleton.Disparo.RegistroID,
                Status = StatusDeEnvio.AGENDADO,
                Variaveis = Variaveis,
            };


        }


        public Task NotificarEmissor()
        {
            if (!Skeleton.EhValido) return Task.CompletedTask;

            return DServices.Campanhas.SetarDisparoCriado();
        }
    }
}
