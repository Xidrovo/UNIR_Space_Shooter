using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDamage : MonoBehaviour
{
    [SerializeField] private PlayerDataSO playerData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerData.ResetHealth();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Keyboard.current.cKey.isPressed)
        {
            playerData.UpdateHealth(playerData.currentHealth - 5);
        }
    }
}
