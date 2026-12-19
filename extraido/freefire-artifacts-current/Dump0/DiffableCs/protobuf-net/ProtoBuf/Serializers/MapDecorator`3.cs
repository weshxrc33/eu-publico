// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Serializers
internal class MapDecorator<TDictionary, TKey, TValue> : ProtoDecoratorBase // TypeDefIndex: 43513
{

	// Fields
	private readonly Type concreteType; // 0x0
	private readonly IProtoSerializer keyTail; // 0x0
	private readonly int fieldNumber; // 0x0
	private readonly WireType wireType; // 0x0
	private static readonly MethodInfo indexerSet; // 0x0
	private static readonly TKey DefaultKey; // 0x0
	private static readonly TValue DefaultValue; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private readonly bool <AppendToCollection>k__BackingField; // 0x0

	// Properties
	public override Type ExpectedType { get; }
	public override bool ReturnsValue { get; }
	public override bool RequiresOldValue { get; }
	private bool AppendToCollection { get; }

	// Methods

	// RVA: -1 Offset: -1
	private static MethodInfo GetIndexerSetter() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841BA68 Offset: 0x841BA68 VA: 0x841BA68
	|-MapDecorator<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetIndexerSetter
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override Type get_ExpectedType() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841BDE0 Offset: 0x841BDE0 VA: 0x841BDE0
	|-MapDecorator<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_ExpectedType
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public override bool get_ReturnsValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841BE94 Offset: 0x841BE94 VA: 0x841BE94
	|-MapDecorator<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_ReturnsValue
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public override bool get_RequiresOldValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841BE9C Offset: 0x841BE9C VA: 0x841BE9C
	|-MapDecorator<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_RequiresOldValue
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private bool get_AppendToCollection() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841BF18 Offset: 0x841BF18 VA: 0x841BF18
	|-MapDecorator<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_AppendToCollection
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public override object Read(object untyped, ProtoReader source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841BF20 Offset: 0x841BF20 VA: 0x841BF20
	|-MapDecorator<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Read
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public override void Write(object untyped, ProtoWriter dest) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841C794 Offset: 0x841C794 VA: 0x841C794
	|-MapDecorator<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Write
	*/

	// RVA: -1 Offset: -1 Slot: 16
	protected override void EmitWrite(CompilerContext ctx, Local valueFrom) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841D104 Offset: 0x841D104 VA: 0x841D104
	|-MapDecorator<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.EmitWrite
	*/

	// RVA: -1 Offset: -1 Slot: 17
	protected override void EmitRead(CompilerContext ctx, Local valueFrom) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841DD58 Offset: 0x841DD58 VA: 0x841DD58
	|-MapDecorator<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.EmitRead
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841EF80 Offset: 0x841EF80 VA: 0x841EF80
	|-MapDecorator<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..cctor
	*/
}
