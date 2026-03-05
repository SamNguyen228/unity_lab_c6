using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Animator anim;

    private int speedHash;
    private int attackHash;

    private float lastSpeed;
    public GameObject explosionPrefab;


    void Start()
    {
        anim = GetComponent<Animator>();

        speedHash = Animator.StringToHash("Speed");
        attackHash = Animator.StringToHash("Attack");
    }

    void Update()
    {
        float speed = Mathf.Abs(Input.GetAxis("Horizontal"));

        if (speed != lastSpeed)
        {
            anim.SetFloat(speedHash, speed);
            lastSpeed = speed;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger(attackHash);

            Instantiate(explosionPrefab, transform.position + Vector3.right, Quaternion.identity);
        }
    }
}