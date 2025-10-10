using ANPS.Lib.Loggers;
using ANPS.Site.Core.Bundlers;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Serilog;

namespace SD.Lib.Bundlers
{
    /// <summary>
    /// Essa classe é responsável por gerar os bundle sources corretos (CDNBundleSource / FileBundle) parseando os sources do JToken
    /// </summary>
    internal class BundleSourceFactory
    {
        public bool UseMin { get; }
        public ILogger Log { get; }
        private readonly string _BaseDir;

        public BundleSourceFactory(string BaseDir, ILogger Log, bool UseMin)
        {
            this.UseMin = UseMin;
            this.Log = Log.CriarContexto("BundlesTable.BundleSourceFactory");
            _BaseDir = BaseDir;
        }

        public BundleSource[] CriarBundleSources(TiposDeBundle BundleTipo, JArray BundleSourcesToken)
        {

            var Ret = new List<BundleSource>();

            var Grupo = 0;

            foreach (JToken JToken in BundleSourcesToken)
            {
                switch (JToken.Type)
                {
                    case JTokenType.Array:
                        Ret.AddRange(CriarBundleSource(BundleTipo, (JArray)JToken, Grupo));
                        break;
                    case JTokenType.Object:
                        Ret.AddRange(CriarBundleSource(JToken, BundleTipo, Grupo));
                        break;
                    case JTokenType.String:
                        Ret.AddRange(CriarBundleSource(JToken.ToString(), BundleTipo, Grupo));
                        break;
                }

                Grupo++;
            }

            return Ret.ToArray();
        }
        private BundleSource[] CriarBundleSource(TiposDeBundle BundleTipo, JArray Sources, int AgrupamentoIdx)
        {
            var Ret = new List<BundleSource>();
            foreach (JToken Source in Sources)
            {
                {
                    switch (Source.Type)
                    {
                        case JTokenType.Object:
                            Ret.AddRange(CriarBundleSource(Source, BundleTipo, AgrupamentoIdx));
                            break;
                        case JTokenType.String:
                            Ret.AddRange(CriarBundleSource(Source.ToString(), BundleTipo, AgrupamentoIdx));
                            break;
                    }

                }
            }

            return Ret.ToArray();
        }
        private BundleSource[] CriarBundleSource(string Source, TiposDeBundle BundleTipo, int AgrupamentoIdx)
        {

            if (Source.EndsWith("/") || Source.EndsWith("\\"))
            {
                return CriarBundleSourceDoDiretorio(Source, BundleTipo, AgrupamentoIdx);
            }

            var SDir = Path.DirectorySeparatorChar;

            var SourcePath = Source.Replace("/", SDir.ToString());
            if (SourcePath.StartsWith(SDir))
            {
                SourcePath = SourcePath.Remove(0, 1);
            }

            var FilePath = Path.Combine(_BaseDir, SourcePath);

            if (!File.Exists(FilePath))
            {
                Log.AddVar("FilePath", FilePath).Warning("Arquivo de Bundle: {EndPoint} não encontrado.", Source);
                return [FileBundleSource.Create(BundleTipo, FilePath)];
            }

            if (BundleSource.ConfirmarTipo(FilePath) == TiposDeBundle.INDEFINIDO)
            {
                Log.AddVar("FilePath", FilePath).Warning("Arquivo de Bundle: {EndPoint} com tipo não suportado ou indefinido.", Source);
                return [FileBundleSource.Create(BundleTipo, FilePath)];

            }

            var RetInstance = FileBundleSource.Create(BundleTipo, FilePath);
            RetInstance.AgrupamentoIndex = AgrupamentoIdx;

            return [RetInstance];
        }

        private BundleSource[] CriarBundleSourceDoDiretorio(string Source, TiposDeBundle BundleTipo, int AgrupamentoIdx)
        {
            var SDir = Path.DirectorySeparatorChar;

            var SourcePath = Source.Replace("/", SDir.ToString());
            if (SourcePath.StartsWith(SDir))
            {
                SourcePath = SourcePath.Remove(0, 1);
            }
            var FolderPath = Path.Combine(_BaseDir, SourcePath);

            if (!Directory.Exists(FolderPath))
            {
                Log.AddVar("Path", FolderPath).Error("Diretório de Bundle Ausente: {EndPoint}", Source);
                return [new InexistenteDirBundleSource()];
            }

            var TipoExtensao = BundleTipo == TiposDeBundle.SCRIPT ? ".js" : ".css";
            var Arquivos = Directory.GetFiles(FolderPath).Where(X => X.EndsWith(TipoExtensao, StringComparison.OrdinalIgnoreCase)).ToList();

            if (Arquivos.Count == 0)
            {
                Log.AddVar("Path", FolderPath).Warning("Diretório de Bundle: {EndPoint} não contém arquivos válidos.", Source);
                return [new EmptyDirBundleSource()];
            }

            var Extensao = ".min" + TipoExtensao;
            var MinFiles = Arquivos.Where(X => X.EndsWith(Extensao, StringComparison.OrdinalIgnoreCase)).ToList();


            if (this.UseMin)
            {
                Arquivos.RemoveAll(X => MinFiles.Any(Y => !Y.Equals(X, StringComparison.OrdinalIgnoreCase) && Y.Replace(".min.", ".").Equals(X, StringComparison.OrdinalIgnoreCase)));
            } else
            {
                MinFiles.RemoveAll(Min => Arquivos.Any(Arq => !Arq.Equals(Min, StringComparison.OrdinalIgnoreCase) && Arq.Equals(Min.Replace(".min.", "."), StringComparison.OrdinalIgnoreCase)));
                Arquivos.RemoveAll(X => X.EndsWith(Extensao) && !MinFiles.Any(Y => Y.Equals(X, StringComparison.OrdinalIgnoreCase)));
            }

            var Ret = new List<BundleSource>();
            foreach (string Arquivo in Arquivos)
            {
                if (BundleSource.ConfirmarTipo(Arquivo) != TiposDeBundle.INDEFINIDO)
                {
                    var InstanceSource = FileBundleSource.Create(BundleTipo, Arquivo);
                    InstanceSource.AgrupamentoIndex = AgrupamentoIdx;

                    Ret.Add(InstanceSource);
                }
            }

            return Ret.ToArray();

        }

        private BundleSource[] CriarBundleSource(JToken JToken, TiposDeBundle BundleTipo, int AgrupamentoIdx)
        {
            if (JToken.Value<string>("cdn") is not null)
            {
                var CDNBundle = CDNBundleSource.Create(BundleTipo, JToken.Value<string>("cdn"));
                CDNBundle.AgrupamentoIndex = AgrupamentoIdx;
                return [CDNBundle];
            }

            var Source = JToken.Value<string>("source");
            var Sources = JToken["sources"];

            if (Sources is not null)
            {
                if (Sources.Type != JTokenType.Array)
                {
                    throw new InvalidOperationException("O parametro Sources do bundle deve ser um array de strings.");
                }

                if (!Source.IsNullOrEmpty())
                {
                    Sources.AddAfterSelf(Source);
                    ((JObject)JToken).Remove("Sources");
                }



                var SourcesItems = new JArray(){ Sources.Select(X =>
                {
                    var JClone = (JObject)JToken.DeepClone();
                    JClone.Remove("sources");
                    JClone.Add(new JProperty("source", X));
                    return JClone;

                })};


                return CriarBundleSource(BundleTipo, SourcesItems, AgrupamentoIdx);

            } else
            {
                if (Source.IsNullOrEmpty())
                {
                    throw new InvalidOperationException("O parametro Source do bundle é obrigatório.");
                }
            }


            if (Source.EndsWith("/"))
            {
                var Bundles = this.CriarBundleSourceDoDiretorio(Source, BundleTipo, AgrupamentoIdx);
                if (!Bundles.Any())
                {
                    return Bundles;
                }

                return DefinirBundleAttributes(Bundles, JToken);

            } else
            {

                if (Source.StartsWith("/"))
                {
                    var EhVirtual = false;
                    if (JToken["virtual"] is not null)
                    {
                        EhVirtual = JToken.Value<bool>("virtual");
                    }

                    if (!EhVirtual)
                    {
                        Source = Patherize(Source);
                    }

                }

            }

            var Ret = FileBundleSource.Create(BundleTipo, Source);
            Ret.AgrupamentoIndex = AgrupamentoIdx;

            if (JToken["nobundle"] is not null)
            {
                Ret.NoBundle = JToken.Value<bool>("nobundle");
            }

            if (JToken["virtual"] is not null)
            {
                Ret.Virtual = JToken.Value<bool>("virtual");
            }

            if (Ret.TipoDeBundle == TiposDeBundle.SCRIPT)
            {
                if (JToken["modulo"] is not null)
                {
                    ((IJSBundleSource)Ret).EhModulo = JToken.Value<bool>("modulo");
                }

                if (JToken["loadMode"] is not null)
                {
                    var LoadMode = JToken.Value<string>("loadMode");
                    if (Enum.TryParse<JSLoadTipos>(LoadMode, true, out var LoadModeEnum))
                    {
                        ((IJSBundleSource)Ret).TipoLoad = LoadModeEnum;
                    }
                }
            }

            return [Ret];

        }

        private string Patherize(string Source)
        {
            var SDir = Path.DirectorySeparatorChar;
            if (!Source.StartsWith("/")) return Source;

            var SourcePath = Source.Replace("/", SDir.ToString());
            if (SourcePath.StartsWith(SDir))
            {
                SourcePath = SourcePath.Remove(0, 1);
            }

            return Path.Combine(_BaseDir, SourcePath);
        }

        private BundleSource[] DefinirBundleAttributes(BundleSource[] Bundles, JToken JToken)
        {

            var NoBundleAttr = false;
            var EhModulo = false;
            var LoadMode = JSLoadTipos.DEFER;
            var Virtual = false;

            if (JToken["virtual"] is not null)
            {
                Virtual = JToken.Value<bool>("virtual");
            }

            if (JToken["nobundle"] is not null)
            {
                NoBundleAttr = JToken.Value<bool>("nobundle");
            }

            if (Bundles.First().TipoDeBundle == TiposDeBundle.SCRIPT)
            {
                if (JToken["modulo"] is not null)
                {
                    EhModulo = JToken.Value<bool>("modulo");
                }

                if (JToken["loadMode"] is not null)
                {
                    var JtLoadMode = JToken.Value<string>("loadMode");
                    if (!Enum.TryParse(JtLoadMode, true, out LoadMode))
                    {
                        LoadMode = JSLoadTipos.DEFER;
                    }
                }
            }

            foreach (BundleSource SourceItem in Bundles)
            {
                SourceItem.NoBundle = NoBundleAttr;
                SourceItem.Virtual = Virtual;

                if (SourceItem.TipoDeBundle == TiposDeBundle.SCRIPT)
                {
                    ((IJSBundleSource)SourceItem).TipoLoad = LoadMode;
                    ((IJSBundleSource)SourceItem).EhModulo = EhModulo;
                }
            }

            return Bundles.ToArray();

        }
    }
}
