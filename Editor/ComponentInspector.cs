using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Mwm.Motion.Inspectors
{
    internal abstract class ComponentInspector : Editor
    {
        private static readonly Color Accent = new(0.12f, 0.36f, 0.46f);
        protected abstract string Title { get; }
        protected virtual string[] RequiredReferences => System.Array.Empty<string>();

        public sealed override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            root.style.marginTop = 5;
            root.style.marginBottom = 8;

            var header = new VisualElement();
            header.style.backgroundColor = Accent;
            header.style.paddingLeft = 12;
            header.style.paddingTop = 8;
            header.style.paddingBottom = 8;
            header.style.marginBottom = 8;
            header.style.borderTopLeftRadius = 5;
            header.style.borderTopRightRadius = 5;

            var title = new Label(Title);
            title.style.color = Color.white;
            title.style.fontSize = 15;
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.Add(title);
            root.Add(header);

            foreach (string reference in RequiredReferences)
            {
                var property = serializedObject.FindProperty(reference);
                if (property == null) continue;

                var warning = new HelpBox($"Assign {property.displayName} to use this component.", HelpBoxMessageType.Warning);
                root.Add(warning);
                SetWarningVisibility(warning, property);
                root.TrackPropertyValue(property, value => SetWarningVisibility(warning, value));
            }

            var settings = new VisualElement();
            InspectorElement.FillDefaultInspector(settings, serializedObject, this);
            var script = settings.Q<PropertyField>("PropertyField:m_Script");
            if (script != null) script.style.display = DisplayStyle.None;
            root.Add(settings);

            AddActions(root);
            return root;
        }

        protected virtual void AddActions(VisualElement root) { }

        protected static void AddAction(VisualElement root, string label, System.Action action, bool playMode = true)
        {
            var button = new Button(action) { text = label };
            button.style.marginTop = 4;
            button.style.minHeight = 23;
            button.style.borderLeftWidth = 3;
            button.style.borderLeftColor = Accent;
            button.SetEnabled(!playMode || EditorApplication.isPlaying);
            root.Add(button);
        }

        private static void SetWarningVisibility(HelpBox warning, SerializedProperty reference)
        {
            warning.style.display = !reference.hasMultipleDifferentValues && reference.objectReferenceValue == null
                ? DisplayStyle.Flex
                : DisplayStyle.None;
        }
    }
}
