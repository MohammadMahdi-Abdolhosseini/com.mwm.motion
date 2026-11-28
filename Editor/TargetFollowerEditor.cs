using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.Inspectors
{
    [CustomEditor(typeof(TargetFollower))]
    [CanEditMultipleObjects]
    internal sealed class TargetFollowerEditor : ComponentInspector
    {
        protected override string Title => "Target Follower";
        protected override string[] RequiredReferences => new[] { "tickDriver", "target" };

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (TargetFollower)target;
            AddAction(root, "Fit Rect to Target", component.FitRectToTarget);
        }
    }
}
