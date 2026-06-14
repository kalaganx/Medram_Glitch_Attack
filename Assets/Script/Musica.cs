using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Musica : MonoBehaviour
{
    private static Musica instance;
    public static Musica getinstance() 
    { 
        return instance;
    }

    public AudioSource Background;

    public void PlayClip(AudioClip Clip)
    {
        if(Background.clip != Clip)
        {
            Background.clip = Clip;
            Background.Play();
        }
    }

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else 
        {
            Destroy(this.gameObject);
        }
    }
}