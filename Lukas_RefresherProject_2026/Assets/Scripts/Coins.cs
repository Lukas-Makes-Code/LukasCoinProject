using UnityEngine;

public class Coins : MonoBehaviour
{
    public Restart restartRefrence;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerExit (Collider other)
    {
        restartRefrence.point += 1;
        Destroy(gameObject);
    }
}
