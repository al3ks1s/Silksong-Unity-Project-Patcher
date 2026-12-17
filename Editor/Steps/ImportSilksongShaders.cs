using Cysharp.Threading.Tasks;
using Nomnom.UnityProjectPatcher.Editor;
using Nomnom.UnityProjectPatcher.Editor.Steps;
using System;
using System.Collections;
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace Silksong.ProjectPatcher.Editor.Steps
{
    public readonly struct ImportSilksongShaders : IPatcherStep
    {

        [MenuItem("Tools/Silksong Patcher/Import Silksong Shaders")]
        public static void FixTextures()
        {
            try
            {
                var step = new ImportSilksongShaders();
                step.Run().Forget();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                EditorUtility.ClearProgressBar();
            }
        }

        // Shaders from https://github.com/GamingInfinite/HKSSWindowsShaderFiles

        // runs when its this step's turn
        // add async to await operations when needed
        public UniTask<StepResult> Run()
        {
            var settings = this.GetSettings();

            var projectPath = settings.ProjectGameAssetsPath;
            //var projectPath = "Assets";

            var tempPath = UnityEditor.FileUtil.GetUniqueTempPathInProject();
            var extractDir = Path.Combine(Path.GetDirectoryName(tempPath), Path.GetFileNameWithoutExtension(tempPath)) + "_extracted";

            try { 

                var uwr = new UnityWebRequest("https://github.com/GamingInfinite/HKSSWindowsShaderFiles/archive/refs/heads/main.zip");
            
                DownloadHandlerFile dhf = new DownloadHandlerFile(tempPath);
                dhf.removeFileOnAbort = true;

                uwr.downloadHandler = dhf;
                uwr.timeout = 60;

                var op = uwr.SendWebRequest();
                while (!op.isDone) { System.Threading.Thread.Sleep(1); }

                if (uwr.result != UnityWebRequest.Result.Success)
                    throw new Exception(uwr.error);


                if (Directory.Exists(extractDir))
                    Directory.Delete(extractDir, true);

                ZipFile.ExtractToDirectory(tempPath, extractDir);
                var root = Path.Combine(extractDir, "HKSSWindowsShaderFiles-main");

                var files = Directory.GetFiles(extractDir, "*", SearchOption.AllDirectories);
                foreach (var file in files)
                {
                    if (Path.GetFileName(file).Equals("README.md", StringComparison.OrdinalIgnoreCase))
                        continue;

                    var targetPath = Path.Combine(projectPath, Path.GetRelativePath(root, file));
                    Directory.CreateDirectory(Path.GetDirectoryName(targetPath));
                    File.Copy(file, targetPath, true);
                }

            } 
            finally
            {
                if (File.Exists(tempPath)) File.Delete(tempPath);
                if (Directory.Exists(extractDir)) Directory.Delete(extractDir, true);
            }

            return UniTask.FromResult(StepResult.Success);
        }

        // runs when the executor succeeds or fails
        public void OnComplete(bool failed) { }


    }
}