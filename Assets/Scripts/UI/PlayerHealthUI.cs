using UnityEngine;
using TMPro;


public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;


    public void UpdateText(float health)
    {
        text.text = health.ToString();
    }

}
