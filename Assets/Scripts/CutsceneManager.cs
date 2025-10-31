using UnityEngine;
using UnityEngine.Playables;

public class CutsceneManager : MonoBehaviour
{
    public PlayableDirector director;

    public void PlayCutscene(PlayableAsset cutsceneAsset)
    {
        if (cutsceneAsset != null )
        {
            director.playableAsset =cutsceneAsset;
            director.Play();
        }
    }

    public void EndCutscene()
    {
        director.Stop();
        // Trigger gameplay VCam, enable input, etc.
    }
}
