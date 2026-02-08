using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public NumberManager numberManager;
    public TMP_Text numberText;

    void Update()
    {
        numberText.text = numberManager.Number.ToString() + "%";
    }
}

