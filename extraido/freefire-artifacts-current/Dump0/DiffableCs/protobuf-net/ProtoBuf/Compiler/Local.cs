// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Compiler
internal sealed class Local : IDisposable // TypeDefIndex: 43568
{

	// Fields
	private LocalBuilder value; // 0x10
	private CompilerContext ctx; // 0x18
	private readonly Type type; // 0x20

	// Properties
	public Type Type { get; }
	internal LocalBuilder Value { get; }

	// Methods

	// RVA: 0x8C613FC Offset: 0x8C613FC VA: 0x8C613FC
	public Type get_Type() { }

	// RVA: 0x8C61404 Offset: 0x8C61404 VA: 0x8C61404
	public Local AsCopy() { }

	// RVA: 0x8C610DC Offset: 0x8C610DC VA: 0x8C610DC
	internal LocalBuilder get_Value() { }

	// RVA: 0x8C67EA0 Offset: 0x8C67EA0 VA: 0x8C67EA0 Slot: 4
	public void Dispose() { }

	// RVA: 0x8C67E50 Offset: 0x8C67E50 VA: 0x8C67E50
	private void .ctor(LocalBuilder value, Type type) { }

	// RVA: 0x8C5FB4C Offset: 0x8C5FB4C VA: 0x8C5FB4C
	internal void .ctor(CompilerContext ctx, Type type) { }

	// RVA: 0x8C67EFC Offset: 0x8C67EFC VA: 0x8C67EFC
	internal bool IsSame(Local other) { }
}
