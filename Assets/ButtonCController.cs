using UnityEngine;

public class ButtonCController : MonoBehaviour
{
    public NumberManager numberManager;
    public void OnClick()
    {
        numberManager.AddRandom();
    }
}
