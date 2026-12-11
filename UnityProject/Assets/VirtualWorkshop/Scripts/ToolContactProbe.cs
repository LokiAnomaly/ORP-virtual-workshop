using System.Collections.Generic;
using UnityEngine;

namespace VirtualWorkshop
{
    /// <summary>
    /// Local trigger-based contact experiment.
    /// Trigger callbacks are not a network authority or precision tracking guarantee.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class ToolContactProbe : MonoBehaviour
    {
        [SerializeField] private ToolStateController toolState;
        [Min(0f)]
        [SerializeField] private float exposurePerSecond = 0.75f;

        private readonly HashSet<WorkshopPad> contacts = new HashSet<WorkshopPad>();

        private void Reset()
        {
            Collider ownCollider = GetComponent<Collider>();
            ownCollider.isTrigger = true;
            toolState = GetComponentInParent<ToolStateController>();
        }

        private void OnTriggerEnter(Collider other)
        {
            WorkshopPad pad = other.GetComponentInParent<WorkshopPad>();
            if (pad != null) contacts.Add(pad);
        }

        private void OnTriggerExit(Collider other)
        {
            WorkshopPad pad = other.GetComponentInParent<WorkshopPad>();
            if (pad != null) contacts.Remove(pad);
        }

        private void Update()
        {
            if (toolState == null || !toolState.ToolActive || toolState.TriggerValue <= 0f)
                return;

            float exposure = exposurePerSecond * toolState.TriggerValue * Time.deltaTime;
            foreach (WorkshopPad pad in contacts)
            {
                if (pad != null)
                    pad.ApplyExposure(exposure);
            }
        }
    }
}