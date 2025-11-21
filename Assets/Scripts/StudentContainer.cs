using TMPro;
using UnityEngine;

public class StudentContainer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI studentText;

    public void SetUp(string text)
    {
        studentText.text = text;
    }

}
