using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;
using System;
using Photon.Realtime;
using UnityEngine.UI;

public class OnlineMenuManager : MonoBehaviour
{
    public TMP_InputField inputField;
    public GameObject startButton;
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
    private void Connect(string gameVersion)
    {
        if (PhotonNetwork.IsConnected == false)
        {
            PhotonNetwork.GameVersion = gameVersion;
            PhotonNetwork.ConnectUsingSettings();
        }
    }
    public void OnClick()
    {
        Connect("1.0");
        startButton.SetActive(false);
        inputField.interactable = false;
        PhotonNetwork.NickName = playerData.data.name;
        ExitGames.Client.Photon.Hashtable propsToSet = new(){["HP"]=1000};//初期HP
        PhotonNetwork.LocalPlayer.SetCustomProperties(propsToSet);
        propsToSet.Clear();
    }
}
