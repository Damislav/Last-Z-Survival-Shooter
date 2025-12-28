using System.Diagnostics;
using UnityEngine;

public class DebugSpawnerTrace : MonoBehaviour
{
    void Awake()
    {
        StackTrace trace = new StackTrace();
        UnityEngine.Debug.Log("Object instantiated. Stack trace:\n" + trace);
    }
}
