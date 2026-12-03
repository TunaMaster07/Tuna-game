using UnityEngine;
using System.Collections;
public class WaveTimer : MonoBehaviour

{
    void Start()
    {
        Debug.Log("A");
        StartCoroutine(Run());
        Debug.Log("B");
    }

    IEnumerator Run()
    {
        Debug.Log("C");
        yield return new WaitForSeconds(2f);
        Debug.Log("D");
    }

}
