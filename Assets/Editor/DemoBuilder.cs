using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using NexusAdventure.Runtime;
namespace NexusAdventure.Editor
{
    public static class DemoBuilder
    {
        const string Folder="Assets/Generated", ScenePath=Folder+"/Demo.unity";
        [MenuItem("NexusAdventure/Generate Demo Scene")]
        public static void Generate()
        {
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets","Generated");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var config=AssetDatabase.LoadAssetAtPath<LevelConfig>(Folder+"/Level.asset");if(!config){config=ScriptableObject.CreateInstance<LevelConfig>();AssetDatabase.CreateAsset(config,Folder+"/Level.asset");}if(!config.Valid)throw new InvalidOperationException("Invalid level config");var root=new GameObject("Expedition");root.AddComponent<ExpeditionController>().config=config;
            if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new InvalidOperationException("Scene save failed");
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
            AssetDatabase.SaveAssets();
        }
        public static void BuildLinux()
        {
            Generate();Directory.CreateDirectory("Builds");
            var result=BuildPipeline.BuildPlayer(new[]{ScenePath},"Builds/NexusAdventure.x86_64",BuildTarget.StandaloneLinux64,BuildOptions.None);
            if(result.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Build did not succeed");
        }
        public static void BuildMac()
        {
            Generate();Directory.CreateDirectory("Builds");
            var result=BuildPipeline.BuildPlayer(new[]{ScenePath},"Builds/NexusAdventure.app",BuildTarget.StandaloneOSX,BuildOptions.None);
            if(result.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("macOS build did not succeed");
        }
    }
}
