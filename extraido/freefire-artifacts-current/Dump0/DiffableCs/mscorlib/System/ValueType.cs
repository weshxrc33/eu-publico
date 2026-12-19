// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
[Serializable]
public abstract class ValueType // TypeDefIndex: 40226
{

	// Methods

	// RVA: 0x8BDB194 Offset: 0x8BDB194 VA: 0x8BDB194
	protected void .ctor() { }

	// RVA: 0x8BDB19C Offset: 0x8BDB19C VA: 0x8BDB19C
	private static bool InternalEquals(object o1, object o2, out object[] fields) { }

	// RVA: 0x8BDB1A0 Offset: 0x8BDB1A0 VA: 0x8BDB1A0
	internal static bool DefaultEquals(object o1, object o2) { }

	// RVA: 0x8BDB384 Offset: 0x8BDB384 VA: 0x8BDB384 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8BDB388 Offset: 0x8BDB388 VA: 0x8BDB388
	internal static int InternalGetHashCode(object o, out object[] fields) { }

	// RVA: 0x8BDB38C Offset: 0x8BDB38C VA: 0x8BDB38C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BDB420 Offset: 0x8BDB420 VA: 0x8BDB420 Slot: 3
	public override string ToString() { }
}
