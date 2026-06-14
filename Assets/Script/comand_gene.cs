using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class comand_gene : MonoBehaviour
{
    // Start is called before the first frame update
    public int tipo;//tipo del comando
    public GameObject n;// schema
    public int max;// quanti camb vuoto ci sono
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //se cliccato controlla se un cambia vuoto è stato cliccato e se è si questo gli viene dato la tipologia del comando selezionato
    /*
    1 destra
    2 sinistra
    3 giu
    4 su
    5 attaco
    6 difesa
     */
    public void cambia()
    {
        int i;
        for (i=0;i<max;i++)
        { 
            if(n.GetComponent<lista>().list[i].GetComponent<camb_vuoto>().cliccato == true)
            {
                n.GetComponent<lista>().list[i].GetComponent<camb_vuoto>().cambiare(tipo);
            }
        }
    }
}
