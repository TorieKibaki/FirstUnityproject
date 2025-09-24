using UnityEngine;
using UnityEngine.UI;

public class UpdateButtonLabel : MonoBehaviour
{
    public Button restartButton; // Assign in Inspector

    void Start()
    {
        

        //Using TextMeshPro (TMP)
        
        TMPro.TextMeshProUGUI tmpText = restartButton.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        if (tmpText != null)
        {
            tmpText.text = "Restart";
        }
        
    }
}
