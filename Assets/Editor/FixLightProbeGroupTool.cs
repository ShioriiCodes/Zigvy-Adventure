using UnityEditor;
using UnityEngine;

/// <summary>
/// One-click fix for the Light Probe Group tool NullRef + unbalanced GUIClips error.
/// Run once when the error appears. Safe to keep in project.
/// </summary>
public static class FixLightProbeGroupTool
{
    [MenuItem("ZigvyAdventure/Fix Light Probe Group tool error")]
    public static void RunFix()
    {
        // Clear selection so the Scene view stops using the Light Probe Group tool.
        Selection.activeGameObject = null;
        Selection.activeObject = null;

        // Force the standard Move tool so no custom Editor Tool is active.
        Tools.current = Tool.Move;

        Debug.Log("Fix applied: selection cleared, tool set to Move. The Light Probe Group error should stop. If the Scene view still shows the error, click in the Scene view once or restart Unity.");
    }
}
