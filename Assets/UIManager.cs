using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    public GameObject HomePagePanel;
    [SerializeField]
    public GameObject SettingsPanel;
    [SerializeField]
    public GameObject gameplay;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HomePagePanel.SetActive(true);
        SettingsPanel.SetActive(false);
        gameplay.SetActive(false);

        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void HomePageButton()
    {
        HomePagePanel.SetActive(true);
        SettingsPanel.SetActive(false);
        gameplay.SetActive(false);

    }

    public void ShowSettingsPanel()
    {
        SettingsPanel.SetActive(true);
    }
    public void HideSettingsPanle()
    {
        SettingsPanel.SetActive(false);
    }

    public void Gameplay()
    { 
        HomePagePanel.SetActive(false);
        SettingsPanel.SetActive(false);
        gameplay.SetActive(true);
    }

}
