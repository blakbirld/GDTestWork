using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.iOS;

public class Player : MonoBehaviour
{
    public float Hp;
    public float Damage;
    public bool AtackAfterCoolDown = true;
    public bool DoubleAtackAfterCoolDown = true;
    public float AttackRange = 2;

    private float lastAttackTime = 0;
    private bool isDead = false;
    public Animator AnimatorController;

    public float coolDownAtack;
    public float coolDownDoubleAtack;
    public float coolDownDoubleAtackDefault;

    private Rigidbody rb;
    private CharacterController characterController;
    public float moveSpeed;
    public int coundDieEnemy;

    public TextMeshProUGUI coolDownText;
    public GameObject panelForCoolDownText;
    private bool VisualButtonClicked = false;
    private SceneManager sceneManagerScript;
    private void Start()
    {
        sceneManagerScript = FindObjectOfType<SceneManager>(); 
        coolDownDoubleAtackDefault = coolDownDoubleAtack;
        rb = GetComponent<Rigidbody>();
        characterController = GetComponent<CharacterController>();
    }
    private void Update()
    {
        if (sceneManagerScript.Enemies.Count == 0)
        {
            panelForCoolDownText.gameObject.SetActive(true);

        }

        if (isDead)
        {
            panelForCoolDownText.gameObject.SetActive(true);

            return;
        }

        if (Hp <= 0)
        {
            Die();
            return;
        }


        var enemies = SceneManager.Instance.Enemies;
        Enemie closestEnemie = null;

        for (int i = 0; i < enemies.Count; i++)
        {
            var enemie = enemies[i];
            if (enemie == null)
            {
                continue;
            }

            if (closestEnemie == null)
            {
                closestEnemie = enemie;
                continue;
            }

            var distance = Vector3.Distance(transform.position, enemie.transform.position);
            var closestDistance = Vector3.Distance(transform.position, closestEnemie.transform.position);

            if (distance < closestDistance)
            {
                closestEnemie = enemie;
            }

        }

       

        if (Input.GetKeyDown(KeyCode.F) && AtackAfterCoolDown)
        {
            

            AtackAfterCoolDown = false;
            StartCoroutine(cooldownDefault());
            AnimatorController.SetTrigger("Attack");

            if (closestEnemie != null)
            {
                var distance = Vector3.Distance(transform.position, closestEnemie.transform.position);
                if (distance <= AttackRange)
                {
                    transform.rotation = Quaternion.LookRotation(closestEnemie.transform.position - transform.position);
                    closestEnemie.Hp -= Damage;
                }
            }
        }


        if (closestEnemie != null)
        {
            foreach (Enemie enemy in sceneManagerScript.Enemies)
            {
                if (enemy.isDead)
                {
                    panelForCoolDownText.gameObject.SetActive(true);
                    return;
                }

               

            }
            
            var distanceEnemy = Vector3.Distance(transform.position, closestEnemie.transform.position);
            if (distanceEnemy <= AttackRange)
            {
                if (coolDownDoubleAtack <= 0 || DoubleAtackAfterCoolDown)
                {
                    panelForCoolDownText.gameObject.SetActive(false);

                }

                if (DoubleAtackAfterCoolDown && (Input.GetKeyDown(KeyCode.R) || VisualButtonClicked))
                {
                    DoubleAtackAfterCoolDown = false;
                    StartCoroutine(cooldownDoubleAttack());
                    AnimatorController.SetTrigger("DoubleAttack");


                    var distance = Vector3.Distance(transform.position, closestEnemie.transform.position);
                    if (distance <= AttackRange)
                    {
                        transform.rotation = Quaternion.LookRotation(closestEnemie.transform.position - transform.position);
                        float DoubleDmg = Damage * 2;
                        closestEnemie.Hp -= DoubleDmg;
                    }

                }
            }
            else if (distanceEnemy >= AttackRange)
            {
                panelForCoolDownText.gameObject.SetActive(true);
            }
        }


        if (coolDownText.gameObject.activeInHierarchy)
        {
            coolDownDoubleAtack -= Time.deltaTime;
            int seconds = Mathf.FloorToInt(coolDownDoubleAtack);
            int milliseconds = Mathf.FloorToInt((coolDownDoubleAtack - seconds) * 100); 

            coolDownText.text = string.Format("{0:00}:{1:00}", seconds, milliseconds);

        }
        else
        {
            coolDownDoubleAtack = coolDownDoubleAtackDefault; 
        }






    }
    public void DoubleAtack()
    {
        if (coolDownDoubleAtack == coolDownDoubleAtackDefault)
        {
          VisualButtonClicked = true;

        }


    }
    private IEnumerator cooldownDefault()
    {
        yield return new WaitForSeconds(coolDownAtack);
        AtackAfterCoolDown = true;
    }
    private IEnumerator cooldownDoubleAttack()
    {
        coolDownText.gameObject.SetActive(true);
        panelForCoolDownText.SetActive(true);
        VisualButtonClicked = false;
        yield return new WaitForSeconds(coolDownDoubleAtack);
        panelForCoolDownText.SetActive(false);
        coolDownText.gameObject.SetActive(false);
        DoubleAtackAfterCoolDown = true;

    }
    private void FixedUpdate()
    {
        PlayerControls();
    }
    private void PlayerControls()
    {
        if (isDead) return;
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 moveDirection = new Vector3(horizontal, 0, vertical);
        moveDirection.Normalize(); 

        if (moveDirection.magnitude > 0)
        {
            AnimatorController.SetFloat("Speed", moveSpeed); 

            Quaternion toRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, 720 * Time.deltaTime); // Обертаємо персонажа
        }
        else
        {
            AnimatorController.SetFloat("Speed", 0); 
        }

        characterController.Move(moveDirection * moveSpeed * Time.deltaTime);
    }



    private void Die()
    {
        isDead = true;
        AnimatorController.SetTrigger("Die");

        SceneManager.Instance.GameOver();
    }


}
