using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TestPlayer))]
public class TestPlayerEditor : Editor
{
    private const int TestDamage = 10;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying))
        {
            if (GUILayout.Button($"Test Damage (-{TestDamage})"))
                ((TestPlayer)target).TakeDamage(TestDamage);
        }
    }
}
