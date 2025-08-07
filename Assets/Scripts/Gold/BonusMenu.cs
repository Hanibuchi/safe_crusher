using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BonusMenu : MonoBehaviour
{
    [SerializeField] private Button button1;
    [SerializeField] private Button button2;
    [SerializeField] private Button button3;

    [SerializeField] private TextMeshProUGUI description1;
    [SerializeField] private TextMeshProUGUI description2;
    [SerializeField] private TextMeshProUGUI description3;

    private List<Button> buttons;
    private List<TextMeshProUGUI> descriptions;

    private bool bonusSelected = false;

    private void Awake()
    {
        buttons = new List<Button> { button1, button2, button3 };
        descriptions = new List<TextMeshProUGUI> { description1, description2, description3 };
    }

    public void Open(List<BonusData> bonuses, Action<BonusData> onSelected)
    {
        if (bonuses.Count != 3)
        {
            Debug.LogError("ボーナスは3つ必要です。");
            return;
        }

        bonusSelected = false;

        for (int i = 0; i < buttons.Count; i++)
        {
            int index = i;

            // 説明テキストは説明文
            if (descriptions[i] != null)
                descriptions[i].text = bonuses[i].description;

            buttons[i].onClick.RemoveAllListeners();
            buttons[i].onClick.AddListener(() =>
            {
                if (bonusSelected) return;

                bonusSelected = true;

                onSelected?.Invoke(bonuses[index]);
            });
        }
    }
}
