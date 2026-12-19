// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[Serializable]
internal class MonoMethodMessage : IMethodCallMessage, IMethodMessage, IMessage, IMethodReturnMessage, IInternalMessage // TypeDefIndex: 40709
{

	// Fields
	private RuntimeMethodInfo method; // 0x10
	private object[] args; // 0x18
	private string[] names; // 0x20
	private byte[] arg_types; // 0x28
	public LogicalCallContext ctx; // 0x30
	public object rval; // 0x38
	public Exception exc; // 0x40
	private AsyncResult asyncResult; // 0x48
	private CallType call_type; // 0x50
	private string uri; // 0x58
	private MCMDictionary properties; // 0x60
	private Identity identity; // 0x68
	private Type[] methodSignature; // 0x70

	// Properties
	public IDictionary Properties { get; }
	public int ArgCount { get; }
	public object[] Args { get; }
	public LogicalCallContext LogicalCallContext { get; set; }
	public MethodBase MethodBase { get; }
	public string MethodName { get; }
	public object MethodSignature { get; }
	public string TypeName { get; }
	public string Uri { get; set; }
	public Exception Exception { get; }
	public int OutArgCount { get; }
	public object[] OutArgs { get; }
	public object ReturnValue { get; }
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity { get; set; }
	public AsyncResult AsyncResult { get; }
	internal CallType CallType { get; }

	// Methods

	// RVA: 0x8A2A9BC Offset: 0x8A2A9BC VA: 0x8A2A9BC
	internal void InitMessage(RuntimeMethodInfo method, object[] out_args) { }

	// RVA: 0x8A2AD5C Offset: 0x8A2AD5C VA: 0x8A2AD5C
	public void .ctor(MethodBase method, object[] out_args) { }

	// RVA: 0x8A0A218 Offset: 0x8A0A218 VA: 0x8A0A218
	internal void .ctor(MethodInfo minfo, object[] in_args, object[] out_args) { }

	// RVA: 0x8A2AE30 Offset: 0x8A2AE30 VA: 0x8A2AE30
	private static MethodInfo GetMethodInfo(Type type, string methodName) { }

	// RVA: 0x8A2AEEC Offset: 0x8A2AEEC VA: 0x8A2AEEC
	public void .ctor(Type type, string methodName, object[] in_args) { }

	// RVA: 0x8A2AF28 Offset: 0x8A2AF28 VA: 0x8A2AF28 Slot: 13
	public IDictionary get_Properties() { }

	// RVA: 0x8A2B02C Offset: 0x8A2B02C VA: 0x8A2B02C Slot: 4
	public int get_ArgCount() { }

	// RVA: 0x8A2B0F8 Offset: 0x8A2B0F8 VA: 0x8A2B0F8 Slot: 5
	public object[] get_Args() { }

	// RVA: 0x8A2B100 Offset: 0x8A2B100 VA: 0x8A2B100 Slot: 6
	public LogicalCallContext get_LogicalCallContext() { }

	// RVA: 0x8A2B108 Offset: 0x8A2B108 VA: 0x8A2B108
	public void set_LogicalCallContext(LogicalCallContext value) { }

	// RVA: 0x8A2B110 Offset: 0x8A2B110 VA: 0x8A2B110 Slot: 7
	public MethodBase get_MethodBase() { }

	// RVA: 0x8A2B118 Offset: 0x8A2B118 VA: 0x8A2B118 Slot: 8
	public string get_MethodName() { }

	// RVA: 0x8A2B1AC Offset: 0x8A2B1AC VA: 0x8A2B1AC Slot: 9
	public object get_MethodSignature() { }

	// RVA: 0x8A2B2F8 Offset: 0x8A2B2F8 VA: 0x8A2B2F8 Slot: 10
	public string get_TypeName() { }

	// RVA: 0x8A2B3B4 Offset: 0x8A2B3B4 VA: 0x8A2B3B4 Slot: 19
	public string get_Uri() { }

	// RVA: 0x8A2B3BC Offset: 0x8A2B3BC VA: 0x8A2B3BC Slot: 20
	public void set_Uri(string value) { }

	// RVA: 0x8A0CDC8 Offset: 0x8A0CDC8 VA: 0x8A0CDC8 Slot: 12
	public object GetArg(int arg_num) { }

	// RVA: 0x8A2B3C4 Offset: 0x8A2B3C4 VA: 0x8A2B3C4 Slot: 14
	public Exception get_Exception() { }

	// RVA: 0x8A2B3CC Offset: 0x8A2B3CC VA: 0x8A2B3CC Slot: 21
	public int get_OutArgCount() { }

	// RVA: 0x8A2B550 Offset: 0x8A2B550 VA: 0x8A2B550 Slot: 15
	public object[] get_OutArgs() { }

	// RVA: 0x8A2B814 Offset: 0x8A2B814 VA: 0x8A2B814 Slot: 16
	public object get_ReturnValue() { }

	// RVA: 0x8A2B81C Offset: 0x8A2B81C VA: 0x8A2B81C Slot: 17
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	// RVA: 0x8A2B824 Offset: 0x8A2B824 VA: 0x8A2B824 Slot: 18
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }

	// RVA: 0x8A2B82C Offset: 0x8A2B82C VA: 0x8A2B82C
	public AsyncResult get_AsyncResult() { }

	// RVA: 0x8A0B618 Offset: 0x8A0B618 VA: 0x8A0B618
	internal CallType get_CallType() { }

	// RVA: 0x8A0CD40 Offset: 0x8A0CD40 VA: 0x8A0CD40
	public bool NeedsOutProcessing(out int outCount) { }
}
