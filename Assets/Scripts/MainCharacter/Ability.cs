using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Ability : MonoBehaviour
{
    public bool shouldAccelerate = false;
    private float acceleration = 4;
    private bool acelerate = true;
    [SerializeField] float decelerationDelay = 1f;

    private void FixedUpdate()
    {
        getAcceleration();
        if (!shouldAccelerate)
        {
            if (Keyboard.current.qKey.isPressed)
                {
                    shouldAccelerate = true;
                    acelerate = true;
                    getAcceleration();
                    StartCoroutine(DashRoutine());
                }
            if (Keyboard.current.eKey.isPressed)
                {
                    shouldAccelerate = true;
                    acelerate = false;
                    getAcceleration();
                    StartCoroutine(DashRoutine());
                }
        }
    }

    //Returns acceleration or desacceleration if a key is pressed, 
    public float getAcceleration ()
    {
        if (shouldAccelerate)
        {
            return acceleration * (acelerate ? 1: -1);
        }
        return 0f;        
    }

    public void setAcceleration(float newAcceleration)
    {
        acceleration = newAcceleration;
    }

    private IEnumerator DashRoutine(bool accelerateToReturn = false)
    {
        shouldAccelerate = true;

        yield return new WaitForSeconds(decelerationDelay);

        if (accelerateToReturn)
        {
            
        } else
        {
            setAcceleration(-acceleration);
            yield return new WaitForSeconds(decelerationDelay);
            setAcceleration(-acceleration);
        }

        shouldAccelerate = false;
    }
}
