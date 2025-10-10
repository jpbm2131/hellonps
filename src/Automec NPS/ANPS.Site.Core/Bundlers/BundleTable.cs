using System.Text;
using ANPS.Lib.Extensoes;
using ANPS.Lib.Loggers;
using ANPS.Site.Core.WebControls;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;
using SD.Lib.Bundlers;
using Serilog;

namespace ANPS.Site.Core.Bundlers
{
    public class BundleTable
    {
        private int _BundleIdx;
        public BundleTable(ILogger Log, string SiteRootPath, string CDNBase, bool UseBundle, bool Versionar, string VersaoEstatica, bool UseMin)
        {
            if (Log == null) throw new ArgumentNullException(nameof(Log));
            if (string.IsNullOrEmpty(SiteRootPath)) throw new ArgumentException("Value cannot be null or empty.", nameof(SiteRootPath));
            if (string.IsNullOrEmpty(CDNBase)) throw new ArgumentException("Value cannot be null or empty.", nameof(CDNBase));
            if (string.IsNullOrEmpty(VersaoEstatica)) throw new ArgumentException("Value cannot be null or empty.", nameof(VersaoEstatica));

            if (!CDNBase.IsNullOrEmpty() && !CDNBase.Equals("/"))
            {
                if (!CDNBase.StartsWith("https://"))
                {
                    Log.Error("O CDN deve iniciar com o protocolo https://");
                    throw new InvalidOperationException("O CDN deve iniciar com o protocolo https://");
                }

                if (!CDNBase.EndsWith("/"))
                {
                    CDNBase += "/";
                }
            }


            this.Log = Log.CriarContexto("BundlesTable");
            this.SiteRootPath = SiteRootPath;
            this.CDNBase = CDNBase;
            this.UseBundle = UseBundle;
            this.Versionar = Versionar;
            this.VersaoEstatica = VersaoEstatica;
            this.UseMin = UseMin;

            this.Init().GetAwaiter().GetResult();

        }

        public string VersaoEstatica { get; set; }
        public bool UseMin { get; }
        public bool Versionar { get; set; }
        public bool UseBundle { get; set; }
        public ILogger Log { get; }
        public string SiteRootPath { get; }
        public string CDNBase { get; }

        private readonly List<Bundle> _Bundles = new();
        private CRC32 _CrcCalc;

        private async Task Init()
        {
            var PathsJson = ObterBundleFiles();
            if (!PathsJson.SafeAny()) return;

            try
            {

                var JEntryes = await MixarBundlers(PathsJson).IgnoreCtx();
                _Bundles.AddRange(await CriarBundlesAsync(JEntryes).IgnoreCtx());

                _Bundles.ForEach(X => X.Versionar = this.Versionar);

                Log.Information("BundleTable Criada");

            } catch (IOException IoEx)
            {
                Log.Error(IoEx, "Ocorreu um erro acessando o arquivo {BundleFilePath}.", PathsJson);
                Log.Warning("A bundle table não estará disponível na aplicação");
            } catch (Exception E)
            {
                Log.Error(E, "Ocorreu um erro efetuando o parse do arquivo {BundleFilePath}.", PathsJson);
                Log.Warning("A bundle table não estará disponível na aplicação");
            }



        }

        private async Task<JArray> MixarBundlers(string[] PathsJson)
        {
            JArray Ret = [];

            foreach (var PathJson in PathsJson)
            {
                try
                {

                    var JEntryes = JArray.Parse(await File.ReadAllTextAsync(PathJson));
                    Log.Information("Encontradas {QuantBundeTables} entradas de BundleTables {PathJson}", JEntryes.Count, PathJson);

                    foreach (JToken JEntrye in JEntryes)
                    {
                        Ret.Add(JEntrye);
                    }

                } catch (Exception Ex)
                {
                    Log.Error(Ex, "Ocorreu um erro carregando o arquivo de bundles {Path}", PathJson);
                }

            }

            return Ret;

        }

        private async Task<Bundle[]> CriarBundlesAsync(JArray JEntryes)
        {
            var Fact = new BundleSourceFactory(this.SiteRootPath, this.Log, this.UseMin);

            var Ret = new List<Bundle>();

            foreach (JToken JToken in JEntryes)
            {

                var Nome = JToken.Value<string>("name").Ou("Bundle_" + Guid.NewGuid());

                var Setores = new[] { JToken["css"], JToken["js"] };

                foreach (var Setor in Setores)
                {
                    if (Setor is null) continue;

                    var SetorNome = Setor.Path.Remove(0, Setor.Path.LastIndexOf(".", StringComparison.Ordinal)).Replace(".", "");
                    var Sources = Fact.CriarBundleSources(ObterTipoPeloNomeDoSetor(SetorNome), (JArray)Setor["sources"]);

                    if (!this.UseBundle)
                    {
                        Sources.Where(X => !X.EhCDN).ForIn(X => X.NoBundle = true);
                    }

                    var Grupos = Sources.Agrupar(X => X.AgrupamentoIndex);



                    GroupBundle GrupoBundle = null;
                    var AssetEndPoint = Setor.Value<string>("endpoint");

                    foreach (KeyValuePair<int, BundleSource[]> Grupo in Grupos)
                    {
                        if (GrupoBundle is not null)
                        {
                            Ret.Add(GrupoBundle);
                            GrupoBundle = null;
                        }

                        foreach (var Item in Grupo.Value)
                        {

                            if (Item.EhCDN)
                            {
                                var Bdn = new CDNBundle()
                                {
                                    EndPoint = Item.Origem,
                                    Nome = Nome,
                                    Tipo = Item.TipoDeBundle,
                                    Versao = VersaoEstatica
                                };

                                if (Item.TipoDeBundle == TiposDeBundle.SCRIPT)
                                {
                                    Bdn.JSLoadTipo = ((IJSBundleSource)Item).TipoLoad;
                                }

                                Ret.Add(Bdn);

                                continue;
                            }

                            if (Item.NoBundle ||
                                Item.Virtual ||
                                Item is EmptyDirBundleSource ||
                                Item is InexistenteDirBundleSource ||
                                Grupo.Value.SafeCount() == 1)
                            {

                                Bundle Bdn;

                                if (Item is EmptyDirBundleSource or InexistenteDirBundleSource)
                                {
                                    Bdn = new InvalidDirBundle();
                                    ((InvalidDirBundle)Bdn).EhDirEmpty = Item is EmptyDirBundleSource;

                                } else
                                {
                                    Bdn = new FileBundle();
                                    ((FileBundle)Bdn).Valido = ((FileBundleSource)Item).Valido;
                                    if (((FileBundle)Bdn).Valido)
                                    {
                                        Bdn.Versao = CalcularVersao((FileBundleSource)Item);
                                    } else
                                    {
                                        Log.AddVar("BundleSource", Item).Error("Bundle Source inválido {Origem}", Item.Origem);
                                    }

                                }

                                if (Item.TipoDeBundle == TiposDeBundle.INDEFINIDO)
                                {
                                    Log.AddVar("BundleSource", Item).Error("Bundle INDEFINIDO {Origem}", Item.Origem);
                                    continue;
                                }
                                Bdn.EndPoint = this.MapUrlEndpoint(Item.Origem);
                                Bdn.Nome = Nome;
                                Bdn.Tipo = Item.TipoDeBundle;


                                if (Item.TipoDeBundle == TiposDeBundle.SCRIPT)
                                {
                                    Bdn.JSLoadTipo = ((IJSBundleSource)Item).TipoLoad;
                                    Bdn.EhModulo = ((IJSBundleSource)Item).EhModulo;
                                }

                                if (!Item.Virtual)
                                {
                                    Bdn.CDNBase = this.CDNBase;
                                }

                                Ret.Add(Bdn);

                                continue;
                            }


                            var EhModuloFlag = false;

                            if (Item.TipoDeBundle == TiposDeBundle.SCRIPT)
                            {
                                EhModuloFlag = ((IJSBundleSource)Item).EhModulo;
                            }

                            GrupoBundle ??= new GroupBundle()
                            {
                                CDNBase = this.CDNBase,
                                EndPoint = AssetEndPoint,
                                AssetEndpoint = Item.Origem,
                                Nome = Nome,
                                Tipo = Item.TipoDeBundle,
                                EhModulo = EhModuloFlag,
                                AgrupamentoIndex = Item.AgrupamentoIndex,
                                JSLoadTipo = Item.TipoDeBundle == TiposDeBundle.SCRIPT ? ((IJSBundleSource)Item).TipoLoad : JSLoadTipos.NENHUM
                            };


                            GrupoBundle.AdicionarBundleSource(Item);

                        }

                    }


                    if (GrupoBundle is not null)
                    {
                        Ret.Add(GrupoBundle);
                    }
                }

            }

            await this.ConstruirBundlesFiles(Ret.ToArray());
            return Ret.ToArray();
        }

        private string CalcularVersao(FileBundleSource Source)
        {
            if (Source.Virtual) return this.VersaoEstatica;
            if (!Source.Valido) return this.VersaoEstatica;

            var Fl = new FileInfo(Source.Origem);

            var Dt = Fl.LastWriteTime.ToISO();
            var Len = Fl.Length;

            _CrcCalc ??= new CRC32();

            return BitConverter.ToString(_CrcCalc.ComputeHash(Dt + Len)).ToLower().Replace("-", string.Empty);

        }


        private string MapUrlEndpoint(string ItemOrigem)
        {
            ItemOrigem = ItemOrigem.Replace(SiteRootPath, string.Empty, StringComparison.OrdinalIgnoreCase);
            return ItemOrigem.Replace("\\", "/");
        }


        private TiposDeBundle ObterTipoPeloNomeDoSetor(string SetorNome)
        {

            switch (SetorNome.ToLowerInvariant())
            {
                case "css": return TiposDeBundle.CSS;
                case "js": return TiposDeBundle.SCRIPT;
                default:
                    throw new NotSupportedException();
            }

        }

        private async Task ConstruirBundlesFiles(Bundle[] BundlesItems)
        {
            var BundleSz = 0;

            var GroupBundles = BundlesItems.Where(X => X is GroupBundle).ToArray();

            if (!GroupBundles.Any()) return;

            var CurTipo = GroupBundles.First().Tipo;

            foreach (var Bundle in GroupBundles)
            {
                if (Bundle.Tipo != CurTipo)
                {
                    CurTipo = Bundle.Tipo;
                    _BundleIdx = 0;
                }

                var Group = (GroupBundle)Bundle;

                var SB = new StringBuilder();

                foreach (BundleSource Source in Group.Sources)
                {

                    if (Source is EmptyDirBundleSource) continue;
                    if (Source is InexistenteDirBundleSource) continue;

                    if (Source.NoBundle) continue;
                    if (Source.Virtual) continue;

                    if (!((FileBundleSource)Source).Valido)
                    {
                        Log.AddVar("Caminho", Source.Origem).Error("O Arquivo de bundle '{NomeArquivo}' não existe no caminho", new FileInfo(Source.Origem).Name);
                        SB.AppendLine($"/*######### ARQUIVO {new FileInfo(Source.Origem).Name} INEXISTENTE NA ORIGEM #########*/");
                    } else
                    {
                        var Arquivo = await File.ReadAllTextAsync(Source.Origem);

                        if (Source.TipoDeBundle == TiposDeBundle.SCRIPT)
                        {
                            var NomeArquivo = new FileInfo(Source.Origem).Name;

                            SB.AppendLine($"/*##############{"".PadRight(NomeArquivo.Length, '#')}####*/");
                            SB.AppendLine($"/***** Arquivo {NomeArquivo} *****/");
                            SB.AppendLine($"/*##############{"".PadRight(NomeArquivo.Length, '#')}####*/");

                            //SB.AppendLine($"(() => {{{Arquivo}}})();");
                            SB.AppendLine(Arquivo);
                        }

                        BundleSz += Arquivo.Length;

                        if (Source.TipoDeBundle == TiposDeBundle.CSS)
                        {
                            SB.AppendLine(Arquivo);
                        }

                    }


                }

                _CrcCalc ??= new CRC32();

                await this.SalvarBundleFileAsync(Group, SB.ToString());
                _CrcCalc ??= new CRC32();
                Group.Versao = BitConverter.ToString(_CrcCalc.ComputeHash(BundleSz.ToString())).ToLower().Replace("-", string.Empty);
            }


        }

        private async Task SalvarBundleFileAsync(GroupBundle Group, string Conteudo)
        {

            var EndpointUrl = MontarEndpoint(Group.EndPoint);
            var Endpoint = new Uri(EndpointUrl, (EndpointUrl.StartsWith("/")) ? UriKind.Relative : UriKind.Absolute);

            if (_BundleIdx > 0)
            {

                var UrlFile = (Endpoint.IsAbsoluteUri)
                                    ? Endpoint.Segments.Last()
                                    : Endpoint.ToString().Split("/").Last();

                if (Group.Tipo == TiposDeBundle.SCRIPT) UrlFile = UrlFile.InverseRemove(0, 3) + "-" + _BundleIdx + ".js";
                if (Group.Tipo == TiposDeBundle.CSS) UrlFile = UrlFile.InverseRemove(0, 3) + "-" + _BundleIdx + ".css";

                string NewEndoint;

                if (Endpoint.IsAbsoluteUri)
                {
                    NewEndoint = string.Join("", Endpoint.Segments.Take(Endpoint.Segments.Length - 1)) + UrlFile;
                } else
                {
                    var Segmentos = Endpoint.ToString().Split("/");
                    NewEndoint = string.Join('/', Segmentos.Take(Segmentos.Length - 1)) + "/" + UrlFile;
                }

                Endpoint = new Uri(MontarEndpoint(NewEndoint), Endpoint.IsAbsoluteUri ? UriKind.Absolute : UriKind.Relative);
                Group.EndPoint = Endpoint.ToString();

                if (Endpoint.IsAbsoluteUri)
                {
                    Group.EndPoint = Group.EndPoint.Replace(CDNBase, string.Empty);
                }

            }

            _BundleIdx++;

            var FullFilename = MapEndpoint(Endpoint);

            try
            {
                if (!Directory.Exists(Path.GetDirectoryName(FullFilename)))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(FullFilename));
                }

                await File.WriteAllTextAsync(FullFilename, Conteudo);
            } catch (Exception E)
            {
                Log.AddVar("Caminho", FullFilename).Error(E, "Não foi possível salvar o arquivo de bundle");
            }

        }

        private string MapEndpoint(Uri Endpoint)
        {
            var SDir = Path.DirectorySeparatorChar;
            var Caminho = Endpoint.IsAbsoluteUri
                ? string.Join("\\", Endpoint.Segments).Replace("/", string.Empty)
                : Endpoint.ToString().Replace("/", SDir.ToString());

            if (Caminho.StartsWith(SDir))
            {
                Caminho = Caminho.Remove(0, 1);
            }
            Caminho = Path.Combine(SiteRootPath, Caminho);

            var FullPath = Path.Combine(this.SiteRootPath, Caminho);

            return FullPath;

        }

        private string MontarEndpoint(string GroupEndPoint)
        {

            var CndBaseRef = CDNBase.EndsWith("/") ? CDNBase.InverseRemove(0) : CDNBase;

            var Endpoint = GroupEndPoint;
            if (!Endpoint.StartsWith("/"))
            {
                Endpoint = "/" + Endpoint;
            }

            return CndBaseRef + Endpoint;
        }

        private string[] ObterBundleFiles()
        {

            var PathJson = Path.Combine(SiteRootPath, "APPData");

            var FilesCol = new List<string>();

            if (File.Exists(Path.Combine(PathJson, "bundleconfigs.json"))) FilesCol.Add(Path.Combine(PathJson, "bundleconfigs.json"));

            FilesCol.AddRange(Directory.GetFiles(PathJson, "*.bundleconfigs.json"));

            if (!FilesCol.Any())
            {
                Log.AddVar("Caminho", this.SiteRootPath).Warning("Nao há nenhum arquivo de definição bundleconfigs.json para o site.");
                return null;
            }


            return FilesCol.ToArray();

        }

        public Bundle[] Bundles => _Bundles.ToArray();

        public string RenderBundle(string Name, TiposDeBundle Tipo = TiposDeBundle.INDEFINIDO)
        {

            var SelBundles = this.Bundles.Where(X => X.Nome.Equals(Name, StringComparison.OrdinalIgnoreCase)).ToArray();
            if (SelBundles.SafeCount() == 0)
            {
                return new LiteralWebControl($"<!-- Nenhum bundle com o nome '{Name}' foi definido -->").Render();
            }

            var SB = new StringBuilder();

            foreach (Bundle Bundle in SelBundles)
            {
                SB.AppendLine(Bundle.Render());
            }

            return SB.ToString();
        }
    }
}
