// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
[Serializable]
public abstract class MarshalByRefObject // TypeDefIndex: 40191
{

	// Fields
	private object _identity; // 0x10

	// Properties
	internal ServerIdentity ObjectIdentity { get; set; }

	// Methods

	// RVA: 0x8BC0154 Offset: 0x8BC0154 VA: 0x8BC0154
	protected void .ctor() { }

	// RVA: 0x8BC8AF0 Offset: 0x8BC8AF0 VA: 0x8BC8AF0
	internal ServerIdentity get_ObjectIdentity() { }

	// RVA: 0x8BC8B30 Offset: 0x8BC8B30 VA: 0x8BC8B30
	internal void set_ObjectIdentity(ServerIdentity value) { }

	// RVA: 0x8BC8B70 Offset: 0x8BC8B70 VA: 0x8BC8B70 Slot: 4
	public virtual ObjRef CreateObjRef(Type requestedType) { }

	// RVA: 0x8BC8BB0 Offset: 0x8BC8BB0 VA: 0x8BC8BB0 Slot: 5
	public virtual object InitializeLifetimeService() { }
}
