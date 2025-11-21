using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GetStudentsView : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private Button button;

    [SerializeField] private GameObject prefab;
    [SerializeField] private Transform container;

    private GetStudentsController controller;

    private void Awake()
    {
        controller = GetComponent<GetStudentsController>();
        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        controller.SendRequest(OnResult,nameInputField.text);
    }

    private void OnResult(GetStudentModel model)
    {
        foreach (Transform t in container.GetComponentInChildren<Transform>())
        {
            if(t!=container.transform)
            {
                Destroy(t.gameObject);
            }
        }

        foreach(StudentModel s in model.data)
        {
            GameObject obj = Instantiate(prefab, container);
            obj.GetComponent<StudentContainer>().SetUp($"{s.student_id} - {s.name} - {s.lastname}");
        }
    }

}
