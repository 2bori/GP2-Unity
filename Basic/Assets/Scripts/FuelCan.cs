using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class FuelCan : MonoBehaviour
{
    [Header("연료통 설정")]
    [SerializeField] private float fuelAmount = 30f;

    public float FuelAmount => fuelAmount;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }
}
