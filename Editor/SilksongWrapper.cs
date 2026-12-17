using Nomnom.UnityProjectPatcher.Editor;
using Nomnom.UnityProjectPatcher.Editor.Steps;
using Silksong.ProjectPatcher.Editor.Steps;
using UnityEditor;

namespace Silksong.ProjectPatcher.Editor
{
    [UPPatcher("fr.al3ks1s.silksong-unity-project-patcher")]
    public class SilksongWrapper
    {
        // gives you the pipeline so you can modify its execution steps
        public static void GetSteps(StepPipeline stepPipeline)
        {
            stepPipeline.Steps.Clear();

            stepPipeline.InsertLast(new GenerateDefaultProjectStructureStep()); // Default project structure is not ideal for an addressable referencer build when it comes to referenced assets
            stepPipeline.InsertLast(new GenerateGitIgnoreAndGitAttributes());
            
            stepPipeline.InsertLast(new PackagesInstallerStep()); // restart
            stepPipeline.InsertLast(new CacheProjectCatalogueStep());

            stepPipeline.InsertLast(new AssetRipperStep());

            stepPipeline.InsertLast(new CopyGamePluginsStep());
            stepPipeline.InsertLast(new CopyExplicitScriptFolderStep());
            stepPipeline.InsertLast(new EnableUnsafeCodeStep());
            stepPipeline.InsertLast(new CopyProjectSettingsStep(allowUnsafeCode: true)); // Restart          
            stepPipeline.InsertLast(new GuidRemapperStep()); // apparently this allows for build update
            stepPipeline.InsertLast(new CopyAssetRipperExportToProjectStep());  //restart (throws safe mode error most of the time here)
            stepPipeline.InsertLast(new FixProjectFileIdsStep());

            stepPipeline.InsertLast(new SetSpecificSettings());
            stepPipeline.InsertLast(new ImportSilksongShaders());

            stepPipeline.InsertLast(new RestartEditorStep());  //restart (who would've thought lol)

            stepPipeline.InsertLast(new DeleteExistingSpriteAtlases());
            stepPipeline.InsertLast(new FixSpriteTextures());
            stepPipeline.InsertLast(new RunAddressablesReferencer());

            //stepPipeline.InsertLast(new InstallCommunityLibs());
            //stepPipeline.InsertLast(new InstallWorldWeaver());

            stepPipeline.SetInputSystem(InputSystemType.InputSystem_New);
            //stepPipeline.SetGameViewResolution("16:9");
            stepPipeline.OpenSceneAtEnd("Tut_01");
        }

    }
}