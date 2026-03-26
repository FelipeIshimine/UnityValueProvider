using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kodachi.Editor
{
    [CustomPropertyDrawer(typeof(ValueProviderBase), true)]
    public class ValueProviderDrawer : PropertyDrawer
    {
        private static readonly Color ColorAssetBadge  = new(0.30f, 0.80f, 0.45f);
        private static readonly Color ColorInlineBadge = new(0.50f, 0.70f, 1.00f);
        private static readonly Color ColorInlineBorder = new(0.50f, 0.70f, 1.00f, 0.35f);
        private static readonly Color ColorDetachButton = new(0.75f, 0.25f, 0.25f, 0.70f);

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var genericArgs = fieldInfo.FieldType.GetGenericArguments();
            if (genericArgs.Length == 0)
                return new PropertyField(property);

            var dataType      = genericArgs[0];
            var assetBaseType = typeof(ScriptableDataAsset<>).MakeGenericType(dataType);

            var assetProp  = property.FindPropertyRelative("_asset");
            var inlineProp = property.FindPropertyRelative("_inline");

            var root = new VisualElement();

            void Rebuild()
            {
                root.Clear();
                BuildContent(root, property, assetProp, inlineProp, assetBaseType, Rebuild);
                root.Bind(property.serializedObject);
            }

            Rebuild();
            return root;
        }

        private static void BuildContent(
            VisualElement      container,
            SerializedProperty property,
            SerializedProperty assetProp,
            SerializedProperty inlineProp,
            Type               assetBaseType,
            Action             rebuild)
        {
            bool isAssetMode = assetProp.objectReferenceValue != null;

            // ── Header ────────────────────────────────────────────────────────
            var header = new VisualElement();
            header.style.flexDirection = FlexDirection.Row;
            header.style.alignItems    = Align.Center;
            header.style.marginBottom  = 2;

            var fieldLabel = new Label(property.displayName);
            fieldLabel.style.flexGrow                = 1;
            fieldLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.Add(fieldLabel);

            var badge = new Label(isAssetMode ? "ASSET" : "INLINE");
            badge.style.fontSize                = 9;
            badge.style.color                   = isAssetMode ? ColorAssetBadge : ColorInlineBadge;
            badge.style.unityFontStyleAndWeight = FontStyle.Bold;
            badge.style.marginRight             = 2;
            header.Add(badge);

            container.Add(header);

            // ── Asset field ───────────────────────────────────────────────────
            var assetRow = new VisualElement();
            assetRow.style.flexDirection = FlexDirection.Row;
            assetRow.style.alignItems    = Align.Center;
            assetRow.style.marginBottom  = 2;

            var objectField = new ObjectField("Asset") { objectType = assetBaseType };
            objectField.style.flexGrow = 1;
            objectField.value          = assetProp.objectReferenceValue;
            objectField.RegisterValueChangedCallback(e =>
            {
                assetProp.objectReferenceValue = e.newValue;
                assetProp.serializedObject.ApplyModifiedProperties();
                rebuild();
            });
            assetRow.Add(objectField);

            if (isAssetMode)
            {
                var detachButton = new Button(() =>
                {
                    assetProp.objectReferenceValue = null;
                    assetProp.serializedObject.ApplyModifiedProperties();
                    rebuild();
                });
                detachButton.text    = "⊘";
                detachButton.tooltip = "Detach asset and switch to inline data";
                StyleSmallButton(detachButton, ColorDetachButton);
                assetRow.Add(detachButton);
            }

            container.Add(assetRow);

            // ── Inline fields (only when no asset) ───────────────────────────
            if (!isAssetMode)
            {
                var inlineContainer = new VisualElement();
                inlineContainer.style.paddingLeft    = 10;
                inlineContainer.style.marginTop      = 2;
                inlineContainer.style.marginBottom   = 4;
                inlineContainer.style.borderLeftWidth = 2;
                inlineContainer.style.borderLeftColor = ColorInlineBorder;

                var inlineField = new PropertyField(inlineProp, "");
                inlineContainer.Add(inlineField);
                container.Add(inlineContainer);
            }
        }

        private static void StyleSmallButton(Button button, Color backgroundColor)
        {
            button.style.width           = 22;
            button.style.height          = 22;
            button.style.fontSize        = 13;
            button.style.paddingTop      = 0;
            button.style.paddingBottom   = 0;
            button.style.paddingLeft     = 0;
            button.style.paddingRight    = 0;
            button.style.marginLeft      = 4;
            button.style.borderTopWidth  = button.style.borderRightWidth =
            button.style.borderBottomWidth = button.style.borderLeftWidth = 0;
            button.style.borderTopLeftRadius     = button.style.borderTopRightRadius =
            button.style.borderBottomLeftRadius  = button.style.borderBottomRightRadius = 3;
            button.style.backgroundColor = backgroundColor;
            button.style.color           = Color.white;
        }
    }
}
