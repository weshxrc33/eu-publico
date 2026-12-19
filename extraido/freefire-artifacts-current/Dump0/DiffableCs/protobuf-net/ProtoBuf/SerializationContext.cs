// Dll : protobuf-net.dll
// Namespace: ProtoBuf
public sealed class SerializationContext // TypeDefIndex: 43486
{

	// Fields
	private bool frozen; // 0x10
	private object context; // 0x18
	private static readonly SerializationContext default; // 0x0
	private StreamingContextStates state; // 0x20

	// Properties
	internal static SerializationContext Default { get; }

	// Methods

	// RVA: 0x8C1C878 Offset: 0x8C1C878 VA: 0x8C1C878
	internal void Freeze() { }

	// RVA: 0x8C22A6C Offset: 0x8C22A6C VA: 0x8C22A6C
	private static void .cctor() { }

	// RVA: 0x8C1C7FC Offset: 0x8C1C7FC VA: 0x8C1C7FC
	internal static SerializationContext get_Default() { }

	// RVA: 0x8C22B08 Offset: 0x8C22B08 VA: 0x8C22B08
	public static StreamingContext op_Implicit(SerializationContext ctx) { }

	// RVA: 0x8C22AF8 Offset: 0x8C22AF8 VA: 0x8C22AF8
	public void .ctor() { }
}
