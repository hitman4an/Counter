using System.Collections;
using TMPro;
using UnityEngine;

public class CounterView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _outputText;
    [SerializeField] private Counter _counter;

    private void OnEnable() => _counter.CounterChanged += OnCounterChanged;

    private void OnDisable() => _counter.CounterChanged -= OnCounterChanged;
    
    private void OnCounterChanged(int counter)
    {
        _outputText.text = counter.ToString();
    }
}
