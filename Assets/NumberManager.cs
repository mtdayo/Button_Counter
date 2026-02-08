using JetBrains.Annotations;
using UnityEngine;

public class NumberManager : MonoBehaviour
{
    private readonly int RESET_NUMBER = 0;


    [Header("数値設定")]
    [Tooltip("開始時の数値")]
    [Range(0, 98)]
    public int initialNumber = 0;
    [Tooltip("ボタンBを押せるようになる数値")]
    [Range(0, 98)]
    public int unlockNumber = 50;
    [Tooltip("最大数値、この数値以上には出来ない")]
    [Range(1, 99)]
    public int maxNumber = 99;

    [Header("現在の数値")]
    [SerializeField, ReadOnly]

    private int number;
    public int Number => number;

    void Start()
    {
        SetNumber(initialNumber);
    }

    void SetNumber(int value)
    {
        number = Mathf.Clamp(value, 0,maxNumber);
    }

    public void ResetNumber()
    {
        SetNumber(RESET_NUMBER);
    }

    void OnValidate()
    {
        if (maxNumber < 1)
            maxNumber = 1;

        int oldInitial = initialNumber;
        int oldUnlock = unlockNumber;

        initialNumber = Mathf.Clamp(initialNumber, 0, maxNumber - 1);
        unlockNumber = Mathf.Clamp(unlockNumber, 0, maxNumber - 1);


        if (oldInitial != initialNumber)
        {
            Debug.LogWarning("initialNumber must be smaller than maxNumber");
        }
        if (oldUnlock != unlockNumber)
        {
            Debug.LogWarning("unlockNumber must be smaller than maxNumber");
        }
    }

    public void AddNumber(int add)
    {
        SetNumber(Number + add);
    }

    public void AddRandom()
    {
        int rand = Random.Range(0, 100);

        int add;
        if (rand < 80)
        {
            // 1〜3 をランダムに追加（Random.Range の上限は排他的）
            add = Random.Range(1, 4);
        }
        else if (rand < 95)
        {
            add = 10;
        }
        else
        {
            add = 20;
        }

        AddNumber(add);
    }

    public bool CanPressButtonB()
    {
        if (Number >= maxNumber)
            return true;

        return Number == unlockNumber;

    }
}

