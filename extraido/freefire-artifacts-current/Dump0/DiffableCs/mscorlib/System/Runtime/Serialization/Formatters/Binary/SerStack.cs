// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class SerStack // TypeDefIndex: 40818
{

	// Fields
	internal object[] objects; // 0x10
	internal string stackId; // 0x18
	internal int top; // 0x20

	// Methods

	// RVA: 0x8A4C550 Offset: 0x8A4C550 VA: 0x8A4C550
	internal void .ctor(string stackId) { }

	// RVA: 0x8A4FCC4 Offset: 0x8A4FCC4 VA: 0x8A4FCC4
	internal void Push(object obj) { }

	// RVA: 0x8A4FC48 Offset: 0x8A4FC48 VA: 0x8A4FC48
	internal object Pop() { }

	// RVA: 0x8A56580 Offset: 0x8A56580 VA: 0x8A56580
	internal void IncreaseCapacity() { }

	// RVA: 0x8A546A4 Offset: 0x8A546A4 VA: 0x8A546A4
	internal object Peek() { }

	// RVA: 0x8A551C8 Offset: 0x8A551C8 VA: 0x8A551C8
	internal object PeekPeek() { }

	// RVA: 0x8A4FC38 Offset: 0x8A4FC38 VA: 0x8A4FC38
	internal bool IsEmpty() { }
}
