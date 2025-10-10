using System.Text;
using ANPS.Lib.Extensoes;
using ANPS.Lib.Loggers;
using Microsoft.AspNetCore.Http;
using Pnukee.Framework.Net;
using Serilog;

namespace ANPS.Sistema.Disparos
{
    internal class ExtratorDeDados
    {

        private const string DDDS = "11,12,13,14,15,16,17,18,19,21,22,24,27,28,31,32,33,34,35,37,38,41,42,43,44,45,46,47,48,49,51,53,54,55,61,62,63,64,65,66,67,68,69,71,73,74,75,77,79,81,82,83,84,85,86,87,88,89,91,92,93,94,95,96,97,98,99";
        private static readonly string[] _DDDs = DDDS.Split(',');

        public ExtratorDeDados(ILogger Logger)
        {
            this.Log = Logger.CriarContexto("Extrator De Dados");
        }

        public ILogger Log { get; }

        public Task<RetornoDeOperacao<LinhaDeDado[]>> ExtrairDados(IFormFile ArquivoDados, string TipoArquivo)
        {
            try
            {

                return (TipoArquivo.ToUpperInvariant()) switch
                {
                    "CSV" => ConverterCSV(ArquivoDados),
                    "XLSX" => ConverterXLS(ArquivoDados),
                    "XLS" => ConverterXLS(ArquivoDados),
                    _ => throw new InvalidOperationException("Tipo de dados não suportado")
                };

            } catch (Exception Ex)
            {
                return Task.FromResult(new RetornoDeOperacao<LinhaDeDado[]>(new InvalidOperationException("Ocorreu um erro parseando os dados", Ex)));
            }

        }

        private async Task<RetornoDeOperacao<LinhaDeDado[]>> ConverterXLS(IFormFile ArquivoDados)
        {
            using var DSXls = new XLSDataPackSource(await ArquivoDados.ObterMemoryStreamAsync().IgnoreCtx(), this.Log);
            var Dados = await DSXls.ObterListaCarregadaAsync((_) => new DataPackAdapter());

            var SB = new StringBuilder();
            foreach (DataPackAdapter Dado in Dados)
            {
                SB.AppendLine(Dado.ToCSV());
            }

            return ConverterCSV(SB.Length > 0 ? SB.ToString()[..^1] : SB.ToString(), false);
        }

        private async Task<RetornoDeOperacao<LinhaDeDado[]>> ConverterCSV(IFormFile ArquivoDados)
        {
            return ConverterCSV(await ArquivoDados.ObterStringAsync().IgnoreCtx(), true);
        }

        private RetornoDeOperacao<LinhaDeDado[]> ConverterCSV(string StrDados, bool EhCSVNativo)
        {
            if (StrDados.IsNullOrEmpty()) return new RetornoDeOperacao<LinhaDeDado[]>(new ArquivoVazioException());

            var Linhas = StrDados.Split("\n").Select(X => X.EndsWith("\r") ? X[..^1].Trim() : X.Trim()).ToArray();

            var Idx = 0;

            if (!EhCSVNativo) Idx++;

            var ColLinhas = new List<LinhaDeDado>();

            foreach (var Linha in Linhas)
            {
                Idx++;

                //Checa se a linha á vazia.
                if (Linha.Trim().IsNullOrEmpty() || Linha.Replace(",", "").IsNullOrEmpty())
                {
                    ColLinhas.Add(LinhaDeDado.LinhaVazia(Idx));
                    continue;
                }

                //Checa se o campo 0 é um telefone válido
                var Campos = Linha.Split(",");
                var RetFoneVal = ParseFone(Campos[0], out var FoneValido);
                if (!RetFoneVal)
                {
                    ColLinhas.Add(LinhaDeDado.TelefoneInvalido(Idx, RetFoneVal.Exception.Message));
                    continue;
                }

                ColLinhas.Add(new LinhaDeDado(Idx, FoneValido, Campos.Skip(1).ToArray()));
            }

            return new RetornoDeOperacao<LinhaDeDado[]>(ColLinhas.ToArray());
        }


        public static RetOk ParseFone(string Dados, out string Fone)
        {

            if (Dados.IsNullOrEmpty())
            {
                Fone = null;
                return new RetOk(new InvalidOperationException("Telefone vazio"));

            }

            Fone = Dados.SomenteNumeros();


            if (Fone.IsNullOrEmpty())
            {
                Fone = null;
                return new RetOk(new InvalidOperationException("Telefone inválido"));

            }

            if (Fone.StartsWith("55") && !(Fone.Length is 13 or 12))
            {
                Fone = null;
                return new RetOk(new InvalidOperationException("Telefone iniciado com 55 contendo tamanho diferente de 13 ou 12 dígitos"));
            }

            if (Fone.Length < 10)
            {
                Fone = null;
                return new RetOk(new InvalidOperationException("Telefone menor que 10 dígitos"));
            }

            var DDD = Fone[..2];
            var NonoDigito = Fone.Substring(2, 1);

            if (Fone.Length == 11 && NonoDigito != "9")
            {
                Fone = null;
                return new RetOk(new InvalidOperationException("Telefone de 11 dígitos sem nono dígito igual a 9"));
            }

            if (Fone.Length == 10 && NonoDigito == "9")
            {
                Fone = null;
                return new RetOk(new InvalidOperationException("Telefone de 10 dígitos com nono dígito igual a 9"));
            }

            if (!_DDDs.Contains(DDD))
            {
                Fone = null;
                return new RetOk(new InvalidOperationException("DDD inválido"));
            }

            if (!Fone.StartsWith("55")) Fone = "55" + Fone;
            return new RetOk();

        }
    }
}
