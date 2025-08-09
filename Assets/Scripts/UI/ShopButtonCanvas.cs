using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ShopButtonCanvas : MonoBehaviour
{
    [SerializeField] private Button shopButton;
    [SerializeField] private GameObject shopMenuPrefab;
    private ShopMenu shopMenu;
    private void Start()
    {
        // ショップボタンにリスナー追加
        shopButton.onClick.AddListener(OpenShop);
    }
    private void OpenShop()
    {
        shopMenu = Instantiate(shopMenuPrefab).GetComponent<ShopMenu>();
        shopMenu.Open(OnShopClosed);
        GameManager.Instance.PauseGame();
    }

    private void OnShopClosed()
    {
        Destroy(shopMenu.gameObject);
        GameManager.Instance.ResumeGame();
    }
}
