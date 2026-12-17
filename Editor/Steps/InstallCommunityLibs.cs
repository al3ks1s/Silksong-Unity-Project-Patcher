using Cysharp.Threading.Tasks;
using Nomnom.UnityProjectPatcher.Editor.Steps;
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;

namespace Silksong.ProjectPatcher.Editor.Steps
{
    public readonly struct InstallCommunityLibs : IPatcherStep
    {
        // runs when its this step's turn
        // add async to await operations when needed
        public UniTask<StepResult> Run()
        {

            var packageList = Client.List(false, false);
            while (true)
            {
                if (packageList.IsCompleted) break;
                if (packageList.Status == StatusCode.Failure && packageList.Error != null)
                {
                    EditorUtility.ClearProgressBar();
                    throw new Exception($"Failed to list packages! [{packageList.Error.errorCode}] {packageList.Error.message}");
                }
            }

            var existingPackage = packageList.Result.ToList().Find(p => p.name == "fr.al3ks1s.silksongcommunitylibseditor");
            if (existingPackage == null)
                Client.Add("https://github.com/al3ks1s/WeaverSDK.git");

            return UniTask.FromResult(StepResult.Success);
        }

        // runs when the executor succeeds or fails
        public void OnComplete(bool failed) { }
    }
}