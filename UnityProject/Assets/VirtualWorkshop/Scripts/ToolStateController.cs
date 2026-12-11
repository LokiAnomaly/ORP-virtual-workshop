using System;
using UnityEngine;

namespace VirtualWorkshop
{
    /// <summary>
    /// Local presentation state for a workshop tool.
    /// This component does not read VRChat tracking or synchronize network state.
    /// </summary>
    public sealed class ToolStateController : MonoBehaviour
    {
        [Range(0f, 1f)]
        [SerializeField] private float triggerValue;

        [SerializeField] private bool toolActive;

        [Range(0f, 1f)]
        [SerializeField] private float heatVisual;

        public float TriggerValue => triggerValue;
        public bool ToolActive => toolActive;
        public float HeatVisual => heatVisual;

        public event Action<ToolStateController> StateChanged;

        public void SetTrigger(float value)
        {
            float next = Mathf.Clamp01(value);
            if (Mathf.Approximately(triggerValue, next)) return;

            triggerValue = next;
            StateChanged?.Invoke(this);
        }

        public void SetActive(bool value)
        {
            if (toolActive == value) return;

            toolActive = value;
            StateChanged?.Invoke(this);
        }

        public void SetHeatVisual(float value)
        {
            float next = Mathf.Clamp01(value);
            if (Mathf.Approximately(heatVisual, next)) return;

            heatVisual = next;
            StateChanged?.Invoke(this);
        }

        private void OnValidate()
        {
            triggerValue = Mathf.Clamp01(triggerValue);
            heatVisual = Mathf.Clamp01(heatVisual);
        }
    }
}