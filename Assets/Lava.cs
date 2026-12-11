using UnityEngine;

public class Lava : MonoBehaviour
{
    public float riseSpeed;

    void Update()
    {
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("player died");
            GameManagers.Instance.PlayerDied();
        }
    }
}
