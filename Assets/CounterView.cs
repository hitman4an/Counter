using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CounterView : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _outputText;

    private bool _enabled;
    private int _counter;
    private Coroutine _coroutine;
    private float _delay = 0.5f;    

    private void Start()
    {
        _enabled = false;
        _counter = 0;

        _coroutine = StartCoroutine(IncreaseCounter(_counter));
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnButtonClicked);
        StopCoroutine(_coroutine);
    }

    private void OnButtonClicked()
    {
        _enabled = !_enabled;
    }

    private IEnumerator IncreaseCounter(int counter)
    {
        while (true)
        {
            if (_enabled == true)
            {
                _counter++;
                _outputText.text = _counter.ToString();

                yield return new WaitForSeconds(_delay);
            }

            yield return null;
        }
    }
}
