using UnityEngine;

public class AttackAnimationEvents : MonoBehaviour
{
    private PlayerMovement player;

    void Start()
    {
        player = GetComponentInParent<PlayerMovement>();
    }
    public void FimDoAtaque()
    {
        if (player != null)
            player.FimDoAtaque();
    }
}
