namespace Chain_of_Responsibility.DebuggerExample
{
    public interface IDebugProcessor
    {
        IDebugProcessor SetNext(IDebugProcessor processor);
        void Process(DebugMessageBase message);
    }
}