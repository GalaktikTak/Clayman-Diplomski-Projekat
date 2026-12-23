using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuMenager : MonoBehaviour
{
   public void OnStartGame()
    {
        SceneManager.LoadScene(1);
    }
}
