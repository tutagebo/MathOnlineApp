using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class PrimeManager : MonoBehaviour
{
    public TextMeshProUGUI targetNumberText;
    public TextMeshProUGUI ansText;
    public static PrimeManager instance;
    void Awake(){
        if (instance == null)instance = this;
    }
    public void GenerateNamber(int a){
        int num = UnityEngine.Random.Range(a,a+5)*UnityEngine.Random.Range(a,a+5);
        targetNumberText.text = num + "";
    }
    public void ResetAnswer(){
        ansText.text = "";
    }
    public int AnswerJudge(){
        int tarNum = int.Parse(targetNumberText.text);
        string[] textAry = ansText.text.Split("×");
        int result = 1;
        foreach(string e in textAry){
            if(e.Contains("^")){
                string[] eAry = e.Split("^");
                int a = int.Parse(eAry[0]);
                if(!IsPrime(a))return -1;
                int b = int.Parse(eAry[1]);
                result *= (int)Math.Pow(a,b);
            }else{
                int a = int.Parse(e);
                if(!IsPrime(a))return -1;
                result *= a;
            }
        }
        if(tarNum==result){
            return tarNum;
        }else return -1;
    }
    bool IsPrime(int num){
        if(num<2)return false;
        if(num==2)return true;
        if(num%2==0)return false;
        double max = Math.Abs(num);
        for(int i=3;i<max;i+=2){
            if(num%i==0)return false;
        }
        return true;
    }
}
