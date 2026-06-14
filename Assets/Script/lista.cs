using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lista : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject[] list;
    public int max;
    private bool cliccato_c;
    private int s;

    void Start()
    {
        cliccato_c = false;
        restaura();
    }
    //libera totalmente lo schema
    public void clear_all()
    {
        for(int i=0;i<max;i++)
        {
            list[i].GetComponent<camb_vuoto>().cambiare(0);
        }
    }
    void Update()
    {
        if(cliccato_c==true)
        {
            for(s=0;s<max;s++)
            {
                if(list[s].GetComponent<camb_vuoto>().cliccato == true)
                {
                    sposta_di_uno(s);
                    list[s].GetComponent<camb_vuoto>().cliccato = false;
               }
            }
        }

    }
    //sposta di uno i comandi
    void sposta_di_uno(int a)
    {
        int i,k;
        for(i=max-1;i>a;i--)
        {
            k=list[i-1].GetComponent<camb_vuoto>().cambio;
            list[i].GetComponent<camb_vuoto>().cambiare(k);
        }
        list[a].GetComponent<camb_vuoto>().cambiare(0);
        cliccato_c=false;
    }
    //controllo se cliccato
    public void click()
    {
        if (cliccato_c==false)
        {
            cliccato_c = true;
        }
        else
        {
            cliccato_c = false;
        }
    }

    public void restaura()
    {
        int[] comandi=salva_schema.carica();
        if(comandi!=null)
        {
            for(int i=0;i<max;i++)
            {
                list[i].GetComponent<camb_vuoto>().cambiare(comandi[i]);
                Debug.Log(comandi[i]);
            }
        }
    }
}
