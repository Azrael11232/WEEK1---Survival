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
        if (passes == 0)
        {
            if(other.CompareTag("Player"))
            {
                Debug.Log("Checkpoint");
                passes += 1;
                GameManagers.Instance.Checkpoint();
                lava.GetComponent<Lava>().riseSpeed = 0.5f;
            }
        }

        //if (this.name = "Win")
        //{
        //    GameManagers.Instance.Loadscene();
        //}
    }
}
