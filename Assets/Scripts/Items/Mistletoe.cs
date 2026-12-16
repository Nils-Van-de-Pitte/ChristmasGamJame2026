using UnityEngine;

namespace Items
{
    [RequireComponent(typeof(CircleCollider2D))]
    public sealed class Mistletoe: MonoBehaviour
    {
        private void OnCollisionEnter2D(Collision2D _)
        {
            Debug.Log("Item collected");
            // TODO play collection sound
            Destroy(gameObject);
        }
    }
}