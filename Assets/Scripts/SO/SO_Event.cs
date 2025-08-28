using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_Event", menuName = "Scriptable Objects/Events/SO_Event")]
public class SO_Event : ScriptableObject
{
    [TextArea(3,3)]
    [SerializeField] string description;
    [SerializeField] string broadcasters;
    [SerializeField] string listeners;

    public event Action<object, object> OnEventRaised;
    /// <summary>
    /// Takes optional argument
    /// </summary>
    /// <param name="arg"></param>
    public void RaiseEvent(object arg = null, object arg2 = null)
    {
        if (OnEventRaised == null)
        {
            Debug.LogWarning($"!!!No listerners found for {name}!!!");
        }


        OnEventRaised?.Invoke(arg, arg2);
    }
}
