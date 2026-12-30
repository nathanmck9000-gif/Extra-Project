using UnityEditor;
using UnityEngine;

namespace ArcadeShooter.Infrastructure.DependencyInjection
{
    [CustomPropertyDrawer(typeof(InjectAttribute))]
    public class InjectPropertyDrawer : PropertyDrawer
    {
        private Texture2D _icon;

        private Texture2D LoadIcon()
        {
            if (_icon == null)
            {
                _icon = AssetDatabase.LoadAssetAtPath<Texture2D>(
                    "Assets/ArcadeShooter/Runtime/Infrastructure/DependencyInjection/Editor/injection_icon.png");
            }

            return _icon;
        }


        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var icon = LoadIcon();
            var iconRect = new Rect(position.x, position.y, 20, 20);
            position.xMin += 24;

            if (_icon != null)
            {
                var savedColor = GUI.color;

                if (property.propertyType == SerializedPropertyType.ObjectReference)
                    GUI.color = property.objectReferenceValue == null ? savedColor : Color.green;

                GUI.DrawTexture(iconRect, icon);
                GUI.color = savedColor;
            }

            EditorGUI.PropertyField(position, property, label);
        }
    }
}
