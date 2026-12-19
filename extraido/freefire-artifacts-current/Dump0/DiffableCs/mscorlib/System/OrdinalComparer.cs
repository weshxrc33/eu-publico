// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public class OrdinalComparer : StringComparer // TypeDefIndex: 40068
{

	// Fields
	private readonly bool _ignoreCase; // 0x10

	// Methods

	// RVA: 0x8B81054 Offset: 0x8B81054 VA: 0x8B81054
	internal void .ctor(bool ignoreCase) { }

	// RVA: 0x8B810C4 Offset: 0x8B810C4 VA: 0x8B810C4 Slot: 10
	public override int Compare(string x, string y) { }

	// RVA: 0x8B81114 Offset: 0x8B81114 VA: 0x8B81114 Slot: 11
	public override bool Equals(string x, string y) { }

	// RVA: 0x8B81194 Offset: 0x8B81194 VA: 0x8B81194 Slot: 12
	public override int GetHashCode(string obj) { }

	// RVA: 0x8B8126C Offset: 0x8B8126C VA: 0x8B8126C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8B81310 Offset: 0x8B81310 VA: 0x8B81310 Slot: 2
	public override int GetHashCode() { }
}
