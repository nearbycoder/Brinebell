using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Brinebell.Editor
{
    public static class ReleaseBuild
    {
        // Invoke with -buildTarget <platform> -executeMethod Brinebell.Editor.ReleaseBuild.Run.
        public static void Run()
        {
            BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
            var platform = NamedBuildTarget.FromBuildTargetGroup(BuildPipeline.GetBuildTargetGroup(target));
            PlayerSettings.SetApplicationIdentifier(platform, "com.nearbycoder.brinebell");
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            string path;
            switch (target)
            {
                case BuildTarget.StandaloneWindows64: path = "Windows/Brinebell.exe"; break;
                case BuildTarget.StandaloneLinux64: path = "Linux/Brinebell.x86_64"; break;
                case BuildTarget.StandaloneOSX: path = "macOS/Brinebell.app"; break;
                case BuildTarget.iOS: path = "iOS"; break;
                case BuildTarget.Android:
                    EditorUserBuildSettings.buildAppBundle = false;
                    PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
                    PlayerSettings.SetScriptingBackend(platform, ScriptingImplementation.IL2CPP);
                    path = "Brinebell.apk";
                    break;
                case BuildTarget.WebGL:
                    // Pages serves static files without a custom Content-Encoding configuration.
                    PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
                    PlayerSettings.WebGL.decompressionFallback = true;
                    path = "Web";
                    break;
                default: throw new BuildFailedException("Unsupported platform " + target);
            }
            if (platform == NamedBuildTarget.Standalone)
                PlayerSettings.SetScriptingBackend(platform, ScriptingImplementation.CoreCLR);
            var options = new BuildPlayerOptions {
                scenes = new[] { "Assets/Scenes/Brinebell.unity" },
                locationPathName = Path.Combine("Builds", path),
                target = target,
                options = BuildOptions.None
            };
            Directory.CreateDirectory(Path.GetDirectoryName(options.locationPathName));
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException(target + " build failed with " + report.summary.totalErrors + " errors.");
            Debug.Log("Brinebell built at " + report.summary.outputPath);
        }
    }
}
