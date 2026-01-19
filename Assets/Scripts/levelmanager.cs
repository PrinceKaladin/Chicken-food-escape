using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class levelmanager : MonoBehaviour
{
    public TextMeshProUGUI text;
    

    private void Awake()
    {
        if (text) text.text = "Best score: " + PlayerPrefs.GetInt("best");
    }
    public void sceneload(int level) {
        SceneManager.LoadScene(level);
    }
    public void Quit()
    {
        Application.Quit();
    }
}
