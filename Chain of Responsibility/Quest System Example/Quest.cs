using System;
using System.Collections;

namespace Chain_of_Responsibility
{
    [Serializable]
    public class Quest
    {
        public IEnumerable Id;
        public string Name;
        public QuestState State = QuestState.NotStarted;
    }
    
    public enum QuestState { NotStarted, InProgress, Completed, Failed }
    
    public enum QuestType { Start, Complete, Fail }
}