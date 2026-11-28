using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.Inspectors
{
    [CustomEditor(typeof(MoveAnimator))]
    [CanEditMultipleObjects]
    internal sealed class MoveAnimatorEditor : ComponentInspector
    {
        protected override string Title => "Move Animator";
        protected override string[] RequiredReferences => new[] { "tickDriver", "moveTransform" };

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (MoveAnimator)target;
            AddAction(root, "Refresh Targets From Children", () =>
            {
                Undo.RecordObject(component, "Refresh MoveAnimator targets");
                component.RefreshTargetsFromChildren();
                PrefabUtility.RecordPrefabInstancePropertyModifications(component);
            }, playMode: false);
            AddAction(root, "Snap to Current Target", () =>
            {
                if (!component.moveTransform) return;
                Undo.RecordObject(component.moveTransform, "Snap MoveAnimator target");
                component.SnapToCurrentTarget();
                PrefabUtility.RecordPrefabInstancePropertyModifications(component.moveTransform);
            }, playMode: false);
        }
    }
}
