namespace ANPS.Lib.Bases
{
    public abstract class SkeletonBase
    {
        public Exception Erro { get; set; }
        public bool EhValido => Erro is null;
    }

}
