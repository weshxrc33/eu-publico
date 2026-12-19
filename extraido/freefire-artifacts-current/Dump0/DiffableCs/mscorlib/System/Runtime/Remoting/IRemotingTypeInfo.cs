// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
[ComVisible(true)]
public interface IRemotingTypeInfo // TypeDefIndex: 40588
{

	// Properties
	public abstract string TypeName { get; }

	// Methods

	//  Slot: 0
	public abstract string get_TypeName();

	//  Slot: 1
	public abstract bool CanCastTo(Type fromType, object o);
}
