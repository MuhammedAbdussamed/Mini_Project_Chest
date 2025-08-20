using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UI_Script : MonoBehaviour
{
    [SerializeField] private ChestScript _chestScript;
    private PlayerProperties _playerData;
    public TextMeshProUGUI _interactionText;
    public TextMeshProUGUI _uiInventory;
    public bool _isNearItem;
    public string savedInventory;

    void Start()
    {
        _playerData = PlayerProperties.Instance;
        savedInventory = PlayerPrefs.GetString("Inventory", "");    // Inventory adi ile kaydettiğimiz listeyi savedInventorya ata.(veriyi geri al)
        _uiInventory.text += savedInventory; 
    }

    void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Item"))
        {
            _interactionText.gameObject.SetActive(true);
            _isNearItem = true;
        }
    }

    void OnTriggerExit(Collider col)
    {
        if (col.CompareTag("Item"))
        {
            _isNearItem = false;
            _interactionText.gameObject.SetActive(false);
        }
    }

}
