using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;

public static class SetupPipeline
{
    public static void Run()
    {
        var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
        renderer.renderingMode = RenderingMode.Forward;
        AssetDatabase.CreateAsset(renderer,"Assets/BrinebellRenderer.asset");
        var pipeline = UniversalRenderPipelineAsset.Create(renderer);
        pipeline.supportsHDR = false;
        pipeline.msaaSampleCount = 2;
        AssetDatabase.CreateAsset(pipeline,"Assets/BrinebellPipeline.asset");
        GraphicsSettings.defaultRenderPipeline = pipeline;
        AssetDatabase.SaveAssets();
    }
}
