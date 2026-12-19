// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class TagDecorator : ProtoDecoratorBase, IProtoTypeSerializer, IProtoSerializer // TypeDefIndex: 43526
{

	// Fields
	private readonly bool strict; // 0x18
	private readonly int fieldNumber; // 0x1C
	private readonly WireType wireType; // 0x20

	// Properties
	public override Type ExpectedType { get; }
	public override bool RequiresOldValue { get; }
	public override bool ReturnsValue { get; }
	private bool NeedsHint { get; }

	// Methods

	// RVA: 0x8C3B64C Offset: 0x8C3B64C VA: 0x8C3B64C Slot: 18
	public bool HasCallbacks(TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C3B724 Offset: 0x8C3B724 VA: 0x8C3B724 Slot: 19
	public bool CanCreateInstance() { }

	// RVA: 0x8C3B80C Offset: 0x8C3B80C VA: 0x8C3B80C Slot: 20
	public object CreateInstance(ProtoReader source) { }

	// RVA: 0x8C3B910 Offset: 0x8C3B910 VA: 0x8C3B910 Slot: 21
	public void Callback(object value, TypeModel.CallbackType callbackType, SerializationContext context) { }

	// RVA: 0x8C3BA08 Offset: 0x8C3BA08 VA: 0x8C3BA08 Slot: 22
	public void EmitCallback(CompilerContext ctx, Local valueFrom, TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C3BB24 Offset: 0x8C3BB24 VA: 0x8C3BB24 Slot: 23
	public void EmitCreateInstance(CompilerContext ctx) { }

	// RVA: 0x8C3BC28 Offset: 0x8C3BC28 VA: 0x8C3BC28 Slot: 11
	public override Type get_ExpectedType() { }

	// RVA: 0x8C3BCF4 Offset: 0x8C3BCF4 VA: 0x8C3BCF4
	public void .ctor(int fieldNumber, WireType wireType, bool strict, IProtoSerializer tail) { }

	// RVA: 0x8C3BD50 Offset: 0x8C3BD50 VA: 0x8C3BD50 Slot: 13
	public override bool get_RequiresOldValue() { }

	// RVA: 0x8C3BE20 Offset: 0x8C3BE20 VA: 0x8C3BE20 Slot: 12
	public override bool get_ReturnsValue() { }

	// RVA: 0x8C3BEF0 Offset: 0x8C3BEF0 VA: 0x8C3BEF0
	private bool get_NeedsHint() { }

	// RVA: 0x8C3BF00 Offset: 0x8C3BF00 VA: 0x8C3BF00 Slot: 15
	public override object Read(object value, ProtoReader source) { }

	// RVA: 0x8C3C054 Offset: 0x8C3C054 VA: 0x8C3C054 Slot: 14
	public override void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C3C164 Offset: 0x8C3C164 VA: 0x8C3C164 Slot: 16
	protected override void EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C3C2FC Offset: 0x8C3C2FC VA: 0x8C3C2FC Slot: 17
	protected override void EmitRead(CompilerContext ctx, Local valueFrom) { }
}
