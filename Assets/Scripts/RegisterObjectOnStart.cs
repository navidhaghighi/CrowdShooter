using UnityEngine;

public class RegisterObjectOnEnable : MonoBehaviour
{
    [SerializeField]
    private Component targetObject;
    [SerializeField]
    private string objectKey;
    [SerializeField]
    private bool unregisterOnDisable = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (string.IsNullOrEmpty(objectKey) == false)
        {
            LevelContext.Instance.RegisterObject(objectKey, targetObject);
        }
        else
        {
            Debug.LogError($"RegisterObjectOnStart on {this.gameObject.name} has no objectKey set, cannot register!");
        }

    }

    private void OnDisable()
    {
        if(unregisterOnDisable)
            LevelContext.Instance.UnregisterObject(objectKey);
    }


}
