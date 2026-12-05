# if ADDRESSABLES_REFERENCER_AVAILABLE
using AddressableReferencer.Editor.Analyzer;
using AddressableReferencer.Editor.Settings;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
#endif

using Cysharp.Threading.Tasks;
using Nomnom.UnityProjectPatcher.Editor;
using Nomnom.UnityProjectPatcher.Editor.Steps;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Silksong.ProjectPatcher.Editor.Steps
{
    public readonly struct RunAddressablesReferencer : IPatcherStep
    {

    #if ADDRESSABLES_AVAILABLE
        public static AddressableAssetSettings AddressableSettings
        {
            get { return AddressableAssetSettingsDefaultObject.Settings; }
        }
    #endif
    #if ADDRESSABLES_REFERENCER_AVAILABLE
        public static AddressableReferencerSettings ReferencerSettings
        {
            get { return AddressableReferencerDefaultObject.Settings; }
        }
    #endif


        // runs when its this step's turn
        // add async to await operations when needed
        public UniTask<StepResult> Run()
        {

        #if ADDRESSABLES_REFERENCER_AVAILABLE
            if (!IsReferencerAvailable())
            {
                if (EditorUtility.DisplayDialog("Create Addressables Settings", "Addressables referencer needs Settings to be created in order to run the analysis.\n\nCreate Settings?", "Yes", "No"))
                {
                    CreateAddressablesSettings();
                }
                else
                {
                    EditorUtility.DisplayDialog("Addressables Referencer", "No Referencer setting asset was found. The automatic analysis cannot occur, please follow the manual process. \n\n https://github.com/al3ks1s/AddressablesReferencer", "Ok");
                    return UniTask.FromResult(StepResult.Success);
                }
            }

            ClearExistingReferences();

            if (!RunAnalyzer())
                return UniTask.FromResult(StepResult.Failure);
        #else
            EditorUtility.DisplayDialog("Addressables Referencer", "Addressables Referencer is not installed, please follow the installation & usage instruction to link Game-side assets to editor-side ones\n\n https://github.com/al3ks1s/AddressablesReferencer", "Ok");
        #endif

            return UniTask.FromResult(StepResult.Success);
        }

        // runs when the executor succeeds or fails
        public void OnComplete(bool failed) { }


    #if ADDRESSABLES_REFERENCER_AVAILABLE

        public void CreateAddressablesSettings()
        {
            if (!AddressableAssetSettingsDefaultObject.SettingsExists)
            {
                AddressableAssetSettingsDefaultObject.Settings = AddressableAssetSettings.Create(AddressableAssetSettingsDefaultObject.kDefaultConfigFolder,
                        AddressableAssetSettingsDefaultObject.kDefaultConfigAssetName, true, true);
            }

            if (!AddressableReferencerDefaultObject.SettingsExists)
            {
                AddressableReferencerDefaultObject.InitialSetup();
            }
        }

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
        {
            ComputeExternalStreamingAssetPath();

            CatalogAnalyzer analyzer = new CatalogAnalyzer();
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
            ReferencerSettings.ExternalStreamingAssetsFolder = StreamingAssetPath;
            ReferencerSettings.RelativeAssetsRoot = Path.GetRelativePath("Assets", this.GetSettings().ProjectGameAssetsPath);
            Debug.Log($"Game Streaming Assets at {ReferencerSettings.ExternalStreamingAssetsFolder}");
            Debug.Log($"Editor Game Assets at {ReferencerSettings.RelativeAssetsRoot}");
        }

        private bool IsReferencerAvailable()
        {
            return AddressableReferencerDefaultObject.SettingsExists;
        }

        private void ClearExistingReferences()
        {
            ReferencerSettings.ClearAddressableGroups();
        }
    #endif

    }
}