using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class InsertStudentController : MonoBehaviour
{
    private const string url= "http://localhost/prograch252/library/insert_student.php";
    public void SendRequest(string name, string lastname)
    {
        StartCoroutine(Send(name, lastname));
    }

    private IEnumerator Send(string name, string lastname)
    {
        WWWForm form = new WWWForm();
        form.AddField("name", name);
        form.AddField("lastname", lastname);

        using(UnityWebRequest www = UnityWebRequest.Post(url, form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                Debug.Log(www.downloadHandler.text);
            }
            else
            {
                Debug.Log(www.error);
            }
        }
    }
}
