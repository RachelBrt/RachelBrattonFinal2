using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuUIHandler : MonoBehaviour
{
    void Start()
    {
      
    }
    
    public void StartNew()
    {
        SceneManager.LoadScene(0);
    }

    public void Exit()
    {
        

#if UNITY_EDITOR
        
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}