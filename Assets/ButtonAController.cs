using UnityEngine;

public class ButtonAController : MonoBehaviour
{
    public NumberManager numberManager;

    public void OnClick()
    {
        numberManager.AddNumber(1);
    }
}


