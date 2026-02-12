using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const int MouseButton = 0;

    public event Action MouseButtonPressed;

    private void Update()
    {
        if (Input.GetMouseButtonDown(MouseButton))
            MouseButtonPressed?.Invoke();
    }
}