namespace Chain_of_Responsibility.DebuggerExample
{
    public class StateSaveMessage : DebugMessageBase
    {
        public string StateName { get; }
        public object StateData { get; }

        public StateSaveMessage(string stateName, object stateData) : base($"Save State: {stateName}")
        {
            StateName = stateName;
            StateData = stateData;
        }
    }
}