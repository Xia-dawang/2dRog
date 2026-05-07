using Core;
using UnityEngine;
using static Core.Events;

public class TestEvent_2 : MonoBehaviour
{
    private void Awake()
    {
        EventCenter.Instance.Subscribe<EnemyKilledEvent>(OnPlayerDied);
    }

    private void OnDestroy()
    {
        EventCenter.Instance.Unsubscribe<EnemyKilledEvent>(OnPlayerDied);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnPlayerDied(EnemyKilledEvent e)
    {
        Debug.Log($"调用成功：{e.TotalKills += 6}");
    }


}
