using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float baseHp = 30f;
    public int baseGoldReward = 15;

    private float currentHp;
    private int finalGoldReward;

    public void SetupHealthAndReward(int wave)
    {
        currentHp = baseHp * (1f + (wave - 1) * 0.35f);
        finalGoldReward = Mathf.RoundToInt(baseGoldReward * (1f + (wave - 1) * 0.2f));
    }

    private void Start()
    {
        if (currentHp <= 0f) currentHp = baseHp;
        if (finalGoldReward <= 0) finalGoldReward = baseGoldReward;
    }

    public void TakeDamage(float dmg)
    {
        currentHp -= dmg;
        if (currentHp <= 0f)
        {
            if (GameBootstrap.Instance != null)
            {
                GameBootstrap.Instance.gold += finalGoldReward;
            }
            WaveSpawner.ActiveEnemies--;
            Destroy(gameObject);
        }
    }
}
