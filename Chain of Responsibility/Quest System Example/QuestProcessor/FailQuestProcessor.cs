using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Chain_of_Responsibility
{
    public class FailQuestProcessor : QuestProcessorBase
    {
        public override void Process(QuestMessageBase message, Dictionary<IEnumerable, Quest> quests)
        {
            Debug.Log($"{GetType().Name}: Processing message of type {message.GetType().Name}");

            if (message is StartQuestMessage startMessage && quests.TryGetValue(startMessage.QuestId, out var quest))
            {
                if (quest.State == QuestState.InProgress)
                {
                    quest.State = QuestState.Failed;
                    Debug.Log($"Quest {quest.Name} failed");
                }
                
                return;
            }
            base.Process(message, quests);
        }
    }
}