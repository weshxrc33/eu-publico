// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudRoomOBNameController : UIBaseController // TypeDefIndex: 21952
{

	// Fields
	private UIHudRoomOBNameView m_View; // 0xB0
	private HMGPJFPFGNN m_BindPlayerID; // 0xB8
	private Player m_Player; // 0xD0
	private Camera m_GameCamera; // 0xD8

	// Methods

	// RVA: 0x3897A54 Offset: 0x3897A54 VA: 0x3897A54
	public static ResourceID GetResourceID() { }

	// RVA: 0x3897B08 Offset: 0x3897B08 VA: 0x3897B08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3897CA4 Offset: 0x3897CA4 VA: 0x3897CA4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3897F44 Offset: 0x3897F44 VA: 0x3897F44 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3897FA8 Offset: 0x3897FA8 VA: 0x3897FA8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x389806C Offset: 0x389806C VA: 0x389806C
	public void UnbindPlayer() { }

	// RVA: 0x38981A8 Offset: 0x38981A8 VA: 0x38981A8
	public void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x3898924 Offset: 0x3898924 VA: 0x3898924
	private void ApplyRoomOBTeamBgColors(byte scTeamId) { }

	// RVA: 0x3898448 Offset: 0x3898448 VA: 0x3898448
	private void ApplyBindData(PlayerData bindData) { }

	// RVA: 0x389855C Offset: 0x389855C VA: 0x389855C
	private void ApplyFromPlayer(Player p) { }

	// RVA: 0x3898A34 Offset: 0x3898A34 VA: 0x3898A34
	private void SyncHpFromPlayer(Player p) { }

	// RVA: 0x3898BE4 Offset: 0x3898BE4 VA: 0x3898BE4
	private void OnBoundPlayerHpChanged(GEvent data) { }

	// RVA: 0x3898E04 Offset: 0x3898E04 VA: 0x3898E04
	private void OnBoundPlayerMaxHpChanged(LocalPlayerMaxhpChangedContext ctx) { }

	// RVA: 0x3898FE4 Offset: 0x3898FE4 VA: 0x3898FE4
	private void OnBoundPlayerKnockdownStateChanged(uint playerID) { }

	// RVA: 0x38991C0 Offset: 0x38991C0 VA: 0x38991C0
	private void LateUpdate() { }

	// RVA: 0x3898850 Offset: 0x3898850 VA: 0x3898850
	private void OnRoomOBIsCamTypeFree(bool isFree) { }

	// RVA: 0x3899708 Offset: 0x3899708 VA: 0x3899708
	private void OnRoomOBToggleNameplate() { }

	// RVA: 0x389980C Offset: 0x389980C VA: 0x389980C
	private static Vector3 GetObserverReferencePosition() { }

	// RVA: 0x3899600 Offset: 0x3899600 VA: 0x3899600
	private bool IsBindPlayerWithinRoomOBNearbyRange() { }

	// RVA: 0x389999C Offset: 0x389999C VA: 0x389999C
	public void .ctor() { }

	// RVA: 0x3899A54 Offset: 0x3899A54 VA: 0x3899A54
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3899A5C Offset: 0x3899A5C VA: 0x3899A5C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3899A64 Offset: 0x3899A64 VA: 0x3899A64
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3899A6C Offset: 0x3899A6C VA: 0x3899A6C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
