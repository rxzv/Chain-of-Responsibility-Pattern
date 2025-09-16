using UnityEngine;

namespace Chain_of_Responsibility.DebuggerExample
{
    public class DebugDemo : MonoBehaviour
    {
        [SerializeField] DebugToolkit debugToolkit;

        private void Start()
        {
            debugToolkit.Log(new GeneralDebugMessage("Application started"));
            debugToolkit.Log(new StateSaveMessage("player_state", new PlayerData(100, Vector3.zero)));
            debugToolkit.Log (null);
        }
    }
}