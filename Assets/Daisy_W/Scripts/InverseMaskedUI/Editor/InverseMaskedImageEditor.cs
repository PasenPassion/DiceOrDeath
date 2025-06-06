using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

[CustomEditor(typeof(InverseMaskedImage))]
public class InverseMaskedImageEditor : ImageEditor
{
    public override void OnInspectorGUI()
    {
        // 先绘制原本的 Image Inspector
        base.OnInspectorGUI();

        // 获取目标组件
        InverseMaskedImage myTarget = (InverseMaskedImage)target;

        // 绘制自定义字段
        myTarget.maskRect = (RectTransform)EditorGUILayout.ObjectField(
            "Mask Rect",
            myTarget.maskRect,
            typeof(RectTransform),
            true
        );
    }
}
