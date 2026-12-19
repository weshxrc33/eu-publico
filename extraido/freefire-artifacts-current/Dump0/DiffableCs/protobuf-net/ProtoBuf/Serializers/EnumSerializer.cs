// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class EnumSerializer : IProtoSerializer // TypeDefIndex: 43502
{

	// Fields
	private readonly Type enumType; // 0x10
	private readonly EnumSerializer.EnumPair[] map; // 0x18

	// Properties
	public Type ExpectedType { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.RequiresOldValue { get; }
	private bool ProtoBuf.Serializers.IProtoSerializer.ReturnsValue { get; }

	// Methods

	// RVA: 0x8C29388 Offset: 0x8C29388 VA: 0x8C29388
	public void .ctor(Type enumType, EnumSerializer.EnumPair[] map) { }

	// RVA: 0x8C295C4 Offset: 0x8C295C4 VA: 0x8C295C4
	private ProtoTypeCode GetTypeCode() { }

	// RVA: 0x8C29690 Offset: 0x8C29690 VA: 0x8C29690 Slot: 4
	public Type get_ExpectedType() { }

	// RVA: 0x8C29698 Offset: 0x8C29698 VA: 0x8C29698 Slot: 7
	private bool ProtoBuf.Serializers.IProtoSerializer.get_RequiresOldValue() { }

	// RVA: 0x8C296A0 Offset: 0x8C296A0 VA: 0x8C296A0 Slot: 8
	private bool ProtoBuf.Serializers.IProtoSerializer.get_ReturnsValue() { }

	// RVA: 0x8C296A8 Offset: 0x8C296A8 VA: 0x8C296A8
	private int EnumToWire(object value) { }

	// RVA: 0x8C299F8 Offset: 0x8C299F8 VA: 0x8C299F8
	private object WireToEnum(int value) { }

	// RVA: 0x8C29D38 Offset: 0x8C29D38 VA: 0x8C29D38 Slot: 6
	public object Read(object value, ProtoReader source) { }

	// RVA: 0x8C29E14 Offset: 0x8C29E14 VA: 0x8C29E14 Slot: 5
	public void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C29F34 Offset: 0x8C29F34 VA: 0x8C29F34 Slot: 9
	private void ProtoBuf.Serializers.IProtoSerializer.EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C2A76C Offset: 0x8C2A76C VA: 0x8C2A76C Slot: 10
	private void ProtoBuf.Serializers.IProtoSerializer.EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C2A454 Offset: 0x8C2A454 VA: 0x8C2A454
	private static void WriteEnumValue(CompilerContext ctx, ProtoTypeCode typeCode, object value) { }

	// RVA: 0x8C2B1F8 Offset: 0x8C2B1F8 VA: 0x8C2B1F8
	private static void WriteEnumValue(CompilerContext ctx, ProtoTypeCode typeCode, CodeLabel handler, CodeLabel continue, object value, Local local) { }
}

// Dll : protobuf-net.dll
// Namespace: 
public struct EnumPair // TypeDefIndex: 43501
{

	// Fields
	public readonly object RawValue; // 0x0
	public readonly Enum TypedValue; // 0x8
	public readonly int WireValue; // 0x10

	// Methods

	// RVA: 0x8C2B444 Offset: 0x8C2B444 VA: 0x8C2B444
	public void .ctor(int wireValue, object raw, Type type) { }
}
