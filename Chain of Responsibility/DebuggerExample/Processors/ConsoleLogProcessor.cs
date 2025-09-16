using UnityEngine;

namespace Chain_of_Responsibility.DebuggerExample
{
    public class ConsoleLogProcessor : DebugProcessorBase
    {
        public override void Process(DebugMessageBase message)
        {
            Debug.Log($"Console log processor: {message.Message}");
            base.Process(message);
        }
    }
}