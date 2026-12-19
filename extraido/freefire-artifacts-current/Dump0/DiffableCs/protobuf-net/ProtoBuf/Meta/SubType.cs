// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Meta
public sealed class SubType // TypeDefIndex: 43556
{

	// Fields
	private readonly int fieldNumber; // 0x10
	private readonly MetaType derivedType; // 0x18
	private readonly DataFormat dataFormat; // 0x20
	private IProtoSerializer serializer; // 0x28

	// Properties
	public int FieldNumber { get; }
	public MetaType DerivedType { get; }
	internal IProtoSerializer Serializer { get; }

	// Methods

	// RVA: 0x8C55374 Offset: 0x8C55374 VA: 0x8C55374
	public int get_FieldNumber() { }

	// RVA: 0x8C5537C Offset: 0x8C5537C VA: 0x8C5537C
	public MetaType get_DerivedType() { }

	// RVA: 0x8C55384 Offset: 0x8C55384 VA: 0x8C55384
	public void .ctor(int fieldNumber, MetaType derivedType, DataFormat format) { }

	// RVA: 0x8C55470 Offset: 0x8C55470 VA: 0x8C55470
	internal IProtoSerializer get_Serializer() { }

	// RVA: 0x8C554C0 Offset: 0x8C554C0 VA: 0x8C554C0
	private IProtoSerializer BuildSerializer() { }
}
