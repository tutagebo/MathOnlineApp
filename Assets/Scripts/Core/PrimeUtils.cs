using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrimeUtils
{
    /// <summary>
    /// ターゲットナンバーを生成する
    /// </summary>
    /// <param name="level">ターゲットナンバーの平方根の目安</param>
    /// <returns></returns>
    public int Factorize(int level)
    {
        int a = Random.Range(level, level + 5);
        int b = Random.Range(level, level + 5);
        int num = a * b;
        return num;
    }
    /// <summary>
    /// 素数判定
    /// </summary>
    /// <param name="num"></param>
    /// <returns></returns>
    public bool IsPrime(int num)
    {
        if (num < 2) return false;
        if (num == 2) return true;
        if (num % 2 == 0) return false;
        int max = (int)System.Math.Sqrt(num);
        for (int i = 3; i <= max; i += 2)
        {
            if (num % i == 0) return false;
        }
        return true;
    }
    /// <summary>
    /// 素因数分解の答えを解析する
    /// </summary>
    /// <param name="answer">入力された計算式のtext</param>
    /// <returns></returns>
    public int ParseAnswer(string answer)
    {
        string[] textAry = answer.Split("×");
        int result = 1;
        foreach (string token in textAry)
        {
            if (token.Contains("^"))
            {
                string[] primes = token.Split("^");
                int baseNumber = int.Parse(primes[0]);   // 底
                if (!IsPrime(baseNumber)) return -1;
                int expNumber = int.Parse(primes[1]);   // 指数
                int pow = Pow(baseNumber, expNumber);
                if (pow == -1) return -1;   // overflow
                result *= pow;
            }
            else
            {
                int a = int.Parse(token);
                if (!IsPrime(a)) return -1;
                result *= a;
            }
        }
        return result;
    }
    /// <summary>
    /// 素数のべき乗を計算する
    /// </summary>
    /// <param name="a">底</param>
    /// <param name="b">指数</param>
    /// <returns></returns>
    private int Pow(int a, int b)
    {
        try
        {
            checked
            {
                int result = 1;
                for (int i = 0; i < b; i++)
                {
                    result *= a;
                }
                return result;
            }
        }
        catch (System.OverflowException)
        {
            return -1;
        }
    }
}

