using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class goblin : distrugibile
{
    IEnumerator waiting;
    // Start is called before the first frame update
    private bool attac;
    public Animator goblinAnimator;
    // attacco
    public Transform atpoint;
    public float range = 1.5F;
    public LayerMask player;
    void Start()
    {
        if(goblinAnimator == null) goblinAnimator = ogg.GetComponent<Animator>();
        vita = 2;
        attac = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (vita < 2 && attac==false)//il goblin dopo essere colpito attacca ma solo una volta
        {
            attacco();
        }
    }
    public void colpire()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(atpoint.position, range, player);
        foreach (Collider2D eneme in hitEnemies)
        {
            eneme.GetComponent<Player>().hit();
        }
    }
    // colpire il player
    public void attacco()
    {
        attac = true;
        goblinAnimator.SetTrigger("Attacco");
        Invoke("colpire", 0.1f);
    }
    public void OnDrawGizmosSelected()
    {
        if (atpoint == null)
            return;

        Gizmos.DrawWireSphere(atpoint.position, range);
    }
}
