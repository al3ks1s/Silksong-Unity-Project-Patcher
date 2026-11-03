using AddressableReferencer.Editor.Analyzer;
using AddressableReferencer.Editor.Settings;
using Cysharp.Threading.Tasks;
using Nomnom.UnityProjectPatcher.Editor.Steps;
using System.IO;
using UnityEditor;
using UnityEditor.Rendering;

namespace Silksong.ProjectPatcher.Editor.Steps
{
    public readonly struct SetSpecificSettings : IPatcherStep
    {
        // runs when its this step's turn
        // add async to await operations when needed
        public UniTask<StepResult> Run()
        {
            EditorSettings.spritePackerMode = SpritePackerMode.BuildTimeOnlyAtlas;


            return UniTask.FromResult(StepResult.Success);
        }

        // runs when the executor succeeds or fails
        public void OnComplete(bool failed) { }

        
    }
}