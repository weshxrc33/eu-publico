// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Proxies
[ComVisible(true)]
public abstract class RealProxy // TypeDefIndex: 40617
{

	// Fields
	private Type class_to_proxy; // 0x10
	internal Context _targetContext; // 0x18
	internal MarshalByRefObject _server; // 0x20
	private int _targetDomainId; // 0x28
	internal string _targetUri; // 0x30
	internal Identity _objectIdentity; // 0x38
	private object _objTP; // 0x40
	private object _stubData; // 0x48

	// Properties
	internal Identity ObjectIdentity { get; set; }

	// Methods

	// RVA: 0x8A0B338 Offset: 0x8A0B338 VA: 0x8A0B338
	protected void .ctor() { }

	// RVA: 0x8A0B348 Offset: 0x8A0B348 VA: 0x8A0B348
	protected void .ctor(Type classToProxy) { }

	// RVA: 0x8A0B468 Offset: 0x8A0B468 VA: 0x8A0B468
	internal void .ctor(Type classToProxy, ClientIdentity identity) { }

	// RVA: 0x8A0B350 Offset: 0x8A0B350 VA: 0x8A0B350
	protected void .ctor(Type classToProxy, IntPtr stub, object stubData) { }

	// RVA: 0x8A0B49C Offset: 0x8A0B49C VA: 0x8A0B49C
	private static Type InternalGetProxyType(object transparentProxy) { }

	// RVA: 0x8A0B4A0 Offset: 0x8A0B4A0 VA: 0x8A0B4A0
	public Type GetProxiedType() { }

	// RVA: 0x8A0B564 Offset: 0x8A0B564 VA: 0x8A0B564 Slot: 4
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A0B608 Offset: 0x8A0B608 VA: 0x8A0B608
	internal Identity get_ObjectIdentity() { }

	// RVA: 0x8A0B610 Offset: 0x8A0B610 VA: 0x8A0B610
	internal void set_ObjectIdentity(Identity value) { }

	//  Slot: 5
	public abstract IMessage Invoke(IMessage msg);

	// RVA: 0x8A0A35C Offset: 0x8A0A35C VA: 0x8A0A35C
	internal static object PrivateInvoke(RealProxy rp, IMessage msg, out Exception exc, out object[] out_args) { }

	// RVA: 0x8A0C9F8 Offset: 0x8A0C9F8 VA: 0x8A0C9F8 Slot: 6
	internal virtual object InternalGetTransparentProxy(string className) { }

	// RVA: 0x8A0C9FC Offset: 0x8A0C9FC VA: 0x8A0C9FC Slot: 7
	public virtual object GetTransparentProxy() { }

	// RVA: 0x8A0CBE0 Offset: 0x8A0CBE0 VA: 0x8A0CBE0
	protected void AttachServer(MarshalByRefObject s) { }

	// RVA: 0x8A0CBE8 Offset: 0x8A0CBE8 VA: 0x8A0CBE8
	internal void SetTargetDomain(int domainId) { }

	// RVA: 0x8A0CBF0 Offset: 0x8A0CBF0 VA: 0x8A0CBF0
	internal object GetAppDomainTarget() { }

	// RVA: 0x8A0C0FC Offset: 0x8A0C0FC VA: 0x8A0C0FC
	private static object[] ProcessResponse(IMethodReturnMessage mrm, MonoMethodMessage call) { }
}
