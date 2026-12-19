// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class NotifyShowDataKill // TypeDefIndex: 17174
{

	// Fields
	public NotificationKillType KillType; // 0x10
	public HMGPJFPFGNN KillerID; // 0x18
	public HMGPJFPFGNN BeKilledID; // 0x30
	public bool IsHeadShot; // 0x48
	public int WeaponDataID; // 0x4C
	public string UGCKillIcon; // 0x50
	public uint SkinID; // 0x58
	public int KillStacks; // 0x5C
	public uint Flags; // 0x60
	public uint ScannerMarkAddCoin; // 0x64
	public EUIHudKillNotification hudKillNotificationType; // 0x68
	public byte kingKillType; // 0x6C
	public int FactionId; // 0x70
	public bool BossDetailShow; // 0x74
	public byte EscortRuinPart; // 0x75
	public string NickName; // 0x78
	public int LocalTeamId; // 0x80
	public bool isCounterAttack; // 0x84
	public ESPKillOperateNoti Operate; // 0x88
	public int KnockdownCount; // 0x8C
	public uint LoadoutReinforceToken; // 0x90

	// Methods

	// RVA: 0x21141C0 Offset: 0x21141C0 VA: 0x21141C0
	public void SetKillData(bool isHeadShot, HMGPJFPFGNN victimPlayerID, HMGPJFPFGNN killerID, int killStack, uint scannerMarkAddCoin, NotificationKillType type, int weaponDataID = 0) { }

	// RVA: 0x21142FC Offset: 0x21142FC VA: 0x21142FC
	private static string GetUGCKillIcon(HMGPJFPFGNN killerID, int weaponDataID) { }

	// RVA: 0x2114690 Offset: 0x2114690 VA: 0x2114690
	public void SetData(MatchModelKillData pData, int id) { }

	// RVA: 0x2114718 Offset: 0x2114718 VA: 0x2114718
	private void CopyFrom(MatchModelKillData pData) { }

	// RVA: 0x211482C Offset: 0x211482C VA: 0x211482C
	public void Reset() { }

	// RVA: 0x2114954 Offset: 0x2114954 VA: 0x2114954
	public void .ctor() { }
}
