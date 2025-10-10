using System.Text.RegularExpressions;
using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Sistema.Disparos;
using Microsoft.AspNetCore.Http;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Campanhas
{
    internal class AnalisarDisparoWPPProc : DirectorProcessadorBase<AnalisarDisparoWPPProc.SkeletonObj, ResultSet>
    {
        private readonly int _ClienteID;
        private readonly IFormFile _ArquivoDados;
        private readonly string _TipoArquivo;
        private readonly string _TemplateID;

        internal class SkeletonObj : SkeletonBase
        {
            public TemplateWPP Template { get; set; }
            public LinhaDeDado[] LinhasDeDados { get; set; }
            public List<LinhaDeDado> LinhasValidas { get; set; }
            public List<LinhaDeDado> LinhasInvalidas { get; set; }
        }
        public AnalisarDisparoWPPProc(Sistema Sistema, int ClienteID, IFormFile ArquivoDados, string TipoArquivo, string TemplateID) : base(Sistema, new SkeletonObj())
        {
            _ClienteID = ClienteID;
            _ArquivoDados = ArquivoDados;
            _TipoArquivo = TipoArquivo;
            _TemplateID = TemplateID;
        }


        #region Overrides of DirectorProcessadorBase<SkeletonObj,ResultSet>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {

            var Ret = new ResultSet();

            var RegistrosValidos = Skeleton.LinhasValidas.Select(X => X.ToCSV()).ToArray();
            var RegistrosInvalidos = Skeleton.LinhasInvalidas.Where(X => !X.EhLinhaVazia && !X.Valida).Select(X => X.ToCSV()).ToArray();
            var LinhasVazias = Skeleton.LinhasInvalidas.Count(X => X.EhLinhaVazia);

            Ret.Adicionar("LinhasValidas", RegistrosValidos);
            Ret.Adicionar("LinhasInvalidas", RegistrosInvalidos);
            Ret.Adicionar("QuantValidas", RegistrosValidos.Length);
            Ret.Adicionar("QuantInvalidas", RegistrosInvalidos.Length);
            Ret.Adicionar("QuantVazias", LinhasVazias);

            return new RetornoDeOperacao<ResultSet>(Ret);
        }

        #endregion

        public async Task CarregarTemplate()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarTemplate));

            Skeleton.Template = (await DServices.Campanhas.ObterTemplatesDoCache(_ClienteID).IgnoreCtx())
                .FirstOrDefault(X => X.GatewayTemplateID.Equals(_TemplateID));

            if (Skeleton.Template is null) SetErro(new NotFoundException("Template não encontrado"));

        }

        public async Task ParserArquivoDeDados()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ParserArquivoDeDados));

            var Extrator = new ExtratorDeDados(this.Log);
            var Ret = await Extrator.ExtrairDados(_ArquivoDados, _TipoArquivo).IgnoreCtx();
            if (!Ret)
            {
                SetErro(Ret.Exception);
                return;
            }

            Skeleton.LinhasDeDados = Ret.Retorno;
            Skeleton.LinhasValidas = Skeleton.LinhasDeDados.Where(X => X.Valida).ToList();
            Skeleton.LinhasInvalidas = Skeleton.LinhasDeDados.Where(X => !X.Valida).ToList();

            if (!Skeleton.LinhasValidas.Any()) SetErro(new InvalidOperationException("Não há registros válidos no arquivo"));

        }

        public void ValidarDadosPeloTemplate()
        {
            if (!Skeleton.EhValido) return;

            SetExec(nameof(ValidarDadosPeloTemplate));
            CheckExec(nameof(ParserArquivoDeDados));

            var TemplateRef = Skeleton.Template.DadosTemplate.Ate("|", true, ExceptionSeReferenciaInvalida: false);

            var Rgx = new Regex(@"\{\{\d+\}\}");
            var QuantVars = Rgx.Matches(TemplateRef).Count;

            foreach (LinhaDeDado Linha in Skeleton.LinhasValidas)
            {
                if (Linha.Variaveis.Length != QuantVars)
                {
                    Linha.Invalidar("A quantidade de variáveis disponíveis é diferente da quantidade de variáveis exigidas pelo template");
                }
            }

            Skeleton.LinhasInvalidas.AddRange(Skeleton.LinhasValidas.Where(X => !X.Valida));
            Skeleton.LinhasValidas.RemoveAll(X => !X.Valida);

            if (!Skeleton.LinhasValidas.Any()) SetErro(new InvalidOperationException("Não há registros válidos no arquivo"));
        }

        public void RemoverDuplicidades()
        {

            if (!Skeleton.EhValido) return;

            SetExec(nameof(RemoverDuplicidades));
            CheckExec(nameof(ValidarDadosPeloTemplate));


            var Duplicados = Skeleton.LinhasValidas
                .GroupBy(x => x.Telefone)
                .SelectMany(g => g.Skip(1))
                .ToList();

            // chama o método em cada duplicado
            Duplicados.ForEach(X => X.InvalidarDuplicado());

            // adiciona à lista de inválidas
            Skeleton.LinhasInvalidas.AddRange(Duplicados);

            Skeleton.LinhasValidas = Skeleton.LinhasValidas
                .GroupBy(X => X.Telefone)
                .Select(X => X.First())
                .ToList();
        }
    }
}
