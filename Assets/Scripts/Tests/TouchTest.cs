using UnityEngine;
using UnityEngine.UI;

public class TouchTest : MonoBehaviour
{
    public Text statusText;

    void Update()
    {
        if (Input.touchCount > 0)
        {
            statusText.text = "TOUCH DETECTED!";
        }
        else
        {
            statusText.text = "WAITING FOR TOUCH...";
        }
    }
    public void TestButton()
    {
        Debug.Log("NORMAL UI BUTTON WORKS!");
    }
}