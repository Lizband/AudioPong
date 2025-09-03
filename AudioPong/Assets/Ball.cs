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
using Random = UnityEngine.Random;

public class Ball : MonoBehaviour
{
    #region========================================( Variables )======================================================//
    /*-----[ Inspector Variables ]------------------------------------------------------------------------------------*/
    public float yPitch1, yPitch2, yPitchOffset;
    public float xPitch1, xPitch2, xPitchOffset;
    public float zPitch1, zPitch2, zPitchOffset;
    public float speed;

    public float ballVelocityTransferMultiplier;
    public Vector2 randomVelocityRange;

    /*-----[ External Variables ]-------------------------------------------------------------------------------------*/


    /*-----[ Internal Variables ]-------------------------------------------------------------------------------------*/


    /*-----[ Reference Variables ]------------------------------------------------------------------------------------*/
    public Rigidbody2D ballRigidbody;
    public AudioSource audioSource, hitSource;
    public AudioClip goodHit, badHit, paddleHit;

    #endregion


    #region=======================================( Functions )=======================================================//
    /*-----[ Mono Functions ]-----------------------------------------------------------------------------------------*/
    private void Start()
    {
        ballRigidbody = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        ballRigidbody.AddForce(new Vector2(1*speed, 0.5f*speed), ForceMode2D.Impulse);
    }

    private void Update()
    {
        float yPitch = transform.position.y / yPitch1 * yPitch2 + yPitchOffset;
        float xPitch = transform.position.x / xPitch1 * xPitch2 + xPitchOffset;
        float zPitch = transform.position.x / zPitch1 * zPitch2 + zPitchOffset;
        audioSource.pitch = yPitch;
        audioSource.volume = xPitch;
        audioSource.panStereo = zPitch;
        hitSource.volume = xPitch;
        hitSource.panStereo = zPitch;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var paddle = other.gameObject.GetComponent<Paddle_Player>();
        var storedVelocity = ballRigidbody.velocity;
        if (paddle)
        {
            hitSource.PlayOneShot(paddleHit);
            ballRigidbody.AddForce(new Vector2(-storedVelocity.x*2f, 0), ForceMode2D.Impulse);
        }
        else if (other.gameObject.name.Contains("deadzone"))
        {
            hitSource.PlayOneShot(badHit);
            ballRigidbody.AddForce(new Vector2(-storedVelocity.x*2f, 0), ForceMode2D.Impulse);
        }
        else
        {
            hitSource.PlayOneShot(goodHit);
            ballRigidbody.AddForce(new Vector2(0, -storedVelocity.y*2), ForceMode2D.Impulse);
        }
    }


    /*-----[ Internal Functions ]-------------------------------------------------------------------------------------*/


    /*-----[ External Functions ]-------------------------------------------------------------------------------------*/


    #endregion
}
