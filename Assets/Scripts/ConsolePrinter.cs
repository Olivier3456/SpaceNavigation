using System;
using UnityEngine;

public class ConsolePrinter : MonoBehaviour
{

    public void OnDrag(string message)
    {
        if (!String.IsNullOrEmpty(message))
        {
            Debug.Log($"Drag: {message}");
        }
        else
        {
            Debug.Log("Drag.");
        }
    }
}
