using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InsertStudentView : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private TMP_InputField lastnameInputField;
    [SerializeField] private Button button;

    private InsertStudentController controller;

    private void Awake()
    {
        controller = GetComponent<InsertStudentController>();
        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        controller.SendRequest(nameInputField.text, lastnameInputField.text);
    }

}
