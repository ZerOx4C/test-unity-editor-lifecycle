using UnityEditor;
using UnityEngine;

namespace Demo.Editor
{
    [CustomPropertyDrawer(typeof(DemoData))]
    public class DemoDataDrawer : PropertyDrawer
    {
        private readonly int _drawerId = DemoShared.GetId();

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            GUI.Label(position, $"ID: {_drawerId}");
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight;
        }
    }
}
