// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITournamentRoomController : UIRoomBaseController, IEasyList // TypeDefIndex: 23613
{

	// Fields
	private bool m_AutoShowOBListOnlyOnce; // 0x215

	// Methods

	// RVA: 0x4058354 Offset: 0x4058354 VA: 0x4058354
	public static ResourceID GetResourceID() { }

	// RVA: 0x4058400 Offset: 0x4058400 VA: 0x4058400 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4058888 Offset: 0x4058888 VA: 0x4058888 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x4058A1C Offset: 0x4058A1C VA: 0x4058A1C
	private void RefreshOwnerInfo() { }

	// RVA: 0x4058B1C Offset: 0x4058B1C VA: 0x4058B1C Slot: 87
	protected override bool IsShowInviteBtn() { }

	// RVA: 0x4058B84 Offset: 0x4058B84 VA: 0x4058B84 Slot: 88
	protected override bool IsShowOB() { }

	// RVA: 0x4058C00 Offset: 0x4058C00 VA: 0x4058C00 Slot: 89
	protected override bool IsShowToggleDisplayTypeBtn() { }

	// RVA: 0x4058C70 Offset: 0x4058C70 VA: 0x4058C70 Slot: 90
	protected override bool IsShowInfoPanelOpenBtn() { }

	// RVA: 0x4058CD0 Offset: 0x4058CD0 VA: 0x4058CD0 Slot: 91
	protected override bool IsShowLoadOut() { }

	// RVA: 0x4058D30 Offset: 0x4058D30 VA: 0x4058D30 Slot: 93
	public override bool IsFreeToStartRoom() { }

	// RVA: 0x4058DD0 Offset: 0x4058DD0 VA: 0x4058DD0 Slot: 92
	protected override EInventory.ItemSubType RoomCardType() { }

	// RVA: 0x4058E2C Offset: 0x4058E2C VA: 0x4058E2C Slot: 97
	protected override void OnBtnGameStartCallBack() { }

	// RVA: 0x4058F60 Offset: 0x4058F60 VA: 0x4058F60 Slot: 96
	protected override string GetCurrentGameStartInfo() { }

	// RVA: 0x405927C Offset: 0x405927C VA: 0x405927C Slot: 99
	protected override void OnBtnCustomize() { }

	// RVA: 0x4059410 Offset: 0x4059410 VA: 0x4059410 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4059530 Offset: 0x4059530 VA: 0x4059530 Slot: 83
	protected override List<UIRoomBaseController.RoomGameSettingData> PrepareGameSettingData() { }

	// RVA: 0x40595E0 Offset: 0x40595E0 VA: 0x40595E0 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x40596D4 Offset: 0x40596D4 VA: 0x40596D4 Slot: 82
	protected override void RefreshUIData(bool mapModeChanged) { }

	// RVA: 0x405A570 Offset: 0x405A570 VA: 0x405A570
	private void OnTournamentGotoBtnClick() { }

	// RVA: 0x405A78C Offset: 0x405A78C VA: 0x405A78C
	private void OnCopyBtnClick() { }

	// RVA: 0x405A964 Offset: 0x405A964 VA: 0x405A964
	public void .ctor() { }

	// RVA: 0x405A974 Offset: 0x405A974 VA: 0x405A974
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x405A97C Offset: 0x405A97C VA: 0x405A97C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x405A984 Offset: 0x405A984 VA: 0x405A984
	public bool <>iFixBaseProxy_IsFreeToStartRoom() { }

	// RVA: 0x405A98C Offset: 0x405A98C VA: 0x405A98C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x405A994 Offset: 0x405A994 VA: 0x405A994
	public List<UIRoomBaseController.RoomGameSettingData> <>iFixBaseProxy_PrepareGameSettingData() { }

	// RVA: 0x405A99C Offset: 0x405A99C VA: 0x405A99C
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x405A9A4 Offset: 0x405A9A4 VA: 0x405A9A4
	public void <>iFixBaseProxy_RefreshUIData(bool P0) { }
}
