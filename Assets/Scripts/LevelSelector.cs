using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelector : MonoBehaviour
{
    public LevelListData levelListData;
    public Transform buttonContainer;
    public GameObject levelButtonPrefab;

    void Start()
    {
        PopulateLevelButtons();
    }

    void PopulateLevelButtons()
    {
        foreach (var level in levelListData.levels)
        {
            GameObject buttonObj = Instantiate(levelButtonPrefab, buttonContainer);
            Button button = buttonObj.GetComponent<Button>();
            Text label = buttonObj.GetComponentInChildren<Text>();

            if (label != null)
                label.text = level.levelName;

            button.onClick.AddListener(() => LoadLevel(level.sceneName));
        }
    }

    void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
