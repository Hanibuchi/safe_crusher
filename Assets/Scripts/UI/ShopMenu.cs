using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class ShopMenu : MonoBehaviour
{
    [SerializeField] private Transform entryParent;
    [SerializeField] private GameObject shopEntryPrefab;
    [SerializeField] private Button closeButton;
    [SerializeField] Scrollbar scrollbar;

    private List<ShopEntry> entries = new List<ShopEntry>();
    private Action onClose;

    public void Open(Action onCloseCallback)
    {
        onClose = onCloseCallback;

        // UIを初期化
        foreach (Transform child in entryParent)
        {
            Destroy(child.gameObject);
        }
        entries.Clear();

        var entryList = ShopManager.Instance.GetAllEntries();

        foreach (var data in entryList)
        {
            var entry = Instantiate(shopEntryPrefab, entryParent).GetComponent<ShopEntry>();
            entry.Initialize(data, UpdateAllEntries);
            entries.Add(entry);
        }

        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(() => onClose?.Invoke());

    }
    void Start()
    {
        scrollbar.value = 1;
    }

    private void UpdateAllEntries()
    {
        foreach (var entry in entries)
        {
            entry?.Refresh();
        }
    }
}
