namespace Api_Start_EF_Task.Helpers.Exceptions
{
    public class NotFoundException:Exception
    {
        public NotFoundException(string msj) : base(msj) { }
    }
}
