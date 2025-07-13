using UnityEngine;

public class TutorialPop : MonoBehaviour
{
    public GameObject popupPanel; // Inspector에서 연결

    public GameObject[] pages;
    private int currentPage = 0;


    public void ShowPopup()
    {
        popupPanel.SetActive(true);
        
        Time.timeScale = 0f; // 게임 멈춤
    }
    
    public void OnClickNext()
    {
        // 현재 페이지 끄고
        pages[currentPage].SetActive(false);

        // 다음 페이지로 넘어감
        currentPage++;

        // 페이지가 남아있으면 활성화
        if (currentPage < pages.Length)
            pages[currentPage].SetActive(true);

        else
            pages[currentPage].SetActive(false);
    }


    public void ClosePopup()
    {
        popupPanel.SetActive(false);
        Time.timeScale = 1f; // 게임 다시 진행
    }
}


