using System.Collections;
using TMPro;
using UnityEngine;

public class CounterView : MonoBehaviour
{
    [SerializeField] private ClickListener _clickListener;
    [SerializeField] private TextMeshProUGUI _outputText;
    
    private bool _enabled;
    private int _counter;
    private float _delay = 0.5f; 
    private Coroutine _coroutine;

    private void Start()
    {
        _enabled = false;
        _counter = 0;    
    }

    private void OnEnable()
    {
        _clickListener.MouseClicked += OnMouseClick;
    }

    private void OnDisable()
    {
        _clickListener.MouseClicked -= OnMouseClick;
    }

    private void OnMouseClick()
    {
        _enabled = !_enabled;

        if (_enabled)
        {
            _coroutine = StartCoroutine(IncreaseCounter());
        }
        else
        {
            if (_coroutine != null)
                StopCoroutine(IncreaseCounter());
        }
    }

    private IEnumerator IncreaseCounter()
    {
        var wait = new WaitForSeconds(_delay);
        
        while (_enabled)
        {
            _counter++;
            _outputText.text = _counter.ToString();

            yield return wait;
        }
    }
}
