using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class ControllerScene : MonoBehaviour
{
    public string Scene;

    public void LoadScene()
    {
        SceneManager.LoadScene(Scene);
    }
}
