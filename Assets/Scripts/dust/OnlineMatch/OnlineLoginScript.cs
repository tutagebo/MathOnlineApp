using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OnlineLoginScript : MonoBehaviour
{
    public TextMeshProUGUI playerDataUI,playerGUID;
    [HideInInspector][NonSerialized]
    public HttpReternObj playerData;
    private const string playerIdKey="_player_id_",passwordKey="_password_";
    IEnumerator Start(){
        string playerId = PlayerPrefs.GetString(playerIdKey, "");
        if(playerData==null){
            string password = PlayerPrefs.GetString(passwordKey, "");
            playerData = new();
            string query = "op=l&id="+playerId+"&password="+password;
            yield return NetWorkScript.GET(query,(cb)=>{
                playerData=cb;
            });
        }
        Debug.Log(playerData.data.name);
        Debug.Log(playerData.data.rate);
        playerDataUI.text = "Name\n"+playerData.data.name+"\nRate: "+playerData.data.rate;
        playerGUID.text = playerId;
    }
    
}
