namespace Chain_of_Responsibility.DebuggerExample
{
    public abstract class DebugMessageBase
    {
        public string Message { get; }
        
        protected DebugMessageBase(string message) => Message = message;
    }
}