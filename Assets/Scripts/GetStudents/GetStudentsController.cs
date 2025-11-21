using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class GetStudentsController : MonoBehaviour
{
    private const string url = "http://localhost/prograch252/library/get_student_by_name.php";
    public void SendRequest(Action<GetStudentModel> callback,string name)
    {
        StartCoroutine(Send(callback,name));
    }

    private IEnumerator Send(Action<GetStudentModel> callback,string name)
    {
        WWWForm form = new WWWForm();
        form.AddField("name", name);

        using (UnityWebRequest www = UnityWebRequest.Post(url, form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                Debug.Log(www.downloadHandler.text);
                GetStudentModel model = JsonUtility.FromJson<GetStudentModel>(www.downloadHandler.text);
                callback?.Invoke(model);
            }
            else
            {
                Debug.Log(www.error);
            }
        }
    }
}


