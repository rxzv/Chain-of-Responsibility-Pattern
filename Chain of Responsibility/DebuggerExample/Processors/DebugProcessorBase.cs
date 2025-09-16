using System;

namespace Chain_of_Responsibility.DebuggerExample
{
    public abstract class DebugProcessorBase : IDebugProcessor
    {
        IDebugProcessor next;
        
        public IDebugProcessor SetNext(IDebugProcessor processor)
        {
            return next = processor ?? throw new ArgumentNullException(nameof(processor));
        }

        public virtual void Process(DebugMessageBase message) => next?.Process(message);
    }
}