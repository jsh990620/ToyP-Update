using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TestSaveReset : MonoBehaviour
{
    [Header("초기화 시 지급할 테스트 골드")]
    [SerializeField] private long startingGold = 50000;

    [Header("세이브 파일 이름 (기본: save.json)")]
    [SerializeField] private string saveFileName = "save.json";

    private readonly InputAction resetTestSaveAction =
        new InputAction("ResetTestSave", InputActionType.Button, "<Keyboard>/space");

    private void OnEnable() => resetTestSaveAction.Enable();
    private void OnDisable() => resetTestSaveAction.Disable();
    private void OnDestroy() => resetTestSaveAction.Dispose();

    private void Update()
    {
        if (resetTestSaveAction.WasPressedThisFrame())
            ResetWithGoldAndRestart();
    }

    public void ResetWithGoldAndRestart()
    {
        string path = Application.persistentDataPath;

        // 1. 기존 세이브 파일 모두 삭제
        if (Directory.Exists(path))
        {
            foreach (string file in Directory.GetFiles(path))
            {
                if (file.EndsWith(".json") || file.EndsWith(".sav") || file.EndsWith(".dat"))
                {
                    File.Delete(file);
                }
            }
        }

        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        // 2. Stage 1, 5만 골드가 들어있는 새 GameData 생성 후 저장
        GameData testData = new GameData();
        testData.gold = startingGold;

        string json = JsonUtility.ToJson(testData, true);
        File.WriteAllText(Path.Combine(path, saveFileName), json);

        Debug.Log($"[테스트 초기화] Stage 1 / 골드 {startingGold} 상태로 재시작합니다.");

        // 3. 씬 재로드 (재시작 시 GameManager가 방금 만든 save.json을 불러옴)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}