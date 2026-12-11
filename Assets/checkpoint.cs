using UnityEditor.AdaptivePerformance.Editor;
using UnityEngine;

public class checkpoint : MonoBehaviour
{
    public int passes;
    public GameObject lava;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (gameObject.name == "Win")
        {
            if (other.CompareTag("Player"))
            {
                GameManagers.Instance.LoadScene(2);
            }
        }

        if (passes == 0)
        {
            if(other.CompareTag("Player"))
            {
                passes += 1;
                GameManagers.Instance.Checkpoint();
                lava.GetComponent<Lava>().riseSpeed = 0.5f;
            }
        }

        
    }
}
