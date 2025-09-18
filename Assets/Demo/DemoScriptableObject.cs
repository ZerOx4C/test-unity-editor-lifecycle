using UnityEngine;

namespace Demo
{
    [CreateAssetMenu(fileName = "DemoScriptableObject", menuName = "ScriptableObjects/DemoScriptableObject")]
    public class DemoScriptableObject : ScriptableObject
    {
        public DemoData demoData1;
        public DemoData demoData2;
    }
}
