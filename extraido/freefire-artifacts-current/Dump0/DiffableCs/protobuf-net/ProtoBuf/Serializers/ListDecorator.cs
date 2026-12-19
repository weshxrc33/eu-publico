// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal class ListDecorator : ProtoDecoratorBase // TypeDefIndex: 43512
{

	// Fields
	private readonly byte options; // 0x18
	private readonly Type declaredType; // 0x20
	private readonly Type concreteType; // 0x28
	private readonly MethodInfo add; // 0x30
	private readonly int fieldNumber; // 0x38
	protected readonly WireType packedWireType; // 0x3C
	private static readonly Type ienumeratorType; // 0x0
	private static readonly Type ienumerableType; // 0x8

	// Properties
	private bool IsList { get; }
	private bool SuppressIList { get; }
	private bool WritePacked { get; }
	private bool SupportNull { get; }
	private bool ReturnList { get; }
	protected virtual bool RequireAdd { get; }
	public override Type ExpectedType { get; }
	public override bool RequiresOldValue { get; }
	public override bool ReturnsValue { get; }
	protected bool AppendToCollection { get; }

	// Methods

	// RVA: 0x8C301E4 Offset: 0x8C301E4 VA: 0x8C301E4
	internal static bool CanPack(WireType wireType) { }

	// RVA: 0x8C301FC Offset: 0x8C301FC VA: 0x8C301FC
	private bool get_IsList() { }

	// RVA: 0x8C30208 Offset: 0x8C30208 VA: 0x8C30208
	private bool get_SuppressIList() { }

	// RVA: 0x8C30214 Offset: 0x8C30214 VA: 0x8C30214
	private bool get_WritePacked() { }

	// RVA: 0x8C30220 Offset: 0x8C30220 VA: 0x8C30220
	private bool get_SupportNull() { }

	// RVA: 0x8C3022C Offset: 0x8C3022C VA: 0x8C3022C
	private bool get_ReturnList() { }

	// RVA: 0x8C30238 Offset: 0x8C30238 VA: 0x8C30238
	internal static ListDecorator Create(TypeModel model, Type declaredType, Type concreteType, IProtoSerializer tail, int fieldNumber, bool writePacked, WireType packedWireType, bool returnList, bool overwriteList, bool supportNull) { }

	// RVA: 0x8C2D37C Offset: 0x8C2D37C VA: 0x8C2D37C
	protected void .ctor(TypeModel model, Type declaredType, Type concreteType, IProtoSerializer tail, int fieldNumber, bool writePacked, WireType packedWireType, bool returnList, bool overwriteList, bool supportNull) { }

	// RVA: 0x8C303AC Offset: 0x8C303AC VA: 0x8C303AC Slot: 18
	protected virtual bool get_RequireAdd() { }

	// RVA: 0x8C303B4 Offset: 0x8C303B4 VA: 0x8C303B4 Slot: 11
	public override Type get_ExpectedType() { }

	// RVA: 0x8C303BC Offset: 0x8C303BC VA: 0x8C303BC Slot: 13
	public override bool get_RequiresOldValue() { }

	// RVA: 0x8C303CC Offset: 0x8C303CC VA: 0x8C303CC Slot: 12
	public override bool get_ReturnsValue() { }

	// RVA: 0x8C2E0C4 Offset: 0x8C2E0C4 VA: 0x8C2E0C4
	protected bool get_AppendToCollection() { }

	// RVA: 0x8C303D8 Offset: 0x8C303D8 VA: 0x8C303D8 Slot: 17
	protected override void EmitRead(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C2EF08 Offset: 0x8C2EF08 VA: 0x8C2EF08
	internal static void EmitReadList(CompilerContext ctx, Local list, IProtoSerializer tail, MethodInfo add, WireType packedWireType, bool castListForAdd) { }

	// RVA: 0x8C30A08 Offset: 0x8C30A08 VA: 0x8C30A08
	private static void EmitReadAndAddItem(CompilerContext ctx, Local list, IProtoSerializer tail, MethodInfo add, bool castListForAdd) { }

	// RVA: 0x8C2EDD8 Offset: 0x8C2EDD8 VA: 0x8C2EDD8
	protected MethodInfo GetEnumeratorInfo(TypeModel model, out MethodInfo moveNext, out MethodInfo current) { }

	// RVA: 0x8C3123C Offset: 0x8C3123C VA: 0x8C3123C
	internal static MethodInfo GetEnumeratorInfo(TypeModel model, Type expectedType, Type itemType, out MethodInfo moveNext, out MethodInfo current) { }

	// RVA: 0x8C31840 Offset: 0x8C31840 VA: 0x8C31840 Slot: 16
	protected override void EmitWrite(CompilerContext ctx, Local valueFrom) { }

	// RVA: 0x8C32404 Offset: 0x8C32404 VA: 0x8C32404 Slot: 14
	public override void Write(object value, ProtoWriter dest) { }

	// RVA: 0x8C32A98 Offset: 0x8C32A98 VA: 0x8C32A98
	private bool CanUsePackedPrefix(object obj) { }

	// RVA: 0x8C32B64 Offset: 0x8C32B64 VA: 0x8C32B64 Slot: 15
	public override object Read(object value, ProtoReader source) { }

	// RVA: 0x8C335B0 Offset: 0x8C335B0 VA: 0x8C335B0
	private static void .cctor() { }
}
