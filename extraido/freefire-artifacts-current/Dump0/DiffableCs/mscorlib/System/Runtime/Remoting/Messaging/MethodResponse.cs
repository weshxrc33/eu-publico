// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[ComVisible(true)]
[CLSCompliant(false)]
[Serializable]
public class MethodResponse : IMethodReturnMessage, IMethodMessage, IMessage, ISerializable, IInternalMessage // TypeDefIndex: 40707
{

	// Fields
	private string _methodName; // 0x10
	private string _uri; // 0x18
	private string _typeName; // 0x20
	private MethodBase _methodBase; // 0x28
	private object _returnValue; // 0x30
	private Exception _exception; // 0x38
	private Type[] _methodSignature; // 0x40
	private ArgInfo _inArgInfo; // 0x48
	private object[] _args; // 0x50
	private object[] _outArgs; // 0x58
	private IMethodCallMessage _callMsg; // 0x60
	private LogicalCallContext _callContext; // 0x68
	private Identity _targetIdentity; // 0x70
	protected IDictionary ExternalProperties; // 0x78
	protected IDictionary InternalProperties; // 0x80

	// Properties
	public int ArgCount { get; }
	public object[] Args { get; }
	public Exception Exception { get; }
	public LogicalCallContext LogicalCallContext { get; }
	public MethodBase MethodBase { get; }
	public string MethodName { get; }
	public object MethodSignature { get; }
	public object[] OutArgs { get; }
	public virtual IDictionary Properties { get; }
	public object ReturnValue { get; }
	public string TypeName { get; }
	public string Uri { get; set; }
	private string System.Runtime.Remoting.Messaging.IInternalMessage.Uri { get; set; }
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity { get; set; }

	// Methods

	// RVA: 0x8A189B0 Offset: 0x8A189B0 VA: 0x8A189B0
	internal void .ctor(Exception e, IMethodCallMessage msg) { }

	// RVA: 0x8A0E0E8 Offset: 0x8A0E0E8 VA: 0x8A0E0E8
	internal void .ctor(object returnValue, object[] outArgs, LogicalCallContext callCtx, IMethodCallMessage msg) { }

	// RVA: 0x8A1A3CC Offset: 0x8A1A3CC VA: 0x8A1A3CC
	internal void .ctor(IMethodCallMessage msg, CADMethodReturnMessage retmsg) { }

	// RVA: 0x8A25D54 Offset: 0x8A25D54 VA: 0x8A25D54
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A29430 Offset: 0x8A29430 VA: 0x8A29430
	internal void InitMethodProperty(string key, object value) { }

	// RVA: 0x8A29984 Offset: 0x8A29984 VA: 0x8A29984 Slot: 7
	public int get_ArgCount() { }

	// RVA: 0x8A2999C Offset: 0x8A2999C VA: 0x8A2999C Slot: 8
	public object[] get_Args() { }

	// RVA: 0x8A299A4 Offset: 0x8A299A4 VA: 0x8A299A4 Slot: 4
	public Exception get_Exception() { }

	// RVA: 0x8A299AC Offset: 0x8A299AC VA: 0x8A299AC Slot: 9
	public LogicalCallContext get_LogicalCallContext() { }

	// RVA: 0x8A29A34 Offset: 0x8A29A34 VA: 0x8A29A34 Slot: 10
	public MethodBase get_MethodBase() { }

	// RVA: 0x8A29B68 Offset: 0x8A29B68 VA: 0x8A29B68 Slot: 11
	public string get_MethodName() { }

	// RVA: 0x8A29D80 Offset: 0x8A29D80 VA: 0x8A29D80 Slot: 12
	public object get_MethodSignature() { }

	// RVA: 0x8A29EE0 Offset: 0x8A29EE0 VA: 0x8A29EE0 Slot: 5
	public object[] get_OutArgs() { }

	// RVA: 0x8A25DF0 Offset: 0x8A25DF0 VA: 0x8A25DF0 Slot: 22
	public virtual IDictionary get_Properties() { }

	// RVA: 0x8A2A114 Offset: 0x8A2A114 VA: 0x8A2A114 Slot: 6
	public object get_ReturnValue() { }

	// RVA: 0x8A29C74 Offset: 0x8A29C74 VA: 0x8A29C74 Slot: 13
	public string get_TypeName() { }

	// RVA: 0x8A2A11C Offset: 0x8A2A11C VA: 0x8A2A11C Slot: 14
	public string get_Uri() { }

	// RVA: 0x8A2A228 Offset: 0x8A2A228 VA: 0x8A2A228
	public void set_Uri(string value) { }

	// RVA: 0x8A2A230 Offset: 0x8A2A230 VA: 0x8A2A230 Slot: 20
	private string System.Runtime.Remoting.Messaging.IInternalMessage.get_Uri() { }

	// RVA: 0x8A2A234 Offset: 0x8A2A234 VA: 0x8A2A234 Slot: 21
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_Uri(string value) { }

	// RVA: 0x8A2A23C Offset: 0x8A2A23C VA: 0x8A2A23C Slot: 15
	public object GetArg(int argNum) { }

	// RVA: 0x8A2A270 Offset: 0x8A2A270 VA: 0x8A2A270 Slot: 23
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A2A744 Offset: 0x8A2A744 VA: 0x8A2A744 Slot: 18
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	// RVA: 0x8A2A74C Offset: 0x8A2A74C VA: 0x8A2A74C Slot: 19
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }
}
