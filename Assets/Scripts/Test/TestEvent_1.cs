using Core;
using UnityEngine;
using static Core.Events;

public class TestEvent_1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EventCenter.Instance.Fire<EnemyKilledEvent>(new EnemyKilledEvent { TotalKills = 10 });
    }
}
