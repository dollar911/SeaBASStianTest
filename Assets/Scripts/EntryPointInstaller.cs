using Zenject;

public class EntryPointInstaller : MonoInstaller
{
	public override void InstallBindings()
    {
		Container.Bind<IAsyncFactory<ListVewItemController>>().To<AddressablesFactory<ListVewItemController>>().AsSingle();
	}

	private void OnDestroy()
	{
		var factory = Container.TryResolve<IAsyncFactory<ListVewItemController>>() as AddressablesFactory<ListVewItemController>;
		factory?.Dispose();
	}
}