using UnityEngine;
using UnityEngine.UI;

public class TabsController : MonoBehaviour
{
    [SerializeField]
    private Button[] _buttons;

    [SerializeField]
    private GameObject[] _tabs;

    private void Awake()
    {
        for (var i = 0; i < _buttons.Length; i++)
        {
            var index = i; 
            _buttons[i].onClick.AddListener(() => OnTabButtonClicked(index));
        }
	}

    private void OnTabButtonClicked(int index)
    {
        for (var i = 0; i < _tabs.Length; i++)
        {
            _tabs[i].SetActive(i == index);
        }
	}

	private void OnDestroy()
	{
		for(var i = 0; i < _buttons.Length; i++)
        {
			_buttons[i].onClick.RemoveAllListeners();
		}
	}
}
