// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class NotificationData : GEvent, IEventContext // TypeDefIndex: 17175
{

	// Fields
	public NotifyShowDataSimple ShowData; // 0x10
	public NotifyShowDataKill KillData; // 0x18
	public NotificationType NotifyType; // 0x20
	public uint ParamUint; // 0x24
	public byte Priority; // 0x28
	public bool Skip; // 0x29
	public bool Weak; // 0x2A

	// Methods

	// RVA: 0x211495C Offset: 0x211495C VA: 0x211495C
	public void .ctor(NotificationType type) { }

	// RVA: 0x2114988 Offset: 0x2114988 VA: 0x2114988
	public void SetParamUint(uint scannerMarkExtraCoin) { }

	// RVA: 0x21149E8 Offset: 0x21149E8 VA: 0x21149E8
	public void SetData(MatchModelKillData pData, byte localTeamId) { }

	[IDTag(0)]
	// RVA: 0x2114B24 Offset: 0x2114B24 VA: 0x2114B24
	public void SetKillData(bool isHeadShot, HMGPJFPFGNN victimPlayerID, HMGPJFPFGNN killerID, int killStack, uint scannerMarkAddCoin, NotificationKillType type, int weaponDataID = 0) { }

	// RVA: 0x2114C9C Offset: 0x2114C9C VA: 0x2114C9C
	public NotifyShowDataKill SetBossDead(NotificationKillType boosDead) { }

	[IDTag(1)]
	// RVA: 0x2114D70 Offset: 0x2114D70 VA: 0x2114D70
	public void SetKillData(int weaponID, uint scannerMarkAddCoin, NotificationKillType metropolisKill) { }

	// RVA: 0x2114EF8 Offset: 0x2114EF8 VA: 0x2114EF8
	public void SetAssistKnockDown() { }
}
