// Dll : mscorlib.dll
// Namespace: System.Reflection.Emit
[ComVisible(true)]
[IsReadOnly]
public struct OpCode : IEquatable<OpCode> // TypeDefIndex: 41112
{

	// Fields
	internal readonly byte op1; // 0x0
	internal readonly byte op2; // 0x1
	private readonly byte push; // 0x2
	private readonly byte pop; // 0x3
	private readonly byte size; // 0x4
	private readonly byte type; // 0x5
	private readonly byte args; // 0x6
	private readonly byte flow; // 0x7

	// Properties
	public string Name { get; }

	// Methods

	// RVA: 0x8A90998 Offset: 0x8A90998 VA: 0x8A90998
	internal void .ctor(int p, int q) { }

	// RVA: 0x8A90A10 Offset: 0x8A90A10 VA: 0x8A90A10 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A90B58 Offset: 0x8A90B58 VA: 0x8A90B58 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8A90CC0 Offset: 0x8A90CC0 VA: 0x8A90CC0 Slot: 4
	public bool Equals(OpCode obj) { }

	// RVA: 0x8A90D10 Offset: 0x8A90D10 VA: 0x8A90D10 Slot: 3
	public override string ToString() { }

	// RVA: 0x8A90A50 Offset: 0x8A90A50 VA: 0x8A90A50
	public string get_Name() { }
}
