using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public static class PlayProbe
{
    static PlayProbe()
    {
        if (SessionState.GetBool("probe", false)) EditorApplication.update += Check;
    }

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Brinebell.unity");
        SessionState.SetBool("probe",true);
        EditorApplication.update += Check;
        EditorApplication.EnterPlaymode();
    }

    static int frames;
    static void Check()
    {
        if (!EditorApplication.isPlaying || Camera.main == null || ++frames < 8) return;
        try
        {
            var game = UnityEngine.Object.FindFirstObjectByType<Brinebell.BrinebellGame>();
            game.Probe();
            Debug.Log("PROBE PASSED");
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            EditorApplication.Exit(1);
        }
    }
}
