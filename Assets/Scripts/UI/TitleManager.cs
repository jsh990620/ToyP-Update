
using UnityEngine;
using UnityEngine.UI;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private Button continueButton;

    // 추가된 BGMManager
    [SerializeField] private BGMManager bgmManager;

    private bool starting;

    private void Start()
    {
        RefreshContinueButton();

        // 게임 실행 시 타이틀 음악 재생
        if (bgmManager != null)
            bgmManager.PlayTitleBGM();
    }

    public void StartNewGame()
    {
        BeginGame(true);
    }

    public void ContinueGame()
    {
        BeginGame(false);
    }

    private void BeginGame(bool isNewGame)
    {
        if (starting || gameManager == null ||
            titlePanel == null)
            return;

        if (gameManager.IsGameStarted)
            return;

        starting = true;

        if (gameManager.TryStartGame(isNewGame))
        {
            // 게임 시작에 성공했을 때만 음악 전환
            if (bgmManager != null)
                bgmManager.PlayGameBGM();

            titlePanel.SetActive(false);
        }
        else
        {
            starting = false;
            RefreshContinueButton();
        }
    }

    private void RefreshContinueButton()
    {
        if (continueButton != null)
        {
            continueButton.interactable =
                SaveManager.HasValidSave();
        }
    }
}
