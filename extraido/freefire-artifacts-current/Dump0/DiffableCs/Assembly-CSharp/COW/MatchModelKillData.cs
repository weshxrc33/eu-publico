// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class MatchModelKillData // TypeDefIndex: 24907
{

	// Fields
	public HMGPJFPFGNN killerId; // 0x10
	public HMGPJFPFGNN beKilledID; // 0x28
	public string weaponName; // 0x40
	public uint hitBodyPart; // 0x48
	public uint skinID; // 0x4C
	public int weaponDataID; // 0x50
	public int killStacks; // 0x54
	public uint flags; // 0x58
	public int killerScore; // 0x5C
	public int killerTeamScore; // 0x60
	public int killerHypeLvl; // 0x64
	public uint scannerMarkExtraCoin; // 0x68
	public EUIHudKillNotification hudKillNotificationType; // 0x6C
	public bool isCounterAttack; // 0x70
	public bool isaAceTeam; // 0x71
	public byte kingKillType; // 0x72
	public ESPKillOperateNoti operate; // 0x74
	public bool quitGame; // 0x78
	public int FactionId; // 0x7C
	public int KnockdownCount; // 0x80
	public uint loadoutReinforceToken; // 0x84

	// Methods

	// RVA: 0x454F6C8 Offset: 0x454F6C8 VA: 0x454F6C8
	public void .ctor() { }

	// RVA: 0x454F6D0 Offset: 0x454F6D0 VA: 0x454F6D0
	public void .ctor(MatchModelKillData pData) { }

	// RVA: 0x454F778 Offset: 0x454F778 VA: 0x454F778
	public void Reset() { }

	// RVA: 0x454F888 Offset: 0x454F888 VA: 0x454F888
	public void SetKillOccurs(Player killer, Player beKilled, string weaponName, uint hitBodyPart, uint skinID, int weaponDataID, int killStacks, bool quitGame = false, uint flags = 0, int killerScore = 0, int killerTeamScore = 0, int killerHypeLvl = 0, uint scannerMarkExtraCoin = 0, EUIHudKillNotification hudKillNotificationType = 0, bool isCounterAttack = false, bool isaAceTeam = false, byte kingKillType = 0, uint loadoutReinforceToken = 0) { }

	// RVA: 0x454FB04 Offset: 0x454FB04 VA: 0x454FB04
	public void SetTargetPlayerKillOccurs(uint hitBodyPart, int killStacks, uint flags, ESPKillOperateNoti operate, int weaponDataID, uint scannerMarkExtraCoin, HMGPJFPFGNN beKilledID, HMGPJFPFGNN KilledID, EUIHudKillNotification hudKillNotificationType, byte kingKillType, uint skinID = 0, uint loadoutReinforceToken = 0) { }

	// RVA: 0x454FC74 Offset: 0x454FC74 VA: 0x454FC74
	public void SetKnockOtherDown(ESPKillOperateNoti operate, bool isCounterAttack, uint killerID, uint gainCoins, int knockedDownCount, uint SkinID, bool isHeadShot = false, int weaponDataID = 0) { }
}
