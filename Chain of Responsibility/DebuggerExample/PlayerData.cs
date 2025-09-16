using System;
using UnityEngine;

namespace Chain_of_Responsibility.DebuggerExample
{
    [Serializable]
    public struct PlayerData
    {
        public int health;
        public Vector3 position;

        public PlayerData(int health, Vector3 position)
        {
            this.health = health;
            this.position = position;
        }
    }
}