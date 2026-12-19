// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWereWolvesCustomRoomController : UIRoomBaseController // TypeDefIndex: 24043
{

	// Fields
	private Dictionary<uint, uint> m_CurRoomParamMap; // 0x218

	// Methods

	// RVA: 0x424D9E4 Offset: 0x424D9E4 VA: 0x424D9E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x424DA90 Offset: 0x424DA90 VA: 0x424DA90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x424DBC8 Offset: 0x424DBC8 VA: 0x424DBC8 Slot: 87
	protected override bool IsShowInviteBtn() { }

	// RVA: 0x424DC20 Offset: 0x424DC20 VA: 0x424DC20 Slot: 88
	protected override bool IsShowOB() { }

	// RVA: 0x424DC7C Offset: 0x424DC7C VA: 0x424DC7C Slot: 89
	protected override bool IsShowToggleDisplayTypeBtn() { }

	// RVA: 0x424DCD4 Offset: 0x424DCD4 VA: 0x424DCD4 Slot: 90
	protected override bool IsShowInfoPanelOpenBtn() { }

	// RVA: 0x424DD2C Offset: 0x424DD2C VA: 0x424DD2C Slot: 91
	protected override bool IsShowLoadOut() { }

	// RVA: 0x424DD80 Offset: 0x424DD80 VA: 0x424DD80 Slot: 92
	protected override EInventory.ItemSubType RoomCardType() { }

	// RVA: 0x424DDE0 Offset: 0x424DDE0 VA: 0x424DDE0 Slot: 82
	protected override void RefreshUIData(bool mapModeChanged) { }

	// RVA: 0x424E114 Offset: 0x424E114 VA: 0x424E114 Slot: 83
	protected override List<UIRoomBaseController.RoomGameSettingData> PrepareGameSettingData() { }

	// RVA: 0x424EB28 Offset: 0x424EB28 VA: 0x424EB28 Slot: 97
	protected override void OnBtnGameStartCallBack() { }

	// RVA: 0x424EBA8 Offset: 0x424EBA8 VA: 0x424EBA8 Slot: 96
	protected override string GetCurrentGameStartInfo() { }

	// RVA: 0x424EE14 Offset: 0x424EE14 VA: 0x424EE14 Slot: 99
	protected override void OnBtnCustomize() { }

	// RVA: 0x424EF2C Offset: 0x424EF2C VA: 0x424EF2C
	public void .ctor() { }

	// RVA: 0x424EF34 Offset: 0x424EF34 VA: 0x424EF34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x424EF3C Offset: 0x424EF3C VA: 0x424EF3C
	public void <>iFixBaseProxy_RefreshUIData(bool P0) { }

	// RVA: 0x424EF44 Offset: 0x424EF44 VA: 0x424EF44
	public List<UIRoomBaseController.RoomGameSettingData> <>iFixBaseProxy_PrepareGameSettingData() { }
}
