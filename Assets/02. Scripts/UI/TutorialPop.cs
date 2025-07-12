using UnityEngine;

public class TutorialPop : MonoBehaviour
{
    public GameObject popupPanel; // Inspector에서 연결

    public void ShowPopup()
    {
        popupPanel.SetActive(true);
        Time.timeScale = 0f; // 게임 멈춤
    }

    public void ClosePopup()
    {
        popupPanel.SetActive(false);
        Time.timeScale = 1f; // 게임 다시 진행
    }
}