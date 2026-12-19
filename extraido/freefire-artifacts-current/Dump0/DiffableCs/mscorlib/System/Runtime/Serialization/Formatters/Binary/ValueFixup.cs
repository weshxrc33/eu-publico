// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class ValueFixup // TypeDefIndex: 40822
{

	// Fields
	internal ValueFixupEnum valueFixupEnum; // 0x10
	internal Array arrayObj; // 0x18
	internal int[] indexMap; // 0x20
	internal object header; // 0x28
	internal object memberObject; // 0x30
	internal static MemberInfo valueInfo; // 0x0
	internal ReadObjectInfo objectInfo; // 0x38
	internal string memberName; // 0x40

	// Methods

	// RVA: 0x8A57178 Offset: 0x8A57178 VA: 0x8A57178
	internal void .ctor(Array arrayObj, int[] indexMap) { }

	// RVA: 0x8A571D0 Offset: 0x8A571D0 VA: 0x8A571D0
	internal void .ctor(object memberObject, string memberName, ReadObjectInfo objectInfo) { }

	// RVA: 0x8A5723C Offset: 0x8A5723C VA: 0x8A5723C
	internal void Fixup(ParseRecord record, ParseRecord parent) { }
}
