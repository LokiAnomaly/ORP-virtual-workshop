using UnityEngine;

namespace VirtualWorkshop
{
    /// <summary>
    /// Minimal local debug overlay for the editor prototype.
    /// </summary>
    public sealed class WorkshopDebugOverlay : MonoBehaviour
    {
        [SerializeField] private WorkshopSessionController session;
        [SerializeField] private ToolStateController tool;
        [SerializeField] private bool visible = true;

        private string latestEvent = "No events recorded.";

        private void OnEnable()
        {
            if (session != null)
                session.EventRecorded += HandleEvent;
        }

        private void OnDisable()
        {
            if (session != null)
                session.EventRecorded -= HandleEvent;
        }

        private void HandleEvent(string message)
        {
            latestEvent = message;
        }

        private void OnGUI()
        {
            if (!visible) return;

            GUILayout.BeginArea(new Rect(12f, 12f, 340f, 150f), GUI.skin.box);
            GUILayout.Label("VIRTUAL WORKSHOP — LOCAL DEBUG");
            GUILayout.Label(tool == null
                ? "Tool: not assigned"
                : $"Tool active: {tool.ToolActive} | Trigger: {tool.TriggerValue:0.00} | Heat visual: {tool.HeatVisual:0.00}");
            GUILayout.Label("Last event: " + latestEvent);
            GUILayout.Label("LOCAL ONLY — NOT NETWORK SYNCHRONIZED");
            GUILayout.EndArea();
        }
    }
}