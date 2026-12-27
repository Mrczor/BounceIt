using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinUI : MonoBehaviour
{
    public Button BtnComplate;
    public GameObject WonUI;

    void Start()
    {
        SetBindings();
    }
    // Button inputs
    private void SetBindings()
    {
        BtnComplate.onClick.AddListener(call: () =>
        {
            WonUI.SetActive(false);
        }
        );
    }
    public void WonGame()
    {
        WonUI.SetActive(true);

    }
}
