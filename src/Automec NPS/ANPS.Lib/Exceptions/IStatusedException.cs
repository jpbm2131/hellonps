namespace ANPS.Lib.Exceptions
{
    public interface IStatusedException
    {
        public int HttpStatus { get; }
    }
}
