using UnityEngine;
using System.Collections.Generic;

public class SceneBootstrap : MonoBehaviour
{
    [SerializeField] private List<ContextBinding> bindings = new List<ContextBinding>();

    private void Start()
    {
        foreach (var binding in bindings)
        {
            if (binding.value != null)
            {
                LevelContext.Instance.RegisterObject(binding.key, binding.value);
            }
            else
            {
                Debug.LogWarning($"SceneBootstrap: Binding for key '{binding.key}' has no value assigned.");
            }
        }
    }
}


[System.Serializable]
public class ContextBinding
{
    public string key;
    public Component value;

}