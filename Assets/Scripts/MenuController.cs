using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public GameObject[] pages;
    private int pageNo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(GameObject.Find("Music"));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void NextPage()
    {
        pages[pageNo].SetActive(false);
        pageNo++;
        pages[pageNo].SetActive(true);
    }

    public void ShowInstructions()
    {
        SceneManager.LoadScene("Instructions");
    }
}
