using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class CountUp : MonoBehaviour, IPointerClickHandler
{
    public int count = 0;
    public int pointsPerClick = 10;
    public int upgradeCost = 20;
    public TMP_Text countText;

    void Update()
    {
        countText.text = count.ToString();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        count += pointsPerClick;
    }

    public void BuyDoubleUpgrade()
    {
        if (count >= upgradeCost)
        {
            count -= upgradeCost;
            pointsPerClick *= 2;
        }
    }
}
