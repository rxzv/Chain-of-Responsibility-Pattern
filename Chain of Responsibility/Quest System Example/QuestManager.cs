using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Chain_of_Responsibility
{
    public class QuestManager : MonoBehaviour
    {
        Dictionary<IEnumerable, Quest> quests = new();
        IQuestProcessor chain;

        private void Awake()
        {
            chain = new StartQuestProcessor();
            chain.SetNext(new CompleteQuestProcessor())
                 .SetNext(new FailQuestProcessor());
        }
        
        public void RegisterQuest(Quest quest) => quests.Add(quest.Id, quest);
        
        public void UpdateQuest(QuestMessageBase message) => chain.Process(message, quests);
    }
}