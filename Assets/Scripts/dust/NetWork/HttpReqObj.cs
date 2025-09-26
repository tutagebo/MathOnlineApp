using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class HttpReqestObj
{
    public string op;
    public string id;
    public string table;
    public Dictionary<string,string> data;
    public static WWWForm Serialize(HttpReqestObj model)
    {
        string dataText = "";
        foreach(KeyValuePair<string,string> ele in model.data){
            dataText += ele.Key+"="+ele.Value+",";
        }
        dataText = dataText[..^1];
        WWWForm form = new WWWForm();
        form.AddField("op",model.op);
        form.AddField("id",model.id??"idNull");
        form.AddField("table",model.table??"");
        form.AddField("data",dataText);
        return form;
    }
}

[Serializable]
public class HttpReternObj
{
    public bool result;
    public int code;
    public RankingObj ranking;
    
    [Serializable]
    public struct Data{
        public string name;
        public int rate;
    };
    public Data data;
    public static HttpReternObj Deserialize(string json)
    {
        HttpReternObj rData = JsonUtility.FromJson<HttpReternObj>(json);
        Debug.Log(json);
        return rData;
    }
}
