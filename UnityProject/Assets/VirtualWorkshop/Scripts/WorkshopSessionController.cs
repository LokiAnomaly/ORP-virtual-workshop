using System;
using System.Collections.Generic;
using UnityEngine;

namespace VirtualWorkshop
{
    /// <summary>
    /// Local session observer for the first single-client prototype.
    /// Multiplayer authority, persistence and replication are intentionally out of scope.
    /// </summary>
    public sealed class WorkshopSessionController : MonoBehaviour
    {
        [SerializeField] private List<WorkshopPad> pads = new List<WorkshopPad>();

        public event Action<string> EventRecorded;

        private void OnEnable()
        {
            foreach (WorkshopPad pad in pads)
                Subscribe(pad);
        }

        private void OnDisable()
        {
            foreach (WorkshopPad pad in pads)
            {
                if (pad != null)
                    pad.Completed -= HandlePadCompleted;
            }
        }

        public void RegisterPad(WorkshopPad pad)
        {
            if (pad == null || pads.Contains(pad)) return;

            pads.Add(pad);
            if (isActiveAndEnabled) Subscribe(pad);
        }

        public void Record(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;

            Debug.Log("[VirtualWorkshop] " + message, this);
            EventRecorded?.Invoke(message);
        }

        private void Subscribe(WorkshopPad pad)
        {
            if (pad != null)
            {
                pad.Completed -= HandlePadCompleted;
                pad.Completed += HandlePadCompleted;
            }
        }

        private void HandlePadCompleted(WorkshopPad pad)
        {
            Record("Pad completed: " + pad.PadId);
        }
    }
}