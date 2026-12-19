// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Contexts
[ComVisible(true)]
public interface IContextAttribute // TypeDefIndex: 40634
{

	// Methods

	//  Slot: 0
	public abstract void GetPropertiesForNewContext(IConstructionCallMessage msg);

	//  Slot: 1
	public abstract bool IsContextOK(Context ctx, IConstructionCallMessage msg);
}
