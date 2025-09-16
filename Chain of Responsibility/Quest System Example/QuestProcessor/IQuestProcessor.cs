using System.Collections;
using System.Collections.Generic;

namespace Chain_of_Responsibility
{
    public interface IQuestProcessor
    {
        IQuestProcessor SetNext(IQuestProcessor processor);
        void Process(QuestMessageBase message, Dictionary<IEnumerable, Quest> quests);
    }
}