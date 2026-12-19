// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudReinforcedAnviTeammatePrimarySlotController : UIBaseController // TypeDefIndex: 17400
{

	// Fields
	private UIHudReinforcedAnviTeammatePrimarySlotView m_View; // 0xB0
	private HMGPJFPFGNN m_PlayerID; // 0xB8
	private int m_TeamIndex; // 0xD0
	private UIHudReinforcedAnviWeaponInfoController m_WeaponSlot1; // 0xD8
	private UIHudReinforcedAnviWeaponInfoController m_WeaponSlot2; // 0xE0

	// Methods

	// RVA: 0x223AFE8 Offset: 0x223AFE8 VA: 0x223AFE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x223B09C Offset: 0x223B09C VA: 0x223B09C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x223A490 Offset: 0x223A490 VA: 0x223A490
	public void BindPlayerInfo(HMGPJFPFGNN playerID, int teamIndex, string nickName) { }

	// RVA: 0x223AF88 Offset: 0x223AF88 VA: 0x223AF88
	public int GetTeamIndex() { }

	// RVA: 0x223B2CC Offset: 0x223B2CC VA: 0x223B2CC
	private void InitPlayerPrimarySlotInfo() { }

	// RVA: 0x223A6FC Offset: 0x223A6FC VA: 0x223A6FC
	public void ForceRefreshUI() { }

	// RVA: 0x223B884 Offset: 0x223B884 VA: 0x223B884
	private void OnWeaponChanged(uint playerID) { }

	// RVA: 0x223BDB8 Offset: 0x223BDB8 VA: 0x223BDB8
	private void OnWeaponAttachmentChanged(uint playerID) { }

	// RVA: 0x223C1F0 Offset: 0x223C1F0 VA: 0x223C1F0
	public void .ctor() { }

	// RVA: 0x223C278 Offset: 0x223C278 VA: 0x223C278
	public void <>iFixBaseProxy_OnUIInit() { }
}
