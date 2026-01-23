using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Tracks all the LightSources in the scene.
/// </summary>

[RequireComponent(typeof(Light))]
public class LightSource : MonoBehaviour
{
    private static List<LightSource> _all = new List<LightSource>();
    public static List<LightSource> All => _all;
    
    void OnEnable()
    {
        _all.Add(this);
    }

    void OnDisable()
    {
        _all.Remove(this);
    }
}