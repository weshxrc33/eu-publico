// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisPlayerInfoController : UIBaseController // TypeDefIndex: 17983
{

	// Fields
	private UIHudMetropolisPlayerInfoView m_View; // 0xB0
	private FUIMetropolisPlayerDetailData m_DetailInfo; // 0xB8
	private List<UIHudMetropolisFactionStar> m_StarList; // 0xC0
	private List<UIHudMetropolisFactionStar> m_DetailStarList; // 0xC8
	private bool m_IsShowDetail; // 0xD0

	// Methods

	// RVA: 0x253D208 Offset: 0x253D208 VA: 0x253D208
	public static ResourceID GetResourceID() { }

	// RVA: 0x253D2B4 Offset: 0x253D2B4 VA: 0x253D2B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x253DBF0 Offset: 0x253DBF0 VA: 0x253DBF0
	private void OnPressDetailInfo(GameObject go, bool value) { }

	// RVA: 0x253E20C Offset: 0x253E20C VA: 0x253E20C
	private void OnClickSwitchFactionBtn() { }

	// RVA: 0x253E380 Offset: 0x253E380 VA: 0x253E380
	private void OnAddLocalPlayer() { }

	// RVA: 0x253EF00 Offset: 0x253EF00 VA: 0x253EF00
	private void OnJoinMatchFinished() { }

	// RVA: 0x253EF64 Offset: 0x253EF64 VA: 0x253EF64
	private void OnShowChangeFaction(int value) { }

	// RVA: 0x253EFE4 Offset: 0x253EFE4 VA: 0x253EFE4
	private void OnScoreChanged(PlayerScoreChangedContext ctx) { }

	// RVA: 0x253F05C Offset: 0x253F05C VA: 0x253F05C
	private void OnCurCoinChanged(int data) { }

	// RVA: 0x253F0D0 Offset: 0x253F0D0 VA: 0x253F0D0
	private void OnMetroArrestChanged(int value, int value1) { }

	// RVA: 0x253F158 Offset: 0x253F158 VA: 0x253F158
	private void OnKillCountChanged(uint playerID, int value) { }

	// RVA: 0x253F1E0 Offset: 0x253F1E0 VA: 0x253F1E0
	protected void OnHypeLevelChange(uint playerId) { }

	// RVA: 0x253E404 Offset: 0x253E404 VA: 0x253E404
	private void RefreshFactionInfo() { }

	// RVA: 0x253E854 Offset: 0x253E854 VA: 0x253E854
	private void RefreshLevelInfo() { }

	// RVA: 0x253EC70 Offset: 0x253EC70 VA: 0x253EC70
	private void RefreshDetailInfo() { }

	// RVA: 0x253DCB4 Offset: 0x253DCB4 VA: 0x253DCB4
	private void UpdateDetailInfo() { }

	// RVA: 0x253F550 Offset: 0x253F550 VA: 0x253F550
	public void .ctor() { }

	// RVA: 0x253F664 Offset: 0x253F664 VA: 0x253F664
	public void <>iFixBaseProxy_OnUIInit() { }
}
