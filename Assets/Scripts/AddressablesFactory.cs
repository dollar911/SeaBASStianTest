using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

public interface IAsyncFactory<T> where T : Component
{
	public void Init(AssetReference assetReference);
	public UniTask<T> Create();
}

public class AddressablesFactory<T> : IAsyncFactory<T>, IDisposable where T : Component
{
	private readonly DiContainer _container;
	private readonly CancellationTokenSource _cts = new();

	private AssetReference _assetReference;
	private GameObject _prefab;

	public AddressablesFactory(DiContainer container)
	{
		_container = container;
	}

	public void Init(AssetReference assetReference) 
	{
		_assetReference = assetReference;
		_prefab = null;
	}

	public async UniTask<T> Create()
	{
		if(_assetReference == null)
			throw new System.InvalidOperationException("AssetReference is not initialized. Call Init() before Create().");

		if(_prefab == null)
			_prefab = await _assetReference.LoadAssetAsync<GameObject>().ToUniTask(cancellationToken: _cts.Token);

		return _container.InstantiatePrefabForComponent<T>(_prefab);
	}

	public void Dispose()
	{
		_cts.Cancel();
		_cts.Dispose();
		_assetReference.ReleaseAsset();
	}
}