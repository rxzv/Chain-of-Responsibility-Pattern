using System;
using System.IO;
using UnityEngine;

namespace Chain_of_Responsibility.DebuggerExample
{
    public class StateSaveProcessor : DebugProcessorBase
    {
        public override void Process(DebugMessageBase message)
        {
            if (message is StateSaveMessage stateSaveMessage)
            {
                string filePath = $"{stateSaveMessage.StateName}_state.json";
                try
                {
                    string json = JsonUtility.ToJson(stateSaveMessage.StateData);
                    File.WriteAllText(filePath, json);
                    Debug.Log($"State save processor state: {stateSaveMessage.StateName} saved to {filePath}");
                }
                catch (Exception e)
                {
                    Debug.LogError($"State save processor Failed to save state: {stateSaveMessage.StateName}/ Error: {e.Message}");
                }
                
                base.Process(message);
            }
        }
    }
}