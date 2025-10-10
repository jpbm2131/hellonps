namespace ANPS.Site.Core.Bundlers
{
    internal class BundleBuilder
    {
        public string SiteRootPath { get; }

        private class BuilderSkeleton
        {
            public string CDN;

            public bool Modulo { get; set; }
            public bool Versionar { get; set; }
        }

        public BundleBuilder(string SiteRootPath)
        {
            if (string.IsNullOrWhiteSpace(SiteRootPath)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(SiteRootPath));

            var SDir = Path.DirectorySeparatorChar;

            if (!SiteRootPath.EndsWith(SDir))
            {
                SiteRootPath += SDir;
            }


            this.SiteRootPath = SiteRootPath;
            this.Skeleton = new BuilderSkeleton();
        }


        private BuilderSkeleton Skeleton { get; set; }

        public void BuildModulo()
        {
            Skeleton.Modulo = true;
        }

        public void Versionar()
        {
            Skeleton.Versionar = true;
        }

        public void UseCDN(string CDN)
        {
            Skeleton.CDN = CDN;
        }

        public string Build(string FilePath, string EndPoint)
        {
            throw new NotImplementedException();

            //var FileInput = BuildFilePath(FilePath);
            //var URI = BuildURI(FilePath);

            //var File = BuildFile(FileInput);

            //if (File is null)
            //{
            //    return $"<!-- CAMINHO INEXISTENTE {FilePath} -->";
            //}

            //var Versao = BuildVersao(File);

            //var Ret = $"<!-- EXTENSÃO NÃO SUPORTADA {File.Name} -->";

            //if (FileInput.EndsWith(".js") || FileInput.Contains(".js?"))
            //{
            //    BuildScript(EndPoint, FileInput, Versao);
            //}

            //if (FileInput.EndsWith(".css") || FileInput.Contains(".css?"))
            //{
            //    BuildCss(EndPoint, FileInput, Versao);
            //}

            //return Ret;
        }

        private string BuildVersao(FileInfo File)
        {

            if (!Skeleton.Versionar) return string.Empty;
            return File.LastWriteTime.ToString("yyMMddHHMMss") + File.Length;


        }

        private FileInfo BuildFile(string FileInput)
        {
            var File = new FileInfo(Path.Combine(SiteRootPath, FileInput));

            if (!File.Exists)
            {
                return null;
            }

            return File;
        }

        private string BuildFilePath(string FileInput)
        {
            FileInput = FileInput.Replace("/", "\\");

            var SDir = Path.DirectorySeparatorChar;

            if (FileInput.StartsWith(SDir))
            {
                FileInput = FileInput.Remove(0, 1);
            }

            return FileInput;
        }
        private void BuildCss(string Endpoint, FileInfo File, string Versao)
        {
            //if (Versao.IsNullOrEmpty())
            //{
            //    return $"<link href=\"/{FilePath}\" rel=\"stylesheet\" type=\"text/css\" />";
            //}

            //if (FileInput.EndsWith(".css"))
            //{
            //    return $"<link href=\"/{FilePath}?v={FVersao}\" rel=\"stylesheet\" type=\"text/css\" />";
            //}

            //return $"<link href=\"/{FilePath}&v={FVersao}\" rel=\"stylesheet\" type=\"text/css\" />";
        }
        private void BuildScript(string Endpoint, FileInfo File, string Versao)
        {
            //var sModulo = string.Empty;

            //if (Modulo)
            //{
            //    sModulo = "type=\"module\"";
            //}

            //if (FVersao.Length == 0)
            //{
            //    return $"<script {sModulo} src=\"/{FilePath}\"></script>";
            //}

            //if (FileInput.EndsWith(".js"))
            //{
            //    return $"<script {sModulo} src=\"/{FilePath}?v={FVersao}\"></script>";
            //}

            //return $"<script {sModulo} src=\"/{FilePath}&v={FVersao}\"></script>";
        }
    }
}
