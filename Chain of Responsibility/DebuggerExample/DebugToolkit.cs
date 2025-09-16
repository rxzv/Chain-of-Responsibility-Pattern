using UnityEngine;

namespace Chain_of_Responsibility.DebuggerExample
{
    public class DebugToolkit : MonoBehaviour
    {
        [SerializeField] private string logFilePath = "debug_log.txt";

        IDebugProcessor chain;

        private void Awake()
        {
            chain = new NullCheckProcessor();
            chain.SetNext(new ConsoleLogProcessor())
                 .SetNext(new FileLogProcessor(logFilePath))
                 .SetNext(new StateSaveProcessor());
        }
        
        public void Log(DebugMessageBase message) => chain?.Process(message);
    }
}