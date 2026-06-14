using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontDestroyOnLoad : MonoBehaviour
{
 private void Awake()
    {
        GameObject[] musica = GameObject.FindGameObjectsWithTag("GameMusic");
        //per far continuare la musica tra le scene
        if( musica.Length > 1)
        {
            Destroy(this.gameObject);
            return;
        };
        DontDestroyOnLoad(this.gameObject);
    }
}
