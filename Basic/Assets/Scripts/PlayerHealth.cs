using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public void TakeDamage(int amount)
    {
        if (GameBootstrap.Instance == null) return;

        GameBootstrap.Instance.playerCurrentHp -= amount;
        if (GameBootstrap.Instance.playerCurrentHp <= 0)
        {
            GameBootstrap.Instance.playerCurrentHp = 0;
            GameBootstrap.Instance.OnPlayerDead();
        }
    }
}
