using Ink.Parsed;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using Unity.VisualScripting;
using NUnit.Framework;

public class Catalogue : MonoBehaviour
{
    //Newspaper

    //Lucky Star Stamp

    //Mystical Lamp

    // Noodlebox

    [System.Serializable]
    public class Items
    {
        public GameObject itemPrefab;

        public string name;
        public string description;
        public Sprite image;

        public int price;
        public int maxStock;

        public GameObject itemTile;

        public bool isRestockedDaily;
    }
    [Header("Add Items")] public List<Items> items = new List<Items>();

    [SerializeField] private List<Transform> deliveryLocations = new List<Transform>();

    private void Start()
    {
        SetTileDetails();

        for (int i = 0; i < deliveryLocations.Count; i++)
        {
            Debug.DrawRay(deliveryLocations[i].position, Vector3.forward, Color.red, 2);
            Debug.DrawRay(deliveryLocations[i].position, Vector3.back, Color.red, 2);
            Debug.DrawRay(deliveryLocations[i].position, Vector3.left, Color.red, 2);
            Debug.DrawRay(deliveryLocations[i].position, Vector3.right, Color.red, 2);
        }
    }

    public void DailyRestock()
    {
        for (int i = 0;i < items.Count; i++)
        {
            if (items[i].isRestockedDaily)
            {
                items[i].itemTile.GetComponent<CatalogueTile>().Restock();
            }
        }
    }

    private void SetTileDetails()
    {
        for (int i = 0; i < items.Count; i++)
        {
            Items currentItemTile = items[i];

            currentItemTile.itemTile.GetComponent<CatalogueTile>().SetDetails(i, currentItemTile.image, currentItemTile.name, currentItemTile.description, currentItemTile.price, currentItemTile.maxStock);
        }
    }
    public void PurchaseItem(GameObject itemPrefab, int itemPrice)
    {
        GameManager.GetInstance().geneBucksBalance -= itemPrice;

        Transform suitableLocation = FindSuitableDeliveryLocation();
        Instantiate(itemPrefab, suitableLocation);
    }

    private Transform FindSuitableDeliveryLocation()
    {
        for (int i = 0; i < deliveryLocations.Count; i++)
        {
            
            //if (Physics.SphereCast(deliveryLocations[i], 1))
            return deliveryLocations[i].transform;
        }

        return null;
    }
}
