using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cambioRigidbody : MonoBehaviour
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
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("AAAAAAA");
        StartCoroutine(waitAnimation());
        rbPlayer.isKinematic = false;
        rbPlayer.gravityScale = 0;
    }
    IEnumerator waitAnimation()
    {
        //aspetta che l'animazione in corso finisca
        yield return new WaitForSeconds(playerAnimator.GetCurrentAnimatorStateInfo(0).length + playerAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime);
    }
}