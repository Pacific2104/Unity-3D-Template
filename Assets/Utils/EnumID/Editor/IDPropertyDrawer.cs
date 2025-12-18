using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ID))]
public class IDPropertyDrawer : PropertyDrawer
{
    private static Dictionary<Type, Dictionary<uint, string>> cachedIDMappings = new();
    private static Dictionary<Type, Dictionary<string, List<(string, uint)>>> cachedHierarchyMappings = new();
    private static Dictionary<Type, HashSet<string>> cachedHiddenCategories = new();

    private void Initialize(Type rootType)
    {
        if (!cachedIDMappings.ContainsKey(rootType))
        {
            cachedIDMappings[rootType] = new Dictionary<uint, string>();
            cachedHierarchyMappings[rootType] = new Dictionary<string, List<(string, uint)>>();
            cachedHiddenCategories[rootType] = new HashSet<string>();

            PopulateIDList(rootType, "", cachedIDMappings[rootType], cachedHierarchyMappings[rootType], cachedHiddenCategories[rootType]);
        }
    }

    private void PopulateIDList(Type type, string parentPath, Dictionary<uint, string> idToNameMap,
                                Dictionary<string, List<(string, uint)>> hierarchyMap, HashSet<string> hiddenCategories)
    {
        List<string> currentChildren = new();

        foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (field.FieldType == typeof(ID))
            {
                ID id = (ID) field.GetValue(null);
                uint idValue = id.GetValue();
                string fullName = field.Name;
                string path = string.IsNullOrEmpty(parentPath) ? fullName : $"{parentPath}/{fullName}";

                if (!idToNameMap.ContainsKey(idValue))
                {
                    idToNameMap[idValue] = path;

                    if (!hierarchyMap.ContainsKey(parentPath))
                    {
                        hierarchyMap[parentPath] = new List<(string, uint)>();
                    }
                    hierarchyMap[parentPath].Add((fullName, idValue));

                    currentChildren.Add(fullName);
                }
            }
        }

        foreach (var nestedType in type.GetNestedTypes(BindingFlags.Public))
        {
            string nestedPath = string.IsNullOrEmpty(parentPath) ? nestedType.Name : $"{parentPath}/{nestedType.Name}";
            PopulateIDList(nestedType, nestedPath, idToNameMap, hierarchyMap, hiddenCategories);
            currentChildren.Add(nestedType.Name);
        }

        if (currentChildren.Count > 0)
        {
            hiddenCategories.Add(parentPath);
        }
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        IDRootAttribute idRootAttribute = null;
        var targetObject = property.serializedObject.targetObject;
        if (targetObject != null)
        {
            // Find the first property in the property path (the field containing the list)
            string[] pathParts = property.propertyPath.Split('.');
            if (pathParts.Length >= 2)
            {
                string parentFieldName = pathParts[0]; // The name of the list field in the parent class
                Type parentType = targetObject.GetType();

                // Retrieve the FieldInfo of the list field in the parent
                FieldInfo field = parentType.GetField(parentFieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field != null)
                {
                    idRootAttribute = field.GetCustomAttribute<IDRootAttribute>();
                }
            }

        }
        if (idRootAttribute == null)
        {
            idRootAttribute = fieldInfo.GetCustomAttribute<IDRootAttribute>();
            if (idRootAttribute == null)
            {
                EditorGUI.LabelField(position, label.text, "Missing [IDRoot] attribute");
                return;
            }
        }

        Type rootType = idRootAttribute.RootType;
        Initialize(rootType);

        Dictionary<uint, string> idToNameMap = cachedIDMappings[rootType];
        Dictionary<string, List<(string, uint)>> hierarchyMap = cachedHierarchyMappings[rootType];
        HashSet<string> hiddenCategories = cachedHiddenCategories[rootType];

        uint currentValue = (uint) property.FindPropertyRelative("mID").intValue;

        string selectedName = idToNameMap.TryGetValue(currentValue, out string foundName) ? foundName.Replace("/", " > ") : "None";

        // 🔹 Split the position into a label and dropdown area
        float labelWidth = EditorGUIUtility.labelWidth; // Unity's default label width
        Rect labelRect = new Rect(position.x, position.y, labelWidth, position.height);
        Rect dropdownRect = new Rect(position.x + labelWidth, position.y, position.width - labelWidth, position.height);

        // Draw the field label
        EditorGUI.LabelField(labelRect, label);

        // Draw the dropdown button
        if (EditorGUI.DropdownButton(dropdownRect, new GUIContent(selectedName), FocusType.Keyboard))
        {
            GenericMenu menu = new();

            menu.AddItem(new GUIContent("None"), currentValue == 0, () =>
            {
                property.FindPropertyRelative("mID").intValue = 0;
                property.serializedObject.ApplyModifiedProperties();
            });

            foreach (var category in hierarchyMap)
            {
                string categoryPath = category.Key.Replace("/", " > ");

                foreach (var (name, id) in category.Value)
                {
                    if (hiddenCategories.Contains(category.Key))
                    {
                        menu.AddItem(new GUIContent($"{categoryPath}/{name}"), currentValue == id, () =>
                        {
                            property.FindPropertyRelative("mID").intValue = (int) id;
                            property.serializedObject.ApplyModifiedProperties();
                        });
                    }
                }
            }

            menu.ShowAsContext();
        }
    }
}
