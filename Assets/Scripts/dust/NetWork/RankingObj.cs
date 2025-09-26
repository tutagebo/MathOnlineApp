using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Rate
{
    public int rate;
    public string name;

}
[Serializable]
public class Score
{
    public int high_score;
    public string name;

}
[Serializable]
public class Combo
{
    public int high_combo;
    public string name;

}
[Serializable]
public class RankingObj
{
    public List<Rate> rate;
    public List<Score> score;
    public List<Combo> combo;

}