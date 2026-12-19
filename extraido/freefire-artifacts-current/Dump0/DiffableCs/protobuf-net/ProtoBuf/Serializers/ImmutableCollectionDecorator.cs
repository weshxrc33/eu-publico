// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal sealed class ImmutableCollectionDecorator : ListDecorator // TypeDefIndex: 43505
{

	// Fields
	private readonly MethodInfo builderFactory; // 0x40
	private readonly MethodInfo add; // 0x48
	private readonly MethodInfo addRange; // 0x50
	private readonly MethodInfo finish; // 0x58

	// Properties
	protected override bool RequireAdd { get; }

	// Methods

	// RVA: 0x8C2C69C Offset: 0x8C2C69C VA: 0x8C2C69C Slot: 18
	protected override bool get_RequireAdd() { }

	// RVA: 0x8C2C6A4 Offset: 0x8C2C6A4 VA: 0x8C2C6A4
	private static Type ResolveIReadOnlyCollection(Type declaredType, Type t) { }

	// RVA: 0x8C2C88C Offset: 0x8C2C88C VA: 0x8C2C88C
	internal static bool IdentifyImmutable(TypeModel model, Type declaredType, out MethodInfo builderFactory, out MethodInfo add, out MethodInfo addRange, out MethodInfo finish) { }

	// RVA: 0x8C2D1E0 Offset: 0x8C2D1E0 VA: 0x8C2D1E0
	internal void .ctor(TypeModel model, Type declaredType, Type concreteType, IProtoSerializer tail, int fieldNumber, bool writePacked, WireType packedWireType, bool returnList, bool overwriteList, bool supportNull, MethodInfo builderFactory, MethodInfo add, MethodInfo addRange, MethodInfo finish) { }

	// RVA: 0x8C2D828 Offset: 0x8C2D828 VA: 0x8C2D828 Slot: 15
	public override object Read(object value, ProtoReader source) { }

	// RVA: 0x8C2E0D4 Offset: 0x8C2E0D4 VA: 0x8C2E0D4 Slot: 17
	protected override void EmitRead(CompilerContext ctx, Local valueFrom) { }
}
