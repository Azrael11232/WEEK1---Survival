using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagers : MonoBehaviour
{
    public Transform player;
    public Rigidbody rb;
    private Vector3 checkpoint;
    private Vector3 check;
    public GameObject lava;

    public static GameManagers Instance;
    public GameObject panel;
    public bool paused = false;


    void Start()
    {
        checkpoint = player.position;
        Instance = this;
        check = lava.transform.position;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            pause();
        }
    }
    public void PlayerDied()
    {
        player.position = checkpoint;
        rb.linearVelocity = Vector3.zero;
        lava.transform.position = check;
    }

    public void Checkpoint()
    {
        checkpoint = player.position;
        check = lava.transform.position;
    }

    public void LoadScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void pause()
    {
        paused = !paused;
        panel.SetActive(paused);
        Time.timeScale = paused ? 0 : 1;
    }

}