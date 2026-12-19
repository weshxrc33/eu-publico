// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[ComVisible(true)]
public interface IMethodReturnMessage : IMethodMessage, IMessage // TypeDefIndex: 40702
{

	// Properties
	public abstract Exception Exception { get; }
	public abstract object[] OutArgs { get; }
	public abstract object ReturnValue { get; }

	// Methods

	//  Slot: 0
	public abstract Exception get_Exception();

	//  Slot: 1
	public abstract object[] get_OutArgs();

	//  Slot: 2
	public abstract object get_ReturnValue();
}
