using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class salva_schema 
{
    private static int[] comandi_prima;
    public static void salva(GameObject[] bottoni)
    {
        comandi_prima = new int[bottoni.Length];
        for(int i=0;i<bottoni.Length;i++)
        {
           comandi_prima[i]=bottoni[i].GetComponent<camb_vuoto>().cambio;
        }
    }
    public static void pulisci()
    {
        comandi_prima = null;
    }
    
    public static int[] carica()
    {
        return comandi_prima;
    }
}
