using System.Collections;
using System.Collections.Generic;

namespace Chain_of_Responsibility
{
    public abstract class QuestProcessorBase : IQuestProcessor
    {
        IQuestProcessor next;
        
        public IQuestProcessor SetNext(IQuestProcessor processor) => next = processor;

        public virtual void Process(QuestMessageBase message, Dictionary<IEnumerable, Quest> quests) => next?.Process(message, quests);
    }
}