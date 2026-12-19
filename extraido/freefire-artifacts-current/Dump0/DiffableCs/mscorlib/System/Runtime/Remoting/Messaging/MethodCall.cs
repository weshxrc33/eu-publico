// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[CLSCompliant(false)]
[ComVisible(true)]
[Serializable]
public class MethodCall : IMethodCallMessage, IMethodMessage, IMessage, ISerializable, IInternalMessage // TypeDefIndex: 40703
{

	// Fields
	private string _uri; // 0x10
	private string _typeName; // 0x18
	private string _methodName; // 0x20
	private object[] _args; // 0x28
	private Type[] _methodSignature; // 0x30
	private MethodBase _methodBase; // 0x38
	private LogicalCallContext _callContext; // 0x40
	private Identity _targetIdentity; // 0x48
	private Type[] _genericArguments; // 0x50
	protected IDictionary ExternalProperties; // 0x58
	protected IDictionary InternalProperties; // 0x60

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
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity { get; set; }
	private Type[] GenericArguments { get; }

	// Methods

	// RVA: 0x8A2370C Offset: 0x8A2370C VA: 0x8A2370C
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A2667C Offset: 0x8A2667C VA: 0x8A2667C
	internal void .ctor(CADMethodCallMessage msg) { }

	// RVA: 0x8A23700 Offset: 0x8A23700 VA: 0x8A23700
	internal void .ctor() { }

	// RVA: 0x8A0E7F4 Offset: 0x8A0E7F4 VA: 0x8A0E7F4
	internal void CopyFrom(IMethodMessage call) { }

	// RVA: 0x8A23F38 Offset: 0x8A23F38 VA: 0x8A23F38 Slot: 19
	internal virtual void InitMethodProperty(string key, object value) { }

	// RVA: 0x8A2459C Offset: 0x8A2459C VA: 0x8A2459C Slot: 20
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A268E8 Offset: 0x8A268E8 VA: 0x8A268E8 Slot: 4
	public int get_ArgCount() { }

	// RVA: 0x8A26904 Offset: 0x8A26904 VA: 0x8A26904 Slot: 5
	public object[] get_Args() { }

	// RVA: 0x8A2690C Offset: 0x8A2690C VA: 0x8A2690C Slot: 6
	public LogicalCallContext get_LogicalCallContext() { }

	// RVA: 0x8A26994 Offset: 0x8A26994 VA: 0x8A26994 Slot: 7
	public MethodBase get_MethodBase() { }

	// RVA: 0x8A27068 Offset: 0x8A27068 VA: 0x8A27068 Slot: 8
	public string get_MethodName() { }

	// RVA: 0x8A270D8 Offset: 0x8A270D8 VA: 0x8A270D8 Slot: 9
	public object get_MethodSignature() { }

	// RVA: 0x8A24A9C Offset: 0x8A24A9C VA: 0x8A24A9C Slot: 21
	public virtual IDictionary get_Properties() { }

	// RVA: 0x8A27238 Offset: 0x8A27238 VA: 0x8A27238 Slot: 22
	internal virtual void InitDictionary() { }

	// RVA: 0x8A273F0 Offset: 0x8A273F0 VA: 0x8A273F0 Slot: 10
	public string get_TypeName() { }

	// RVA: 0x8A27488 Offset: 0x8A27488 VA: 0x8A27488 Slot: 11
	public string get_Uri() { }

	// RVA: 0x8A27490 Offset: 0x8A27490 VA: 0x8A27490
	public void set_Uri(string value) { }

	// RVA: 0x8A27498 Offset: 0x8A27498 VA: 0x8A27498 Slot: 17
	private string System.Runtime.Remoting.Messaging.IInternalMessage.get_Uri() { }

	// RVA: 0x8A274A0 Offset: 0x8A274A0 VA: 0x8A274A0 Slot: 18
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_Uri(string value) { }

	// RVA: 0x8A274A8 Offset: 0x8A274A8 VA: 0x8A274A8 Slot: 12
	public object GetArg(int argNum) { }

	// RVA: 0x8A274DC Offset: 0x8A274DC VA: 0x8A274DC Slot: 23
	public virtual void Init() { }

	// RVA: 0x8A269D0 Offset: 0x8A269D0 VA: 0x8A269D0
	public void ResolveMethod() { }

	// RVA: 0x8A274E0 Offset: 0x8A274E0 VA: 0x8A274E0
	private Type CastTo(string clientType, Type serverType) { }

	// RVA: 0x8A27730 Offset: 0x8A27730 VA: 0x8A27730
	private static string GetTypeNameFromAssemblyQualifiedName(string aqname) { }

	// RVA: 0x8A277DC Offset: 0x8A277DC VA: 0x8A277DC Slot: 15
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	// RVA: 0x8A277E4 Offset: 0x8A277E4 VA: 0x8A277E4 Slot: 16
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }

	// RVA: 0x8A276A0 Offset: 0x8A276A0 VA: 0x8A276A0
	private Type[] get_GenericArguments() { }
}
