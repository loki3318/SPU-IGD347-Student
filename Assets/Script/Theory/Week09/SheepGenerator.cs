using System;
using UnityEngine;

public class SheepGenerator : MonoBehaviour
{
    void Start()
    {
        Sheep toro = new Sheep(0);
        Sheep alice = new Sheep(1);
        Sheep dave = new Sheep(3);

        Debug.Log("toro is number "
            + toro.SheepNumber);
        Debug.Log("totalSheep is "
            + Sheep._totalSheepCount);

        Debug.Log("alice is number " +
            alice.AskNumber());
        Debug.Log("All Sheep in farm " +
            Sheep.GetAllSheep());

        dave.SetNumber(2);
        Debug.Log("dave is number " +
          dave.ASheepNumber);
        Sheep.RemoveSheep(1);
        Debug.Log("All Sheep in farm " +
            "after remove " +
            Sheep.TotalSheepCount);
        //Sheep.SheepNumber
        //toro._totalSheepCount

        //FarmUtils farm = new FarmUtils();
        int WooCapacity = FarmUtils.CalculateWooCapacity(Sheep.GetAllSheep());
        Debug.Log("WooCapacity is " + WooCapacity);
        Debug.Log("Daytime this month is " + FarmUtils.DayTime + " hours");
        //FarmUtils.WoolCapacity = 5;
    }
}
