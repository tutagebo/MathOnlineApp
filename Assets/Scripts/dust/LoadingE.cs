using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingE : MonoBehaviour
{
    void Update()
    {
        transform.localPosition = new Vector2(Mathf.Cos(Time.time*3)*30,Mathf.Sin(Time.time*4)*30);
    }
}
