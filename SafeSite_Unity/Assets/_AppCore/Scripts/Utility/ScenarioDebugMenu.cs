using UnityEngine;
using SafeSite.Core.Scenarios;
using UnityEngine.SceneManagement;

public class ScenarioDebugMenu : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel;

    private void Update()
    {
        if (OVRInput.GetDown(
       OVRInput.RawButton.Y))
        {
            ToggleMenu();
        }
    }
    public void OpenMenu()
    {
        menuPanel.SetActive(true);
    }

    public void CloseMenu()
    {
        menuPanel.SetActive(false);
    }

    public void ToggleMenu()
    {
        menuPanel.SetActive(!menuPanel.activeSelf);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
    }
}
