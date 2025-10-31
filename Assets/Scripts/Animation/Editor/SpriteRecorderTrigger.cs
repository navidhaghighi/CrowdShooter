using System.Collections;
using Unity.EditorCoroutines.Editor;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Input;
using UnityEngine;
using static UnityEditor.Recorder.ImageRecorderSettings;

public class SpriteRecorderTrigger
{
    [MenuItem("Tools/Record Soldier Animation")]
    static void RecordSoldier()
    {
        EditorCoroutineUtility.StartCoroutineOwnerless(RecordRoutine());
    }

    static IEnumerator RecordRoutine()
    {
        // Find the soldier GameObject
        GameObject soldier = GameObject.Find("DefaultHero");
        if (soldier == null)
        {
            Debug.LogError("Soldier GameObject not found in scene.");
            yield break;
        }

        Animator animator = soldier.GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("Soldier has no Animator component.");
            yield break;
        }

        // Play animation at half speed
        animator.speed = 0.5f;
        animator.Play("PistolShoot", 0, 0f); // Replace with your animation name

        yield return null; // Wait one frame to ensure animation starts

        // Set up recorder
        var imageRecorderSettings = ScriptableObject.CreateInstance<ImageRecorderSettings>();
        imageRecorderSettings.name = "SoldierCapture";
        imageRecorderSettings.imageInputSettings = new GameViewInputSettings();
        imageRecorderSettings.OutputFile = Application.streamingAssetsPath+"/SoldierFrames";
        imageRecorderSettings.OutputFormat = ImageRecorderOutputFormat.PNG;
        imageRecorderSettings.CaptureAlpha = true;
        imageRecorderSettings.RecordMode = RecordMode.Manual;
        imageRecorderSettings.FrameRate = 30.0f;

        var controllerSettings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
        controllerSettings.AddRecorderSettings(imageRecorderSettings);
        controllerSettings.SetRecordModeToManual();

        var controller = new RecorderController(controllerSettings);
        controller.PrepareRecording();
        controller.StartRecording();

        Debug.Log("Recording started...");

        // Wait and record 12 frames at 30 fps
        for (int i = 0; i < 12; i++)
        {
            yield return new EditorWaitForSeconds(1f / 30f);
        }

        controller.StopRecording();
        Debug.Log("Recording stopped. 12 frames captured.");
    }
}
