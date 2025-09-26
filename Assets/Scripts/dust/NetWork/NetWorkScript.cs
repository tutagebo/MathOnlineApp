using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class NetWorkScript : MonoBehaviour
{
    public static NetWorkScript instance;
    void Awake(){
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    
    static public IEnumerator GET(string query,Action<HttpReternObj> callback){
        Debug.Log("aaaa");
        var req = UnityWebRequest.Get("http://example.com:9999?"+query);
        HttpReternObj rData = new();
        yield return req.SendWebRequest();
        if (req.result == UnityWebRequest.Result.ConnectionError){
            rData.code = 0;
        }else if (req.result == UnityWebRequest.Result.ProtocolError){
            rData.code = 1;
        }else{
            rData = HttpReternObj.Deserialize(req.downloadHandler.text);
        }
        callback.Invoke(rData);
        yield break;
    }
    public IEnumerator POST(HttpReqestObj obj,Action<int> callback){
        WWWForm form = HttpReqestObj.Serialize(obj);
        Debug.Log(form);
        UnityWebRequest req = UnityWebRequest.Post("http://example.com:9999",form);
        int resultNum = 0;
        yield return req.SendWebRequest();
        if (req.result == UnityWebRequest.Result.ConnectionError){
            resultNum = 0;
        }else if (req.result == UnityWebRequest.Result.ProtocolError){
            resultNum = 1;
        }else{
            resultNum = 200;
        }
        callback.Invoke(resultNum);
    }
}
