using UnityEngine;

public class Manage_PowerUp : MonoBehaviour
{
    public int cost = 100;
    public Manage_Building target;

    CountUp counter;

    void Start()
    {
        counter = FindAnyObjectByType<CountUp>();
    }

    public void Buy()
    {
        if (counter.count >= cost)
        {
            counter.count -= cost;
            cost *= 2;
            target.reward *= 2;
        }
    }
}
