// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[ComVisible(true)]
public class ReturnMessage : IMethodReturnMessage, IMethodMessage, IMessage, IInternalMessage // TypeDefIndex: 40715
{

	// Fields
	private object[] _outArgs; // 0x10
	private object[] _args; // 0x18
	private LogicalCallContext _callCtx; // 0x20
	private object _returnValue; // 0x28
	private string _uri; // 0x30
	private Exception _exception; // 0x38
	private MethodBase _methodBase; // 0x40
	private string _methodName; // 0x48
	private Type[] _methodSignature; // 0x50
	private string _typeName; // 0x58
	private MethodReturnDictionary _properties; // 0x60
	private Identity _targetIdentity; // 0x68
	private ArgInfo _inArgInfo; // 0x70

	// Properties
	public int ArgCount { get; }
	public object[] Args { get; }
	public LogicalCallContext LogicalCallContext { get; }
	public MethodBase MethodBase { get; }
	public string MethodName { get; }
	public object MethodSignature { get; }
	public virtual IDictionary Properties { get; }
	public string TypeName { get; }
	public string Uri { get; set; }
	private string System.Runtime.Remoting.Messaging.IInternalMessage.Uri { get; set; }
	public Exception Exception { get; }
	public object[] OutArgs { get; }
	public virtual object ReturnValue { get; }
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity { get; set; }

	// Methods

	// RVA: 0x8A0BB00 Offset: 0x8A0BB00 VA: 0x8A0BB00
	public void .ctor(object ret, object[] outArgs, int outArgsCount, LogicalCallContext callCtx, IMethodCallMessage mcm) { }

	// RVA: 0x8A0B968 Offset: 0x8A0B968 VA: 0x8A0B968
	public void .ctor(Exception e, IMethodCallMessage mcm) { }

	// RVA: 0x8A2BE5C Offset: 0x8A2BE5C VA: 0x8A2BE5C Slot: 7
	public int get_ArgCount() { }

	// RVA: 0x8A2BE78 Offset: 0x8A2BE78 VA: 0x8A2BE78 Slot: 8
	public object[] get_Args() { }

	// RVA: 0x8A2BE80 Offset: 0x8A2BE80 VA: 0x8A2BE80 Slot: 9
	public LogicalCallContext get_LogicalCallContext() { }

	// RVA: 0x8A2BF08 Offset: 0x8A2BF08 VA: 0x8A2BF08 Slot: 10
	public MethodBase get_MethodBase() { }

	// RVA: 0x8A2BF10 Offset: 0x8A2BF10 VA: 0x8A2BF10 Slot: 11
	public string get_MethodName() { }

	// RVA: 0x8A2BFA4 Offset: 0x8A2BFA4 VA: 0x8A2BFA4 Slot: 12
	public object get_MethodSignature() { }

	// RVA: 0x8A2C10C Offset: 0x8A2C10C VA: 0x8A2C10C Slot: 21
	public virtual IDictionary get_Properties() { }

	// RVA: 0x8A2C1A8 Offset: 0x8A2C1A8 VA: 0x8A2C1A8 Slot: 13
	public string get_TypeName() { }

	// RVA: 0x8A2C264 Offset: 0x8A2C264 VA: 0x8A2C264 Slot: 14
	public string get_Uri() { }

	// RVA: 0x8A2C26C Offset: 0x8A2C26C VA: 0x8A2C26C
	public void set_Uri(string value) { }

	// RVA: 0x8A2C274 Offset: 0x8A2C274 VA: 0x8A2C274 Slot: 19
	private string System.Runtime.Remoting.Messaging.IInternalMessage.get_Uri() { }

	// RVA: 0x8A2C27C Offset: 0x8A2C27C VA: 0x8A2C27C Slot: 20
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_Uri(string value) { }

	// RVA: 0x8A2C284 Offset: 0x8A2C284 VA: 0x8A2C284 Slot: 15
	public object GetArg(int argNum) { }

	// RVA: 0x8A2C2B8 Offset: 0x8A2C2B8 VA: 0x8A2C2B8 Slot: 4
	public Exception get_Exception() { }

	// RVA: 0x8A2C2C0 Offset: 0x8A2C2C0 VA: 0x8A2C2C0 Slot: 5
	public object[] get_OutArgs() { }

	// RVA: 0x8A2C3B4 Offset: 0x8A2C3B4 VA: 0x8A2C3B4 Slot: 22
	public virtual object get_ReturnValue() { }

	// RVA: 0x8A2C3BC Offset: 0x8A2C3BC VA: 0x8A2C3BC Slot: 17
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	// RVA: 0x8A2C3C4 Offset: 0x8A2C3C4 VA: 0x8A2C3C4 Slot: 18
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }
}
