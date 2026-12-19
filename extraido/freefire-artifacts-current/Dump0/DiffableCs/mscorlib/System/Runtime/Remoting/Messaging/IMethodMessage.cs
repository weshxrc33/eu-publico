// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[ComVisible(true)]
public interface IMethodMessage : IMessage // TypeDefIndex: 40701
{

	// Properties
	public abstract int ArgCount { get; }
	public abstract object[] Args { get; }
	public abstract LogicalCallContext LogicalCallContext { get; }
	public abstract MethodBase MethodBase { get; }
	public abstract string MethodName { get; }
	public abstract object MethodSignature { get; }
	public abstract string TypeName { get; }
	public abstract string Uri { get; }

	// Methods

	//  Slot: 0
	public abstract int get_ArgCount();

	//  Slot: 1
	public abstract object[] get_Args();

	//  Slot: 2
	public abstract LogicalCallContext get_LogicalCallContext();

	//  Slot: 3
	public abstract MethodBase get_MethodBase();

	//  Slot: 4
	public abstract string get_MethodName();

	//  Slot: 5
	public abstract object get_MethodSignature();

	//  Slot: 6
	public abstract string get_TypeName();

	//  Slot: 7
	public abstract string get_Uri();

	//  Slot: 8
	public abstract object GetArg(int argNum);
}
