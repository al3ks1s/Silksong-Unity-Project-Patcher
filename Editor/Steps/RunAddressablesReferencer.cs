using AddressableReferencer.Editor.Analyzer;
using AddressableReferencer.Editor.Settings;
using Cysharp.Threading.Tasks;
using Nomnom.UnityProjectPatcher.Editor;
using Nomnom.UnityProjectPatcher.Editor.Steps;
using System.IO;

namespace Silksong.ProjectPatcher.Editor.Steps
{
    public readonly struct RunAddressablesReferencer : IPatcherStep
    {
        // runs when its this step's turn
        // add async to await operations when needed
        public UniTask<StepResult> Run()
        {
            if (!IsReferencerAvailable())
                return UniTask.FromResult(StepResult.Failure);

            if (!RunAnalyzer())
                return UniTask.FromResult(StepResult.Failure);


            return UniTask.FromResult(StepResult.Success);
        }

        // runs when the executor succeeds or fails
        public void OnComplete(bool failed) { }
    
        public bool RunAnalyzer()
        {

            CatalogAnalyzer analyzer = TryGetAnalyzer();

            if (analyzer == null)
                return false;

            analyzer.IdentifyGroups();
            analyzer.ProcessBuiltInBundle();
            analyzer.ProcessGroups();

            return true;
        }

        private CatalogAnalyzer TryGetAnalyzer()
        {;

            ComputeExternalStreamingAssetPath();

            CatalogAnalyzer analyzer = new CatalogAnalyzer(AddressableReferencerDefaultObject.Settings.ExternalStreamingAssetsFolder);
            string catalogPath = analyzer.TryFindCatalog();

            if (catalogPath.Equals(string.Empty))
            {
                return null;
            }

            if (!analyzer.LoadCatalog(catalogPath))
            {
                return null;
            }

            return analyzer;
        }

        private void ComputeExternalStreamingAssetPath()
        {
            // Adapt for different platforms
            string StreamingAssetPath = Path.Combine(this.GetUserSettings().GameFolderPath, "Hollow Knight Silksong_Data", "StreamingAssets", "aa");
            AddressableReferencerDefaultObject.Settings.ExternalStreamingAssetsFolder = StreamingAssetPath;
        }

        private bool IsReferencerAvailable()
        {
            return AddressableReferencerDefaultObject.SettingsExists;
        }
    }
}