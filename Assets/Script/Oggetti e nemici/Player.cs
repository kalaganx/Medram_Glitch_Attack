using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Player : MonoBehaviour
{
    private Vector3 direction;
    [SerializeField] GameObject reset;
    [SerializeField] GameObject player;
    Animator playerAnimator;
    //serve per start
    public GameObject start;
    IEnumerator waiting;
    private bool fat=false;
    //serve attacco
    public Transform atpoint;
    public float range = 1.5F;
    public LayerMask enemy;
    //difesa 
    public bool dif=false;

    private int actionindex;
    private lista _lista;
    void Start()
    {
        playerAnimator = player.GetComponent<Animator>();
    }

    private void ResetAnim()
    {
        playerAnimator.SetFloat("Verticale", 0);
        playerAnimator.SetFloat("Orizzontale", 0);
        dif = false;
    }
    public void NextStep()
    {
        actionindex++;
        if (actionindex < _lista.max)
        {
            EvaluateStep(actionindex);
        }
    }
    public void move_destra()
    {
        playerAnimator.SetFloat("Verticale", 0);
        playerAnimator.SetFloat("Orizzontale", 1);
        direction = Vector3.right;
        // Finita la coroutine, la funzione nelle parentesi si attiva
        //waiting = waitAnimation(ResetAnim);
        waiting = moveCoroutine(ResetAnim);
        StartCoroutine(waiting);
    }
    public void move_sinistra()
    {
        playerAnimator.SetFloat("Verticale", 0);
        playerAnimator.SetFloat("Orizzontale", -1);
        direction = -Vector3.right;
        //waiting = waitAnimation(ResetAnim);
        waiting = moveCoroutine(ResetAnim);
        StartCoroutine(waiting);
    }
    public void move_giu()
    {
        playerAnimator.SetFloat("Verticale", -1);
        playerAnimator.SetFloat("Orizzontale", 0);
        direction = -Vector3.up;
        //waiting = waitAnimation(ResetAnim);
        waiting = moveCoroutine(ResetAnim);
        StartCoroutine(waiting);
    }
    public void move_su()
    {
        playerAnimator.SetFloat("Verticale", 1);
        playerAnimator.SetFloat("Orizzontale", 0);
        direction = Vector3.up;
        //waiting = waitAnimation(ResetAnim);
        waiting = moveCoroutine(ResetAnim);
        StartCoroutine(waiting);
    }

    public void attack()
    {
        playerAnimator.SetTrigger("Attacco");
        waiting = waitAnimation(() => {
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(atpoint.position, range, enemy);
            foreach (Collider2D eneme in hitEnemies)
            {
                eneme.GetComponent<distrugibile>().colpito();
            }
            ResetAnim();
        } );
        StartCoroutine(waiting);   
    }
    public void difesa()
    {
        dif = true;
        playerAnimator.SetTrigger("Difesa");
        waiting = waitAnimation(() => {
            dif = false;
            ResetAnim();
        });
        StartCoroutine(waiting);
    }
    public void OnDrawGizmosSelected()
    {
        if (atpoint == null)
            return;

        Gizmos.DrawWireSphere(atpoint.position, range);
    }
    // cotrollo per scheletro se è vivo
    public void controllo_vivo()
    {

        waiting = waitAnimation(() => {
        ResetAnim();
        });
        StartCoroutine(waiting);
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(atpoint.position, range, enemy);
            foreach (Collider2D eneme in hitEnemies)
            {
                if (eneme.GetComponent<distrugibile>().vita > 0)
                {
                    attack();
                }
                else
                {
                    eneme.GetComponent<scheletro>().m();
                }
            }
    }
    //funzione che si attiva allo start

    public void EvaluateStep(int index)
    {
       Debug.Log("Valutando step " + index);
       switch (_lista.list[index].GetComponent<camb_vuoto>().cambio)
       {
          case 1:
             move_destra();
           break;
           case 2:
              move_sinistra();
           break;
           case 3:
               move_giu();
           break;
            case 4:
                move_su();
                break;
            case 5:
               attack();
                 break;
            case 6:
             difesa();
               break;
            case 7:
                controllo_vivo();
            break;
        }
    }
    //Cooldown per non permettere di spammare il pulsante play
    private bool cooldown = true;
    public void star()
    {//quando viene attivato, disabilita cooldown per non poter farlo riattivare
        if(cooldown == true)
         {    
            _lista = start.GetComponent<lista>();
            actionindex = 0;
            if (fat == false)
             {
              EvaluateStep(0);
             }
            fat = true;
            cooldown = false;
         }
    }

    
    IEnumerator waitAnimation(Action Callback)
    {   
        //aspetta che l'animazione in corso finisca
        //yield return new WaitForSeconds(playerAnimator.GetCurrentAnimatorStateInfo(0).length);
        yield return new WaitForEndOfFrame();
        Debug.Log(playerAnimator.GetCurrentAnimatorStateInfo(0).length);
        yield return new WaitForSeconds(playerAnimator.GetCurrentAnimatorStateInfo(0).length);
        Callback(); // if(callback!=NULL){}
        yield return new WaitForEndOfFrame();
        NextStep();
    }
    IEnumerator moveCoroutine(Action Callback)
    {
        float duration = playerAnimator.GetCurrentAnimatorStateInfo(0).length;
        float timer = 0;

        Vector3 start = player.transform.position;
        Vector3 end = player.transform.position + direction;

        float speed = (end - start).magnitude / duration;

        while(timer < duration)
        {
            timer += Time.deltaTime;
            player.transform.position = player.transform.position + direction * speed * Time.deltaTime;
            yield return null;
        }

        if( (player.transform.position - end).magnitude < 0.05f )
        {
            player.transform.position = end;
        }

        //aspetta che l'animazione in corso finisca
        //yield return new WaitForSeconds(playerAnimator.GetCurrentAnimatorStateInfo(0).length);
        Callback(); // if(callback!=NULL){}
        yield return new WaitForEndOfFrame();
        NextStep();
    }

    public void hit()
    {
        if(dif == false)
        { 
            playerAnimator.SetTrigger("Morte");
            waiting = waitAnimation(reset.GetComponent<Reset>().RestartGame);
            StartCoroutine(waiting);
        }
    }
}
