using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReceiveData{
    public string op;
    public int code;
    public int damage;
    public string id;
    public bool host;
    public static ReceiveData Deserialize(string json)
    {
        ReceiveData resData = JsonUtility.FromJson<ReceiveData>(json);
        return resData;
    }
}
