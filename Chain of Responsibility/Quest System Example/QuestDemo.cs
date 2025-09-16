using System.Collections;
using UnityEngine;

namespace Chain_of_Responsibility
{
    public class QuestDemo : MonoBehaviour
    {
        [SerializeField] QuestManager questManager;

        private void Start()
        {
            IEnumerable questId = new [] { 1, 2, 3 };

            questManager.RegisterQuest(new Quest() { Id = questId , Name = "Find the treasure" });
            
            questManager.UpdateQuest(new StartQuestMessage() { QuestId = questId });
            questManager.UpdateQuest(new CompleteQuestMessage() { QuestId = questId });
            questManager.UpdateQuest(new FailQuestMessage() { QuestId = questId });
        }
    }
}