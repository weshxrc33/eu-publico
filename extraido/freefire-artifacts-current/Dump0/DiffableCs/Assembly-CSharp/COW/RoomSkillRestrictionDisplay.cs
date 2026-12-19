// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomSkillRestrictionDisplay // TypeDefIndex: 25036
{

	// Fields
	public ERoomCharacterSkillOption Option; // 0x10
	public ERoomSkillRestrictionMode Mode; // 0x14
	public readonly List<uint> SkillIds; // 0x18
	public int BannedCount; // 0x20
	public int TotalCount; // 0x24

	// Properties
	public bool AllowsAll { get; }
	public bool BansAll { get; }

	// Methods

	// RVA: 0x4589CDC Offset: 0x4589CDC VA: 0x4589CDC
	public bool get_AllowsAll() { }

	// RVA: 0x4589D58 Offset: 0x4589D58 VA: 0x4589D58
	public bool get_BansAll() { }

	// RVA: 0x4589DF0 Offset: 0x4589DF0 VA: 0x4589DF0
	public void .ctor() { }
}
