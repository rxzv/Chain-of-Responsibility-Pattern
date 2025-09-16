using System;
using System.IO;
using UnityEngine;

namespace Chain_of_Responsibility.DebuggerExample
{
    public class FileLogProcessor : DebugProcessorBase
    {
        string logFilePath;

        public FileLogProcessor(string logFilePath)
        {
            this.logFilePath = logFilePath;
        }

        public override void Process(DebugMessageBase message)
        {
            try
            {
                File.AppendAllText(logFilePath, $"{DateTime.Now}: {message.Message}\n");
            }
            catch (Exception e)
            {
                Debug.LogError(e.Message);
            }
            
            base.Process(message);
        }
    }
}