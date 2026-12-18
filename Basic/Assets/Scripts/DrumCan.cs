using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DrumCan : MonoBehaviour
{
    [Header("드럼통 설정")]
    [SerializeField] private int scoreValue = 1;

    public int ScoreValue => scoreValue;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }
}
