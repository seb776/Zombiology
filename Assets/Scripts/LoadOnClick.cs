using UnityEngine;
using System.Collections;

public class LoadOnClick : MonoBehaviour
{

    public void LoadScene()
    {
        Time.timeScale = 1;
        Application.LoadLevel("Level1");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
