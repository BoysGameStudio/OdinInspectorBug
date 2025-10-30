using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(FixedPoint))]
public class FPPropertyDrawer : PropertyDrawer
{
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUIUtility.singleLineHeight;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        SerializedProperty valueProp = property.FindPropertyRelative("value");
        if (valueProp != null)
        {
            float currentValue = (float)valueProp.longValue / FixedPoint.SCALE;
            float newValue = EditorGUI.FloatField(position, label, currentValue);

            if (newValue != currentValue)
            {
                valueProp.longValue = (long)(newValue * FixedPoint.SCALE + 0.5f);
            }
        }
        else
        {
            EditorGUI.LabelField(position, label, "FP value not found");
        }

        EditorGUI.EndProperty();
    }
}