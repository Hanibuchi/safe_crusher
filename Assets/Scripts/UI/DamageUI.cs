using TMPro;
using UnityEngine;

public class DamageUI : MonoBehaviour
{
    [SerializeField] private TextMeshPro text;
    [SerializeField] private float duration = 1.0f;
    [SerializeField] private float floatSpeed = 1.0f;

    public void Setup(int damage)
    {
        text.text = $"{damage}";
        Destroy(gameObject, duration);
    }

    private void Update()
    {
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;
    }
}
