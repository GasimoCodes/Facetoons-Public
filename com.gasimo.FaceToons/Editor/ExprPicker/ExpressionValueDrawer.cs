using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using System.ComponentModel;

namespace Gasimo.FaceToons.Editor
{
    [CustomPropertyDrawer(typeof(ExpressionPickerAttribute))]
    public class ExpressionValueDrawer : PropertyDrawer
    {
        private const int MAX_RETRIES = 5;
        public VisualTreeAsset template;

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            Debug.Log("CreatePropertyGUI");

            var container = new VisualElement();
            var defaultField = new PropertyField(property);
            container.Add(defaultField);

            var visualElement = template.Instantiate();
            container.Add(visualElement);
            var gridContainer = visualElement.Q<VisualElement>("Container");
            gridContainer.Clear();

            var targetObject = property.serializedObject.targetObject;
            var fieldInfo = targetObject.GetType().GetField(property.propertyPath);
            var value = fieldInfo.GetValue(targetObject);

            if (value is IExpressionContainer expressionContainer)
            {
                TryLoadExpressions(expressionContainer, gridContainer, 0);
            }

            return container;
        }

        private void TryLoadExpressions(IExpressionContainer container, VisualElement gridContainer, int attempt)
        {
            var expressionMap = container.ExpressionMap;
            if (expressionMap == null && attempt < MAX_RETRIES)
            {
                gridContainer.Clear();
                gridContainer.Add(new Label($"No FrameCollection found (Attempt {attempt + 1}/{MAX_RETRIES})")
                { style = { color = Color.yellow } });

                EditorApplication.delayCall += () =>
                {
                    TryLoadExpressions(container, gridContainer, attempt + 1);
                };
                return;
            }

            if (expressionMap != null)
            {
                gridContainer.Clear();
                for (int i = 0; i < expressionMap.depth; i++)
                {
                    var expressionElement = CreateExpressionElement(expressionMap, i, container);
                    gridContainer.Add(expressionElement);
                }
            }
        }

        private VisualElement CreateExpressionElement(Texture2DArray expressionMap, int index, IExpressionContainer container)
        {
            var element = new VisualElement();
            element.style.flexGrow = 0;
            element.style.width = 60;
            element.style.height = 80;

            Texture2D tex = new Texture2D(expressionMap.width, expressionMap.height, TextureFormat.RGBA32, false);
            var pixelData = expressionMap.GetPixels(index, 2);
            tex.SetPixels(pixelData);
            tex.Apply();

            var textureElement = new VisualElement();
            textureElement.style.flexGrow = 1;
            textureElement.style.backgroundImage = new StyleBackground(tex);

            var label = new Label($"Expr {index}");
            label.style.unityTextAlign = TextAnchor.UpperCenter;

            element.RegisterCallback<ClickEvent>(evt =>
            {
                container.ExpressionValue = index;
                EditorUtility.SetDirty((UnityEngine.Object)container);
                HighlightSelectedExpression(element.parent, index);
            });

            if (container.ExpressionValue == index)
            {
                element.AddToClassList("selected");
            }

            element.Add(textureElement);
            element.Add(label);
            return element;
        }

        private void HighlightSelectedExpression(VisualElement parent, int selectedIndex)
        {
            foreach (var child in parent.Children())
            {
                child.RemoveFromClassList("selected");
            }
            parent.ElementAt(selectedIndex)?.AddToClassList("selected");
        }
    }
}