using TMPro;
using UnityEngine;

public class ListVewItemController : MonoBehaviour
{
	[SerializeField]
	private TMP_Text _text;

	public void Init(int index)
	{
		_text.text = $"Item {index}";
	}
}