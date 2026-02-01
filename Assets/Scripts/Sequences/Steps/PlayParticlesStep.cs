using UnityEngine;

public class PlayParticlesStep : MonoBehaviour,IGameplayStep
{
    [SerializeField]
    private GameObject particlePrefab;
    public bool IsFinished { get; set ; }
    public bool IsSuccessful { get; set; }
    [SerializeField]
    private string particlePointTransformKey;


    public void Reset()
    {
    }

    public void Run()
    {
        Transform particlePoint = LevelContext.Instance.GetObject<Transform>(particlePointTransformKey);
        ParticleSystem particles =  Instantiate(particlePrefab, particlePoint.position, Quaternion.identity).GetComponent<ParticleSystem>();
        particles.Play();
        IsSuccessful = true;
        IsFinished = true;
    }

}
