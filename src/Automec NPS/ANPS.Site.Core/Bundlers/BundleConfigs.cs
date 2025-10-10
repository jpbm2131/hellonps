namespace SD.Lib.Bundlers
{
    internal class BundleConfigs
    {
        public BundleConfigs()
        {
            VersaoEstatica = "1.0";
        }
        public string CDNUrlBase { get; set; }
        public bool UsarBundle { get; set; }
        public bool Versionar { get; set; }
        public string VersaoEstatica { get; set; }
        public bool UseMin { get; set; }
        public bool ForcarLowerCase { get; set; }
    }
}
