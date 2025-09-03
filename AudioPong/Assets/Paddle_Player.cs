//==========================================( Neverway 2025 )=========================================================//
// Author
//  Liz M.
//
// Contributors
//
//
//====================================================================================================================//

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Paddle_Player : MonoBehaviour
{
    #region========================================( Variables )======================================================//
    /*-----[ Inspector Variables ]------------------------------------------------------------------------------------*/
    [Tooltip("-1 means move down, 0 idle, 1 move up")]
    public float movementDirection;

    public float movementSpeed;
    public float in1;
    public float in2;
    public float offset;


    /*-----[ External Variables ]-------------------------------------------------------------------------------------*/


    /*-----[ Internal Variables ]-------------------------------------------------------------------------------------*/


    /*-----[ Reference Variables ]------------------------------------------------------------------------------------*/
    public Rigidbody2D paddleRigidbody;
    public AudioSource audioSource;


    #endregion


    #region=======================================( Functions )======================================================= //

    /*-----[ Mono Functions ]-----------------------------------------------------------------------------------------*/
    private void Start()
    {
        paddleRigidbody = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            movementDirection = 1;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            movementDirection = -1;
        }
        else
        {
            movementDirection = 0;
        }

        float test = transform.position.y / in1 * in2 + offset;
        audioSource.pitch = test;
    }

    private void FixedUpdate()
    {
        paddleRigidbody.AddForce(new Vector2(0, movementDirection*movementSpeed), ForceMode2D.Force);
    }


    /*-----[ Internal Functions ]-------------------------------------------------------------------------------------*/


    /*-----[ External Functions ]-------------------------------------------------------------------------------------*/


    #endregion
}
