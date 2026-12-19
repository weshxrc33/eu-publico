// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[Serializable]
public struct ConsoleKeyInfo // TypeDefIndex: 40108
{

	// Fields
	private readonly char _keyChar; // 0x0
	private readonly ConsoleKey _key; // 0x4
	private readonly ConsoleModifiers _mods; // 0x8

	// Properties
	public char KeyChar { get; }
	public ConsoleKey Key { get; }

	// Methods

	// RVA: 0x8B93504 Offset: 0x8B93504 VA: 0x8B93504
	public void .ctor(char keyChar, ConsoleKey key, bool shift, bool alt, bool control) { }

	// RVA: 0x8B935A4 Offset: 0x8B935A4 VA: 0x8B935A4
	public char get_KeyChar() { }

	// RVA: 0x8B935B4 Offset: 0x8B935B4 VA: 0x8B935B4
	public ConsoleKey get_Key() { }

	// RVA: 0x8B935C4 Offset: 0x8B935C4 VA: 0x8B935C4 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x8B93688 Offset: 0x8B93688 VA: 0x8B93688
	public bool Equals(ConsoleKeyInfo obj) { }

	// RVA: 0x8B937B4 Offset: 0x8B937B4 VA: 0x8B937B4 Slot: 2
	public override int GetHashCode() { }
}
