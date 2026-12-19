// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDHGReviveTeammateController : UIBaseController // TypeDefIndex: 17028
{

	// Fields
	private UIHUDHGReviveTeammateView m_View; // 0xB0
	private bool m_IsShowDetail; // 0xB8
	private Dictionary<HMGPJFPFGNN, UIHUDHGTeammateReviveItem> m_UsedReviveItemMap; // 0xC0
	private Queue<UIHUDHGTeammateReviveItem> m_EmptyReviveItem; // 0xC8
	private Dictionary<HMGPJFPFGNN, bool> m_IsSelectedPlayerIDs; // 0xD0
	private uint m_CurOwnCoinNum; // 0xD8
	private bool m_IsTokenEnough; // 0xDC

	// Methods

	// RVA: 0x2058A0C Offset: 0x2058A0C VA: 0x2058A0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2058AB8 Offset: 0x2058AB8 VA: 0x2058AB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2058FD0 Offset: 0x2058FD0 VA: 0x2058FD0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x205913C Offset: 0x205913C VA: 0x205913C
	private void InitCoinNum() { }

	// RVA: 0x2059054 Offset: 0x2059054 VA: 0x2059054
	private void ShowDetailInfo(bool isShowDetail) { }

	// RVA: 0x205928C Offset: 0x205928C VA: 0x205928C
	private void OnShowDetailPanle() { }

	// RVA: 0x205930C Offset: 0x205930C VA: 0x205930C
	private void OnHideDetailPanle() { }

	// RVA: 0x2059370 Offset: 0x2059370 VA: 0x2059370
	private int ItemCompareWithReviveEndTime(Transform a, Transform b) { }

	// RVA: 0x2059478 Offset: 0x2059478 VA: 0x2059478
	private void OnLocalPlayerReviveCoinChange(uint coinNum) { }

	// RVA: 0x205951C Offset: 0x205951C VA: 0x205951C
	private void OnPlayerQuit(uint playerID) { }

	// RVA: 0x205984C Offset: 0x205984C VA: 0x205984C
	private void OnPlayerRevive(uint id) { }

	// RVA: 0x205992C Offset: 0x205992C VA: 0x205992C
	private void OnPlayerItemInfoChange() { }

	// RVA: 0x20599AC Offset: 0x20599AC VA: 0x20599AC
	private UIHUDHGTeammateReviveItem GetPlayerItem(HMGPJFPFGNN playerID) { }

	// RVA: 0x2059A9C Offset: 0x2059A9C VA: 0x2059A9C
	public void NewPlayerHelpInfoCome(HMGPJFPFGNN playerID, uint reviveLeftTimeMS) { }

	// RVA: 0x2059E54 Offset: 0x2059E54 VA: 0x2059E54
	private void OnItemSelect(HMGPJFPFGNN playerId, bool isSelect) { }

	// RVA: 0x2059FC0 Offset: 0x2059FC0 VA: 0x2059FC0
	private void RefreshTokenShowData() { }

	// RVA: 0x20591F4 Offset: 0x20591F4 VA: 0x20591F4
	private void SwitchConfirmState(bool isCanRevive) { }

	// RVA: 0x2059D28 Offset: 0x2059D28 VA: 0x2059D28
	private void BindPlayer(HMGPJFPFGNN playerId, uint reviveLeftTimeMS, UIHUDHGTeammateReviveItem item) { }

	// RVA: 0x20595FC Offset: 0x20595FC VA: 0x20595FC
	private void TryUnBindPlayer(HMGPJFPFGNN playerId) { }

	// RVA: 0x205A0DC Offset: 0x205A0DC VA: 0x205A0DC
	private void OnReviveConfirm() { }

	// RVA: 0x205A700 Offset: 0x205A700 VA: 0x205A700
	public void .ctor() { }

	// RVA: 0x205A860 Offset: 0x205A860 VA: 0x205A860
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x205A868 Offset: 0x205A868 VA: 0x205A868
	public void <>iFixBaseProxy_OnUIOpen() { }
}
