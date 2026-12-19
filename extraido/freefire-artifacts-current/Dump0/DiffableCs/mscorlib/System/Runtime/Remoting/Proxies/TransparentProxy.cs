// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Proxies
internal class TransparentProxy // TypeDefIndex: 40616
{

	// Fields
	public RealProxy _rp; // 0x10
	private RuntimeRemoteClassHandle _class; // 0x18
	private bool _custom_type_info; // 0x20

	// Properties
	private bool IsContextBoundObject { get; }
	private Context TargetContext { get; }

	// Methods

	// RVA: 0x8A09D54 Offset: 0x8A09D54 VA: 0x8A09D54
	internal RuntimeType GetProxyType() { }

	// RVA: 0x8A09E40 Offset: 0x8A09E40 VA: 0x8A09E40
	private bool get_IsContextBoundObject() { }

	// RVA: 0x8A09E60 Offset: 0x8A09E60 VA: 0x8A09E60
	private Context get_TargetContext() { }

	// RVA: 0x8A09E7C Offset: 0x8A09E7C VA: 0x8A09E7C
	private bool InCurrentContext() { }

	// RVA: 0x8A09ECC Offset: 0x8A09ECC VA: 0x8A09ECC
	internal object LoadRemoteFieldNew(IntPtr classPtr, IntPtr fieldPtr) { }

	// RVA: 0x8A0AFA4 Offset: 0x8A0AFA4 VA: 0x8A0AFA4
	internal void StoreRemoteField(IntPtr classPtr, IntPtr fieldPtr, object arg) { }

	// RVA: 0x8A0B2F4 Offset: 0x8A0B2F4 VA: 0x8A0B2F4
	public void .ctor() { }
}
