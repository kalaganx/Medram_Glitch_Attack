using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Canzone : MonoBehaviour
{
    public AudioClip Clip;
    // Start is called before the first frame update
    void Start()
    {
        Musica Mus = Musica.getinstance();
        Mus.PlayClip(Clip);
    }

}
