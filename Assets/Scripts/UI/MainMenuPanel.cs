using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Core;

public class MainMenuPanel : UIPanel
{
    [SerializeField] private Button startBtn;
    [SerializeField] private Button quitBtn;

    protected override void OnInit()
    {
        base.OnInit();
        startBtn.onClick.AddListener(OnStartClicked);
        quitBtn.onClick.AddListener(OnQuitClicked);
    }

    protected override void OnClose()
    {
        base.OnClose();
        startBtn.onClick.RemoveListener(OnStartClicked);
        quitBtn.onClick.RemoveListener(OnQuitClicked);
    }


    private void OnStartClicked()
    {
        GameStateManager.Instance.ChangeState(GameState.Playing);
        SceneManager.LoadScene("Game");
    }

    private void OnQuitClicked()
    {
        Application.Quit();
    }
}