using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.Collections;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using static Catalogue;

public class CatalogueTile : MonoBehaviour, IInteractable
{
    private string primaryAction = "Purchase";
    private string secondaryAction;

    [SerializeField] private GameObject catalogue;
    private int catalogueIndex;

    private GameObject prefab;
    private Sprite image;
    private string name;
    private string description;
    private int price;
    private int stock;
    private int maxStock;

    [SerializeField] private TMP_FontAsset tileFont;

    [SerializeField] private GameObject imageSlot;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemDescription;
    [SerializeField] private TextMeshProUGUI itemStock;
    [SerializeField] private TextMeshProUGUI itemPrice;

    [SerializeField] private Color flashColour = Color.red;

    public string GetPrimaryAction()
    {
        return primaryAction;
    }
    public string GetSecondaryAction()
    {
        return secondaryAction; 
    }

    public void PrimaryInteract()
    {
        SelectItem();
    }

    public void SecondaryInteract()
    {
        // No secondary interact
    }

    public void SetDetails(int catalogueIndex, Sprite tileImage, string tileName, string tileDescription, int tilePrice, int tileMaxStock)
    {
        image = tileImage;
        name = tileName;
        description = tileDescription;
        price = tilePrice;
        maxStock = tileMaxStock;

        stock = tileMaxStock;

        itemName.font = tileFont;
        itemDescription.font = tileFont;
        itemStock.font = tileFont;
        itemPrice.font = tileFont;
    }

    private void Update()
    {
        if (imageSlot.GetComponent<Image>().sprite != image) imageSlot.GetComponent<Image>().sprite = image;
        if (itemName.text != name) itemName.text = name;
        if (itemDescription.text != description) itemDescription.text = description;
        if (itemStock.text != $"{stock}/{maxStock}") itemStock.text = $"{stock}/{maxStock}";
        if (itemPrice.text != $"{price} GB") itemPrice.text = $"{price} GB";
    }

    public void Restock()
    {
        stock = maxStock;
    }
    public void SelectItem()
    {
        if (GameManager.GetInstance().geneBucksBalance > price)
        {
            stock--;

            catalogue.GetComponent<Catalogue>().PurchaseItem(prefab, price);
            AudioManager.GetInstance().AudioEvent("Play_Catalogue_Purchase_Success", gameObject);
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine(DoFlash());
            AudioManager.GetInstance().AudioEvent("Play_Catalogue_Purchase_Failure", gameObject);
        }
    }

    private IEnumerator DoFlash()
    {
        Color defaultColour = imageSlot.GetComponent<Image>().color;

        imageSlot.GetComponent<Image>().color = Color.red;

        yield return new WaitForSeconds(0.1f);

        imageSlot.GetComponent<Image>().color = defaultColour;
    }
}
