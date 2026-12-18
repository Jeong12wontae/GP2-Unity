using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class FuelCan : MonoBehaviour
{
    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (!col.isTrigger)
        {
            col.isTrigger = true;
        }
    }
}
