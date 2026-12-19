// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[Serializable]
internal class ErrorMessage : IMethodCallMessage, IMethodMessage, IMessage // TypeDefIndex: 40693
{

	// Fields
	private string _uri; // 0x10

	// Properties
	public int ArgCount { get; }
	public object[] Args { get; }
	public MethodBase MethodBase { get; }
	public string MethodName { get; }
	public object MethodSignature { get; }
	public virtual IDictionary Properties { get; }
	public string TypeName { get; }
	public string Uri { get; }
	public LogicalCallContext LogicalCallContext { get; }

	// Methods

	// RVA: 0x8A19C10 Offset: 0x8A19C10 VA: 0x8A19C10
	public void .ctor() { }

	// RVA: 0x8A260E8 Offset: 0x8A260E8 VA: 0x8A260E8 Slot: 4
	public int get_ArgCount() { }

	// RVA: 0x8A260F0 Offset: 0x8A260F0 VA: 0x8A260F0 Slot: 5
	public object[] get_Args() { }

	// RVA: 0x8A260F8 Offset: 0x8A260F8 VA: 0x8A260F8 Slot: 7
	public MethodBase get_MethodBase() { }

	// RVA: 0x8A26100 Offset: 0x8A26100 VA: 0x8A26100 Slot: 8
	public string get_MethodName() { }

	// RVA: 0x8A26144 Offset: 0x8A26144 VA: 0x8A26144 Slot: 9
	public object get_MethodSignature() { }

	// RVA: 0x8A2614C Offset: 0x8A2614C VA: 0x8A2614C Slot: 14
	public virtual IDictionary get_Properties() { }

	// RVA: 0x8A26154 Offset: 0x8A26154 VA: 0x8A26154 Slot: 10
	public string get_TypeName() { }

	// RVA: 0x8A26198 Offset: 0x8A26198 VA: 0x8A26198 Slot: 11
	public string get_Uri() { }

	// RVA: 0x8A261A0 Offset: 0x8A261A0 VA: 0x8A261A0 Slot: 12
	public object GetArg(int arg_num) { }

	// RVA: 0x8A261A8 Offset: 0x8A261A8 VA: 0x8A261A8 Slot: 6
	public LogicalCallContext get_LogicalCallContext() { }
}
