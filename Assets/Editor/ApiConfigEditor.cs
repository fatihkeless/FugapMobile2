using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ApiConfig))]
public class ApiConfigEditor : Editor
{
    private string newBaseUrl = "";

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        ApiConfig config = (ApiConfig)target;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Base URL Configuration", EditorStyles.boldLabel);
        
        newBaseUrl = EditorGUILayout.TextField("New Base URL", newBaseUrl);

        if (GUILayout.Button("Update Base URL"))
        {
            config.SetBaseUrl(newBaseUrl);
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
        }
    }
} 