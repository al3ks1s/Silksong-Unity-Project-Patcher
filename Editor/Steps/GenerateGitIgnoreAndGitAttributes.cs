using Cysharp.Threading.Tasks;
using Nomnom.UnityProjectPatcher.Editor;
using Nomnom.UnityProjectPatcher.Editor.Steps;
using System.IO;
using UnityEngine;

namespace Silksong.ProjectPatcher.Editor.Steps
{
    public readonly struct GenerateGitIgnoreAndGitAttributes : IPatcherStep
    {

        private readonly string _appendString;

        public GenerateGitIgnoreAndGitAttributes(string appendString = "")
        {
            _appendString = appendString;
        }

        // runs when its this step's turn
        // add async to await operations when needed
        public UniTask<StepResult> Run()
        {
            var settings = this.GetSettings();

            var gitignoreText = Resources.Load<TextAsset>("Silksong/Silksong.gitignore").text + $"\n{_appendString}";
            var ignoreOutputPath = Path.Combine(Application.dataPath, "..", ".gitignore");
            gitignoreText = gitignoreText.Replace("$GAME_NAME$", settings.GameName.Replace(" ", string.Empty));
            File.WriteAllText(ignoreOutputPath, gitignoreText);

            var gitattributesText = Resources.Load<TextAsset>("Silksong/Silksong.gitattributes").text + $"\n{_appendString}";
            var attributesOutputPath = Path.Combine(Application.dataPath, "..", ".gitattributes");
            File.WriteAllText(attributesOutputPath, gitattributesText);

            return UniTask.FromResult(StepResult.Success);
        }

        // runs when the executor succeeds or fails
        public void OnComplete(bool failed) { }

        
    }
}