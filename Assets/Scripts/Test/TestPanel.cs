using UnityEngine;

namespace Core
{
    public class TestPanel : UIPanel
    {
        protected override void OnInit()
        {
            base.OnInit();
            Debug.Log("[TestPanel]OnInit");
        }

        protected override void OnOpen()
        {
            base.OnOpen();
            Debug.Log("[TestPanel]OnOpen");
        }

        protected override void OnClose()
        {
            base.OnClose();
            Debug.Log("[TestPanel]OnClose");
        }
    }
}

