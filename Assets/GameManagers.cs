using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagers : MonoBehaviour
{
    public Transform player;
    public Rigidbody rb;
    private Vector3 checkpoint;
    public static GameManagers Instance;

    void Start()
    {
        checkpoint = player.position;
        Instance = this;
    }
    public void PlayerDied()
    {
        player.position = checkpoint;
        rb.linearVelocity = Vector3.zero;
    }

    public void Checkpoint()
    {
        checkpoint = player.position;
    }
}