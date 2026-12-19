// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
internal class ClientIdentity : Identity // TypeDefIndex: 40590
{

	// Fields
	private WeakReference _proxyReference; // 0x48

	// Properties
	public MarshalByRefObject ClientProxy { get; set; }
	public string TargetUri { get; }

	// Methods

	// RVA: 0x89F7610 Offset: 0x89F7610 VA: 0x89F7610
	public void .ctor(string objectUri, ObjRef objRef) { }

	// RVA: 0x89F7780 Offset: 0x89F7780 VA: 0x89F7780
	public MarshalByRefObject get_ClientProxy() { }

	// RVA: 0x89F7828 Offset: 0x89F7828 VA: 0x89F7828
	public void set_ClientProxy(MarshalByRefObject value) { }

	// RVA: 0x89F789C Offset: 0x89F789C VA: 0x89F789C Slot: 4
	public override ObjRef CreateObjRef(Type requestedType) { }

	// RVA: 0x89F78A4 Offset: 0x89F78A4 VA: 0x89F78A4
	public string get_TargetUri() { }
}
