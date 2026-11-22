using Cysharp.Threading.Tasks;
using Nomnom.UnityProjectPatcher.Editor.Steps;

namespace Silksong.ProjectPatcher.Editor.Steps
{
    public readonly struct DummyStep : IPatcherStep
    {
        // runs when its this step's turn
        // add async to await operations when needed
        public UniTask<StepResult> Run()
        {
            return UniTask.FromResult(StepResult.Success);
        }

        // runs when the executor succeeds or fails
        public void OnComplete(bool failed) { }
    }
}