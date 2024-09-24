using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.AI;

public class Enemie : MonoBehaviour
{
    public float Hp;
    public float HpSmallEnemy;
    public float Damage;
    public float AtackSpeed;
    public float AttackRange = 2;


    public Animator AnimatorController;
    public NavMeshAgent Agent;

    private float lastAttackTime = 0;
    public bool isDead = false;

    private Player playerScript;
    private void Start()
    {
        SceneManager.Instance.AddEnemie(this);
        Agent.SetDestination(SceneManager.Instance.Player.transform.position);
        playerScript = FindObjectOfType<Player>();
    }

    private void Update()
    {
        if(isDead)
        {
            return;
        }

        if (Hp <= 0)
        {
            Die();
            Agent.isStopped = true;
            return;
        }

        var distance = Vector3.Distance(transform.position, SceneManager.Instance.Player.transform.position);
     
        if (distance <= AttackRange)
        {
            Agent.isStopped = true;
            if (Time.time - lastAttackTime > AtackSpeed)
            {
                lastAttackTime = Time.time;
                SceneManager.Instance.Player.Hp -= Damage;
                AnimatorController.SetTrigger("Attack");
            }
        }
        else
        {
            Agent.SetDestination(SceneManager.Instance.Player.transform.position);
        }
        AnimatorController.SetFloat("Speed", Agent.speed); 
        Debug.Log(Agent.speed);

    }



    private void Die()
    {
        playerScript.coundDieEnemy = 0;
        isDead = true;
        AnimatorController.SetTrigger("Die");
        if (gameObject.CompareTag("DoubleEnemy"))
        {
            SpawnSmallEnemies();


        }
        SceneManager.Instance.RemoveEnemie(this);
        playerScript.coundDieEnemy++;
        playerScript.Hp += playerScript.coundDieEnemy;

    }
    private void SpawnSmallEnemies()
    {
        Vector3 originalPosition = transform.position;

       
        for (int i = 0; i < 2; i++)
        {
            GameObject newEnemy = Instantiate(gameObject, originalPosition + new Vector3(i * 1.5f, 0, 0), Quaternion.identity);

            newEnemy.transform.localScale *= 0.7f;

            Enemie newEnemyScript = newEnemy.GetComponent<Enemie>();
            newEnemyScript.Hp = HpSmallEnemy / 2;
            newEnemyScript.Damage = Damage / 2;
            newEnemyScript.isDead = false;

            newEnemy.tag = "SmallEnemy";

            SceneManager.Instance.AddEnemie(newEnemyScript);
        }
    }

}
