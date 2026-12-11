using System;
using UnityEngine;

namespace VirtualWorkshop
{
    /// <summary>
    /// Simplified normalized exposure target for interaction testing.
    /// This is not a physical temperature or soldering model.
    /// </summary>
    public sealed class WorkshopPad : MonoBehaviour
    {
        [SerializeField] private string padId = "PAD-01";
        [Min(0.01f)]
        [SerializeField] private float exposureRequired = 1.5f;
        [Min(0f)]
        [SerializeField] private float exposure;

        public string PadId => padId;
        public float Exposure => exposure;
        public float ExposureRequired => exposureRequired;
        public bool IsComplete { get; private set; }

        public event Action<WorkshopPad> Completed;

        public void ApplyExposure(float amount)
        {
            if (IsComplete || amount <= 0f) return;

            exposure = Mathf.Min(exposureRequired, exposure + amount);
            if (exposure < exposureRequired) return;

            IsComplete = true;
            Completed?.Invoke(this);
        }

        private void OnValidate()
        {
            exposureRequired = Mathf.Max(0.01f, exposureRequired);
            exposure = Mathf.Clamp(exposure, 0f, exposureRequired);
        }
    }
}