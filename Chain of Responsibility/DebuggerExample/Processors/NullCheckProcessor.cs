using UnityEngine;

namespace Chain_of_Responsibility.DebuggerExample
{
    public class NullCheckProcessor : DebugProcessorBase
    {
        public override void Process(DebugMessageBase message)
        {
            if (message == null || message.Message == null)
            {
                Debug.LogError($"Null check processor for {message.GetType().Name}");
                return;
            }
            
            base.Process(message);
        }
    }
}