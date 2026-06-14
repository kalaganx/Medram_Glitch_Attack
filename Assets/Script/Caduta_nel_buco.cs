using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Caduta_nel_buco : MonoBehaviour
{
    [SerializeField] GameObject player;
    Rigidbody2D rbPlayer;
    Animator playerAnimator;
    // Start is called before the first frame update
    void Start()
    {
        rbPlayer = player.GetComponent<Rigidbody2D>();
        playerAnimator = player.GetComponent<Animator>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("ENTRATO");
        playerAnimator.SetFloat("Orizzontale", 0);
        playerAnimator.SetFloat("Verticale", 0);
        playerAnimator.SetBool("Salto", true);
        rbPlayer.isKinematic = false;        //dopo che il player salta, ha di nuovo la gravit� e cade
        rbPlayer.gravityScale = 1.5f;
    }

    //Modifiche di onisie---------------------------------------------------------------------------------------

    public void CambioScena()
    {//Cambia scena alla prossima secondo la logica nel build settings
     salva_schema.pulisci();
     SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // Finite modifiche-----------------------------------------------------------------------------------------

    public void OnTriggerExit2D(Collider2D collision)
    {
        Object.Destroy(player, 1.0f); //distrugge il player dopo 1 secondo dall'uscita dal collider
        Debug.Log("USCITO (e morto)");
        //Trova Cambio scena e eseguila dobo un secondo
        Invoke("CambioScena", 1);
    }
}
