using UnityEditor;
using UnityEngine;

public static class DuplicateRenamePreferences
{
    private const string EnabledKey = "AssetDuplicateNaming_Enabled";
    private const string ZeroPaddingKey = "AssetDuplicateNaming_ZeroPadding";

    public static bool Enabled
    {
        get => EditorPrefs.GetBool(EnabledKey, false);
        set => EditorPrefs.SetBool(EnabledKey, value);
    }

    public static int ZeroPadding
    {
        get => EditorPrefs.GetInt(ZeroPaddingKey, 0);
        set => EditorPrefs.SetInt(ZeroPaddingKey, Mathf.Clamp(value, 0, 5));
    }

    [SettingsProvider]
    public static SettingsProvider CreateSettingsProvider()
    {
        return new SettingsProvider("Preferences/Asset Duplicate Naming", SettingsScope.User)
        {
            label = "Asset Duplicate Naming",
            guiHandler = _ =>
            {
                EditorGUILayout.LabelField("Duplicate Rename Settings", EditorStyles.boldLabel);
                EditorGUILayout.Space();

                Enabled = EditorGUILayout.Toggle(
                    "Enable Custom Naming",
                    Enabled
                );

                using (new EditorGUI.DisabledScope(!Enabled))
                {
                    ZeroPadding = EditorGUILayout.IntSlider(
                        "Zero Padding",
                        ZeroPadding,
                        0,
                        5
                    );

                    EditorGUILayout.HelpBox(
                        ZeroPadding == 0
                            ? "Example: a_1"
                            : $"Example: a_{new string('0', ZeroPadding - 1)}1",
                        MessageType.Info
                    );
                }
            }
        };
    }
}
