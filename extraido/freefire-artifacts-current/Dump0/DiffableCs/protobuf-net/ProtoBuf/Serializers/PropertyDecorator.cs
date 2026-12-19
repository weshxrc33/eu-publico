// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class PropertyDecorator : ProtoDecoratorBase // TypeDefIndex: 43518
{

	// Fields
	private readonly PropertyInfo property; // 0x18
	private readonly Type forType; // 0x20
	private readonly bool readOptionsWriteValue; // 0x28
	private readonly MethodInfo shadowSetter; // 0x30

	// Properties
	public override Type ExpectedType { get; }
	public override bool RequiresOldValue { get; }
	public override bool ReturnsValue { get; }

	// Methods

	// RVA: 0x8C369F4 Offset: 0x8C369F4 VA: 0x8C369F4 Slot: 11
	public override Type get_ExpectedType() { }

	// RVA: 0x8C369FC Offset: 0x8C369FC VA: 0x8C369FC Slot: 13
	public override bool get_RequiresOldValue() { }

	// RVA: 0x8C36A04 Offset: 0x8C36A04 VA: 0x8C36A04 Slot: 12
	public override bool get_ReturnsValue() { }

	// RVA: 0x8C36A0C Offset: 0x8C36A0C VA: 0x8C36A0C
	public void .ctor(TypeModel model, Type forType, PropertyInfo property, IProtoSerializer tail) { }

	// RVA: 0x8C36B18 Offset: 0x8C36B18 VA: 0x8C36B18
	private static void SanityCheck(TypeModel model, PropertyInfo property, IProtoSerializer tail, out bool writeValue, bool nonPublic, bool allowInternal) { }

	// RVA: 0x8C36F58 Offset: 0x8C36F58 VA: 0x8C36F58
	private static MethodInfo GetShadowSetter(TypeModel model, PropertyInfo property) { }

	// RVA: 0x8C371AC Offset: 0x8C371AC VA: 0x8C371AC Slot: 14
	public override void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C37324 Offset: 0x8C37324 VA: 0x8C37324 Slot: 15
	public override object Read(object value, ProtoReader source) { }

	// RVA: 0x8C375E4 Offset: 0x8C375E4 VA: 0x8C375E4 Slot: 16
	protected override void EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C37690 Offset: 0x8C37690 VA: 0x8C37690 Slot: 17
	protected override void EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C37D54 Offset: 0x8C37D54 VA: 0x8C37D54
	internal static bool CanWrite(TypeModel model, MemberInfo member) { }
}
