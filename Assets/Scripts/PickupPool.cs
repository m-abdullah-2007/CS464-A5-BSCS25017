using System.Collections.Generic;
using UnityEngine;

// Make once, move after. Nothing is destroyed, so nothing is collected.
public class PickupPool : MonoBehaviour
{
    [SerializeField] PickupSpin prefab;
    [SerializeField] int prewarm = 12;

    readonly Stack<PickupSpin> free = new Stack<PickupSpin>();

    void Start()
    {
        if (prefab == null) return;
        for (int i = 0; i < prewarm; i++)
        {
            var item = Make();
            item.gameObject.SetActive(false);
            free.Push(item);
        }
    }

    PickupSpin Make()
    {
        var item = Instantiate(prefab, transform);
        item.SetPool(this);
        return item;
    }

    public PickupSpin Rent(Vector3 position, float phase)
    {
        PickupSpin item = free.Count > 0 ? free.Pop() : Make();
        item.transform.position = position;
        item.bobPhase = phase;
        item.gameObject.SetActive(true);
        return item;
    }

    public void Return(PickupSpin item)
    {
        item.gameObject.SetActive(false);
        free.Push(item);
    }
}
