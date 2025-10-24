using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

public class ListViewController : MonoBehaviour
{
	[SerializeField]
	private RectTransform _content;

	[SerializeField]
	private AssetReference _listViewItemPrefab;

	private IAsyncFactory<ListVewItemController> _itemFactory;

	[Inject]
	public void Construct(IAsyncFactory<ListVewItemController> itemFactory)
	{
		_itemFactory = itemFactory;
		_itemFactory.Init(_listViewItemPrefab);
	}

	private async void Start()
	{
		for(int i = 0; i < 1000; i++)
		{
			var item = await _itemFactory.Create();
			item.Init(i);
			item.transform.SetParent(_content, false);
		}
	}
}
