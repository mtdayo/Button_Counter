using UnityEngine;
using UnityEngine.UI;


public class ButtonBEnabler : MonoBehaviour
{
    public NumberManager numberManager;
    public Button buttonB;


    void Update()
    {
        buttonB.interactable = numberManager.CanPressButtonB();
    }
}
