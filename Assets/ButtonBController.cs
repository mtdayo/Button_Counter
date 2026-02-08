using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class ButtonBController : MonoBehaviour
{
    public NumberManager numberManager;
    public void OnClick()
    {
               numberManager.ResetNumber();
    }
}
