using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Restart : MonoBehaviour
{
    public float point = 0;
    public TMP_Text textVariable;
    public TMP_Text wintext;
    public GameObject winscreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        textVariable.text = point.ToString();
        
        if (point >= 4) 
        {
            winscreen.SetActive(true); 
            wintext.text = "You won!";
            print("You have won");
            StartCoroutine(waitFunction());
        }

    }

    public IEnumerator waitFunction ()    
    {
        yield return new WaitForSeconds(5);
        SceneManager.LoadScene(0);
    }


}
