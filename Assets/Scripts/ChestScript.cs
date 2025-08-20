using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ChestScript : MonoBehaviour
{
    [SerializeField] private UI_Script _uiScript;
    [SerializeField] private InputActionReference _inputs;
    [SerializeField] private Animator _animator;
    [SerializeField] private List<string> _chestInventory;
    private PlayerProperties _playerData;

    private string inventoryString;
    private string savedInventory;

    private bool isOpening = true;
    private float _itemNumber;

    void Start()
    {
        _playerData = PlayerProperties.Instance;
    }

    void Update()
    {
        if (_uiScript._isNearItem && _inputs.action.triggered && isOpening)
        {
            StartCoroutine(ChestOpening());
        }
    }

    IEnumerator ChestOpening()
    {
        _animator.SetBool("Opening", true);

        yield return new WaitForSeconds(2f);

        for (int i = 0; i < _chestInventory.Count; i++)
        {
            _playerData._inventory.Add(_chestInventory[i]);
        }

        foreach (string item in _playerData._inventory)
        {
            _uiScript._uiInventory.text += item + "\n";
        }
        isOpening = false;

        inventoryString = string.Join(",", _playerData._inventory); // Listeyi stringe çevir
        PlayerPrefs.SetString("Inventory", inventoryString);        // Listeyi "Inventory" adi ile sakla .
        PlayerPrefs.Save();                                         // Kaydet.
        savedInventory = PlayerPrefs.GetString("Inventory", "");    // Inventory adi ile kaydettiğimiz listeyi savedInventorya ata.(veriyi geri al)
    }

}
