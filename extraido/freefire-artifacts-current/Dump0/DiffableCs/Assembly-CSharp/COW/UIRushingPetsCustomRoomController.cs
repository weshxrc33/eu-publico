// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIRushingPetsCustomRoomController : UIRoomBaseController // TypeDefIndex: 18499
{

	// Fields
	private Dictionary<uint, uint> m_CurRoomParamMap; // 0x218
	protected Dictionary<string, CSVBaseData> m_CsvDataMap; // 0x220

	// Methods

	// RVA: 0x27C0DB0 Offset: 0x27C0DB0 VA: 0x27C0DB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x27C0E5C Offset: 0x27C0E5C VA: 0x27C0E5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27C11F4 Offset: 0x27C11F4 VA: 0x27C11F4 Slot: 96
	protected override string GetCurrentGameStartInfo() { }

	// RVA: 0x27C1460 Offset: 0x27C1460 VA: 0x27C1460 Slot: 90
	protected override bool IsShowInfoPanelOpenBtn() { }

	// RVA: 0x27C14C0 Offset: 0x27C14C0 VA: 0x27C14C0 Slot: 87
	protected override bool IsShowInviteBtn() { }

	// RVA: 0x27C1520 Offset: 0x27C1520 VA: 0x27C1520 Slot: 91
	protected override bool IsShowLoadOut() { }

	// RVA: 0x27C157C Offset: 0x27C157C VA: 0x27C157C Slot: 88
	protected override bool IsShowOB() { }

	// RVA: 0x27C15D8 Offset: 0x27C15D8 VA: 0x27C15D8 Slot: 89
	protected override bool IsShowToggleDisplayTypeBtn() { }

	// RVA: 0x27C1634 Offset: 0x27C1634 VA: 0x27C1634 Slot: 99
	protected override void OnBtnCustomize() { }

	// RVA: 0x27C174C Offset: 0x27C174C VA: 0x27C174C Slot: 97
	protected override void OnBtnGameStartCallBack() { }

	// RVA: 0x27C17CC Offset: 0x27C17CC VA: 0x27C17CC Slot: 92
	protected override EInventory.ItemSubType RoomCardType() { }

	// RVA: 0x27C182C Offset: 0x27C182C VA: 0x27C182C Slot: 82
	protected override void RefreshUIData(bool mapModeChanged) { }

	// RVA: 0x27C1918 Offset: 0x27C1918 VA: 0x27C1918 Slot: 83
	protected override List<UIRoomBaseController.RoomGameSettingData> PrepareGameSettingData() { }

	// RVA: 0x27C1E68 Offset: 0x27C1E68 VA: 0x27C1E68
	protected RushingPetsRoomSettingData GetSettingDataByType(FLGLBEFKAIG settingType) { }

	// RVA: 0x27C1FA0 Offset: 0x27C1FA0 VA: 0x27C1FA0
	public void .ctor() { }

	// RVA: 0x27C1FA8 Offset: 0x27C1FA8 VA: 0x27C1FA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27C1FB0 Offset: 0x27C1FB0 VA: 0x27C1FB0
	public void <>iFixBaseProxy_RefreshUIData(bool P0) { }

	// RVA: 0x27C1FB8 Offset: 0x27C1FB8 VA: 0x27C1FB8
	public List<UIRoomBaseController.RoomGameSettingData> <>iFixBaseProxy_PrepareGameSettingData() { }
}
