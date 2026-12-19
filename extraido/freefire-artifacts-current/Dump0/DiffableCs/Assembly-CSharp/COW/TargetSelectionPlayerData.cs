// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TargetSelectionPlayerData // TypeDefIndex: 15780
{

	// Fields
	public HMGPJFPFGNN PlayerID; // 0x10
	public ulong UserId; // 0x28
	public int No; // 0x30
	public int KillCnt; // 0x34
	public int DeadCnt; // 0x38
	public int AssistCnt; // 0x3C
	public int Damage; // 0x40
	public int Level; // 0x44
	public string Name; // 0x48
	public string PoiName; // 0x50
	public bool IsDead; // 0x58
	public bool IsKnockDown; // 0x59
	public bool ExcludeKnockDown; // 0x5A
	public bool IsBounty; // 0x5B
	public bool IsAdminHunt; // 0x5C
	public readonly List<uint> BuffIDs; // 0x60

	// Properties
	public bool CanSelect { get; }

	// Methods

	// RVA: 0x1AD2C54 Offset: 0x1AD2C54 VA: 0x1AD2C54
	public bool get_CanSelect() { }

	// RVA: 0x1AD6B10 Offset: 0x1AD6B10 VA: 0x1AD6B10
	public void .ctor() { }
}
