using UnityEngine;
using UnityEngine.Events;

public class Platform : MonoBehaviour
{
    public event UnityAction<GameObject> ObjectHit;

    private void OnCollisionEnter(Collision collision)
    {
        GameObject obj = collision.gameObject;

        ObjectHit?.Invoke(obj);

        if (obj.TryGetComponent(out Hitable hitable))
            hitable.OnHit();
    }
}
