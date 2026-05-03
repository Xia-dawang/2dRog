using Core;
using UnityEngine;

public class UIManagerTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TestOpenNew();
        TestNotRepeatCreat();
        TestOpenNoPrefab();
        TestClose();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void TestOpenNew()
    {
        var panel = UIManager.Instance.Open<TestPanel>("TestPanelGO");
        Debug.Assert(panel != null, "FAIL:Open返回了Null");
        Debug.Assert(panel.gameObject.activeSelf, "FAIL: 面板没有显示");
        Debug.Log("PASS: TestOpenNew");
    }

    void TestNotRepeatCreat()
    {
        var panel1 = UIManager.Instance.Open<TestPanel>("TestPanelGO");
        var panel2 = UIManager.Instance.Open<TestPanel>("TestPanelGO");
        Debug.Assert(ReferenceEquals(panel1, panel2), "FAIL: 创建了两个实例");
        UIManager.Instance.Close("TestPanelGO");
        Debug.Log("PASS: TestNotRepeatCreat");
    }

    void TestOpenNoPrefab()
    {
        var panel1 = UIManager.Instance.Open<TestPanel>("TestPanelGO2");
        Debug.Assert(panel1 == null, "FAIL:应该返回null");
        Debug.Log("PASS: TestOpenNoPrefab");
    }

    void TestClose()
    {
        var panel = UIManager.Instance.Open<TestPanel>("TestPanelGO");
        UIManager.Instance.Close("TestPanelGO");
        Debug.Assert(!panel.gameObject.activeSelf, "FAIL:面板没有被隐藏");
        Debug.Log("PASS: TestClose");
    }
}
