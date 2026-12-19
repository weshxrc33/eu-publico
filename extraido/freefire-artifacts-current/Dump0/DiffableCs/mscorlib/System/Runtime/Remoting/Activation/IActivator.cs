// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Activation
[ComVisible(true)]
public interface IActivator // TypeDefIndex: 40662
{

	// Properties
	public abstract IActivator NextActivator { get; }

	// Methods

	//  Slot: 0
	public abstract IActivator get_NextActivator();

	//  Slot: 1
	public abstract IConstructionReturnMessage Activate(IConstructionCallMessage msg);
}
