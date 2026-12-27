using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;

public class LevelSelector : MonoBehaviour
{
    public int level;
    public TextMeshProUGUI levelText;
    public Image _lock;
    void Start()
    {
        levelText.text = level.ToString();
        if(PlayerPrefs.GetInt("Level") < level)
        {
            GetComponent<Button>().interactable = false;
            _lock.gameObject.SetActive(true);
            levelText.gameObject.SetActive(false);
        }
    }

    public void OpenScene()
    {
        SceneManager.LoadScene("Level" + level.ToString());
    }

}
