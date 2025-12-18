using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StressSystem
{
    public class GamePadShakeStressReceiver : MonoBehaviorStressReceiver
    {
        public override void InduceStress(float stress)
        {
            #if ENABLE_INPUT_SYSTEM
            Vibtate(stress, stress, stress);
            #endif
        }
        public void Vibtate(float lowFrequency, float highFrequency, float duration)
        {
            if (Gamepad.current == null) return;
            StartCoroutine(VibrateCoroutine(lowFrequency, highFrequency, duration));
        }
        IEnumerator VibrateCoroutine(float lowFrequency, float highFrequency, float duration)
        {
            Gamepad.current.SetMotorSpeeds(lowFrequency,highFrequency);
            yield return new WaitForSeconds(duration);
            Gamepad.current.SetMotorSpeeds(0f, 0f);
        }
    }
}