// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Meta
public class TypeFormatEventArgs : EventArgs // TypeDefIndex: 43557
{

	// Fields
	private Type type; // 0x10
	private string formattedName; // 0x18
	private readonly bool typeFixed; // 0x20

	// Properties
	public Type Type { get; }
	public string FormattedName { get; }

	// Methods

	// RVA: 0x8C555C8 Offset: 0x8C555C8 VA: 0x8C555C8
	public Type get_Type() { }

	// RVA: 0x8C555D0 Offset: 0x8C555D0 VA: 0x8C555D0
	public string get_FormattedName() { }

	// RVA: 0x8C555D8 Offset: 0x8C555D8 VA: 0x8C555D8
	internal void .ctor(string formattedName) { }

	// RVA: 0x8C55708 Offset: 0x8C55708 VA: 0x8C55708
	internal void .ctor(Type type) { }
}
