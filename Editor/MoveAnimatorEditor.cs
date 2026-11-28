using UnityEngine;

[UnityEditor.CustomEditor(typeof(MoveAnimator))]
internal sealed class MoveAnimatorEditor : UnityEditor.Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        MoveAnimator m = (MoveAnimator)target;
        GUILayout.Space(6);
        if (GUILayout.Button("Refresh Targets From Children"))
        {
            UnityEditor.Undo.RecordObject(m, "Refresh MoveAnimator targets");
            m.RefreshTargetsFromChildren();
            UnityEditor.EditorUtility.SetDirty(m);
        }

        if (GUILayout.Button("Snap To Current Target"))
        {
            UnityEditor.Undo.RecordObject(m, "Snap MoveAnimator to target");
            m.SnapToCurrentTarget();
            UnityEditor.EditorUtility.SetDirty(m);
        }
    }
}
