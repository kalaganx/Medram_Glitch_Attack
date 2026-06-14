using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Reset : MonoBehaviour
{
    public lista lista_comandi;
    public void RestartGame()
    {
        salva_schema.salva(lista_comandi.list);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
