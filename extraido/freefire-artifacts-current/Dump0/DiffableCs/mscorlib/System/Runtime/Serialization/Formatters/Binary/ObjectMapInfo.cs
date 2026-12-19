// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class ObjectMapInfo // TypeDefIndex: 40806
{

	// Fields
	internal int objectId; // 0x10
	private int numMembers; // 0x14
	private string[] memberNames; // 0x18
	private Type[] memberTypes; // 0x20

	// Methods

	// RVA: 0x8A45074 Offset: 0x8A45074 VA: 0x8A45074
	internal void .ctor(int objectId, int numMembers, string[] memberNames, Type[] memberTypes) { }

	// RVA: 0x8A44EB8 Offset: 0x8A44EB8 VA: 0x8A44EB8
	internal bool isCompatible(int numMembers, string[] memberNames, Type[] memberTypes) { }
}
