using Cysharp.Threading.Tasks;
using Nomnom.UnityProjectPatcher.Editor.Steps;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;

namespace Silksong.ProjectPatcher.Editor.Steps
{
    public readonly struct SetAddressablesSettings : IPatcherStep
    {

#if ADDRESSABLES_REFERENCER_AVAILABLE
        public static AddressableAssetSettings AddressableSettings
        {
            get { return AddressableAssetSettingsDefaultObject.Settings; }
        }
#endif

        // runs when its this step's turn
        // add async to await operations when needed
        public UniTask<StepResult> Run()
        {
#if ADDRESSABLES_REFERENCER_AVAILABLE
            AddressableSettings.MonoScriptBundleNaming = UnityEditor.AddressableAssets.Build.MonoScriptBundleNaming.DefaultGroupGuid;
            AddressableSettings.BuiltInBundleNaming = UnityEditor.AddressableAssets.Build.BuiltInBundleNaming.DefaultGroupGuid;
            
            AddressableSettings.InternalBundleIdMode = UnityEditor.AddressableAssets.Settings.GroupSchemas.BundledAssetGroupSchema.BundleInternalIdMode.GroupGuidProjectIdHash;
            AddressableSettings.InternalIdNamingMode = UnityEditor.AddressableAssets.Settings.GroupSchemas.BundledAssetGroupSchema.AssetNamingMode.FullPath;
            
            AddressableSettings.NonRecursiveBuilding = false;
            AddressableSettings.AllowNestedBundleFolders = true;
#endif

            return UniTask.FromResult(StepResult.Success);
        }

        // runs when the executor succeeds or fails
        public void OnComplete(bool failed) { }
    }
}