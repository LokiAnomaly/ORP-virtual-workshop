using UnityEngine;

namespace VirtualWorkshop
{
    /// <summary>
    /// Narrow input boundary for the prototype.
    /// Call SetInput from a test control or a future platform-specific adapter.
    /// No face-tracking or OSC API is assumed here.
    /// </summary>
    public sealed class ToolInputAdapter : MonoBehaviour
    {
        [SerializeField] private ToolStateController target;
        [SerializeField] private bool requireActiveForTrigger = true;

        public void SetInput(float trigger, bool active, float heatVisual)
        {
            if (target == null)
            {
                Debug.LogWarning("ToolInputAdapter has no ToolStateController reference.", this);
                return;
            }

            target.SetActive(active);
            target.SetHeatVisual(heatVisual);
            target.SetTrigger(requireActiveForTrigger && !active ? 0f : trigger);
        }

        private void OnValidate()
        {
            if (target == null)
                target = GetComponent<ToolStateController>();
        }
    }
}