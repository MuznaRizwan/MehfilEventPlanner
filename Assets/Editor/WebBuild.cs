using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Builds the web version into Build/Web. Use the Mehfil menu, or run it from the command line
// with -executeMethod WebBuild.Build.
public static class WebBuild
{
    private const string OutputFolder = "Build/Web";

    [MenuItem("Mehfil/Build For Web")]
    public static void Build()
    {
        BuildReport report = BuildPipeline.BuildPlayer(
            EditorBuildSettings.scenes, OutputFolder, BuildTarget.WebGL, BuildOptions.None);

        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException("Web build failed: " + report.summary.totalErrors + " errors.");

        Debug.Log("Web build saved to " + OutputFolder);
    }
}
