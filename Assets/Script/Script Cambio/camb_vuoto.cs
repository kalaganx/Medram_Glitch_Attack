using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class camb_vuoto : MonoBehaviour
{
    public int cambio;
    public bool cliccato;
    public Text scritta;
    // Start is called before the first frame update
    void Awake()
    {
        cambio = 0;
        cliccato = false;
        tipologia();
    }
    //controlla se il bottone è stato cliccato e permette agli oggetti dello schema di cambiare
    public void click()
    {
        if (cliccato==false)
        {
            cliccato = true;
        }
        else
        {
            cliccato = false;
        }
    }
    public void cambiare(int a)
    {
        cambio = a;
        tipologia();
        cliccato = false;
    }
    //metodo che controlla e mette l'immagine diversa a seconda del valore cambia
    public void tipologia()
    {
        switch (cambio)
        {
            case 0:
                scritta.text = "+"; 
                break;
            case 1:
                scritta.text = "move right";
                break;
            case 2:
                scritta.text = "move left";
                break;
            case 3:
                scritta.text = "move down";
                break;
            case 4:
                scritta.text = "move up";
                break;
            case 5:
                scritta.text = "attack";
                break;
            case 6:
                scritta.text = "parry";
                break;
            case 7:
                scritta.text = "if alive, then kill";
                break;
        };
    }
}
