using UnityEngine;

namespace StressSystem
{
    public abstract class MonoBehaviorStressReceiver : MonoBehaviour, IStressReceiver
    {
        public abstract void InduceStress(float stress);
    }
}