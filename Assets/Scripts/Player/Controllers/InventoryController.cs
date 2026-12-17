using System.Collections.Generic;
using UnityEngine;

namespace Player.Controllers
{
    public sealed class InventoryController: MonoBehaviour
    {
        [SerializeField] private List<GameObject> mistletoeCollection;

        public void Add(GameObject item)
        {
            mistletoeCollection.Add(item);
        }
        
        public void Deliver() 
        {
            mistletoeCollection.RemoveAt(mistletoeCollection.Count - 1);
        }

        public bool HasMistletoe()
        {
            return mistletoeCollection.Count != 0;
        }
    }
}