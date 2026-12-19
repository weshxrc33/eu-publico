// Dll : System.dll
// Namespace: System.Net
[Serializable]
public abstract class EndPoint // TypeDefIndex: 43331
{

	// Properties
	public virtual AddressFamily AddressFamily { get; }

	// Methods

	// RVA: 0x8CC088C Offset: 0x8CC088C VA: 0x8CC088C Slot: 4
	public virtual AddressFamily get_AddressFamily() { }

	// RVA: 0x8CC0940 Offset: 0x8CC0940 VA: 0x8CC0940 Slot: 5
	public virtual SocketAddress Serialize() { }

	// RVA: 0x8CC09F4 Offset: 0x8CC09F4 VA: 0x8CC09F4 Slot: 6
	public virtual EndPoint Create(SocketAddress socketAddress) { }

	// RVA: 0x8CC01B8 Offset: 0x8CC01B8 VA: 0x8CC01B8
	protected void .ctor() { }
}
