using System;
using UnityEngine;

public class ClickListener : MonoBehaviour
{
    public event Action MouseClicked;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            MouseClicked?.Invoke();
        }
    }
}
