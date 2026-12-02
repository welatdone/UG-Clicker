using UnityEngine;

public class Manage_Building : MonoBehaviour
{
    public int cost = 50;
    public int reward = 1;

    int owned = 0;
    CountUp counter;

    void Start()
    {
        counter = FindAnyObjectByType<CountUp>();
        InvokeRepeating("Produce", 1, 1);
    }

    void Produce()
    {
        counter.count += owned * reward;
    }

    public void Buy()
    {
        if (counter.count >= cost)
        {
            counter.count -= cost;
            owned += 1;
            cost *= 2;
        }
    }
}
