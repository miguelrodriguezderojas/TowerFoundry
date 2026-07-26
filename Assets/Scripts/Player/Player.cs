using UnityEngine;

public class Player : MonoBehaviour
{
    private PlayerController playerController;

    public PlayerController PlayerController => playerController;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerController.player = this;
    }
}
