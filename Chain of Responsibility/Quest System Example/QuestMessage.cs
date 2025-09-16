using System.Collections;

namespace Chain_of_Responsibility
{
    public abstract class QuestMessageBase
    {
        public IEnumerable QuestId;
    }
    
    public class StartQuestMessage : QuestMessageBase { }
    
    public class CompleteQuestMessage : QuestMessageBase { }
    
    public class FailQuestMessage : QuestMessageBase { }
}