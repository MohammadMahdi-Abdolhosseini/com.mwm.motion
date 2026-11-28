using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.Inspectors
{
    [CustomEditor(typeof(PupilAnimator))]
    [CanEditMultipleObjects]
    internal sealed class PupilAnimatorEditor : ComponentInspector
    {
        protected override string Title => "Pupil Animator";
        protected override string[] RequiredReferences => new[] { "tickDriver" };

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (PupilAnimator)target;
            AddAction(root, "Reset Pupils", component.ResetPupilsToStart);
        }
    }
}
