using Nomnom.UnityProjectPatcher.Editor;
using Nomnom.UnityProjectPatcher.Editor.Steps;


[UPPatcher("fr.al3ks1s.silksong-unity-project-patcher")]
public class SilksongWrapper
{
    // gives you the pipeline so you can modify its execution steps
    public static void GetSteps(StepPipeline stepPipeline)
    {
        stepPipeline.SetInputSystem(InputSystemType.Both);
        stepPipeline.SetGameViewResolution("16:9");
 
        stepPipeline.OpenSceneAtEnd("Pre_Menu_Loader");
    }

}
