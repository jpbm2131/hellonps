namespace ANPS.Site.Core.Bundlers
{
    internal class GroupBundle : Bundle
    {
        private readonly List<BundleSource> _Sources = new();

        public int AgrupamentoIndex { get; set; }

        public void AdicionarBundleSource(BundleSource BundleSource)
        {
            _Sources.Add(BundleSource);


        }

        public override BundleSource[] Sources
        {
            get => _Sources.ToArray();
            set => throw new NotSupportedException("A classe não suporta a definição direta de bundles. Utilize o método AdicionarBundleSource");
        }

        public string AssetEndpoint { get; set; }
    }
}
