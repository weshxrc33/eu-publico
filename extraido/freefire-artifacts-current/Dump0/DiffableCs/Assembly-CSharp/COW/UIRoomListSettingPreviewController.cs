// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRoomListSettingPreviewController : UIPopupWindowController // TypeDefIndex: 23322
{

	// Fields
	private UIRoomListSettingPreviewView m_View; // 0xF0
	private RoomBasicInfo m_RoomInfo; // 0xF8
	private UIModelCustomRoom m_ModelRoom; // 0x100
	private List<UIRoomListSettingPreviewItemController> m_SettingItemList; // 0x108
	private readonly List<UIRoomRuleTagPreviewItemController> m_TagItems; // 0x110
	private RoomRuleTagScroller m_TagScroller; // 0x118
	private bool m_CanJoin; // 0x120
	private bool m_CanOBJoin; // 0x121

	// Properties
	public ulong RoomId { get; }

	// Methods

	// RVA: 0x3F165A8 Offset: 0x3F165A8 VA: 0x3F165A8
	public ulong get_RoomId() { }

	// RVA: 0x3F1B998 Offset: 0x3F1B998 VA: 0x3F1B998
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F1BA4C Offset: 0x3F1BA4C VA: 0x3F1BA4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F12DA0 Offset: 0x3F12DA0 VA: 0x3F12DA0
	public void SetViewData(RoomBasicInfo roomInfo) { }

	// RVA: 0x3F1C1F4 Offset: 0x3F1C1F4 VA: 0x3F1C1F4
	private void RefreshRuleDetails(RoomPreviewSettings preview) { }

	// RVA: 0x3F12D00 Offset: 0x3F12D00 VA: 0x3F12D00
	public void UpdatePanelDepth(int depth) { }

	// RVA: 0x3F1BDBC Offset: 0x3F1BDBC VA: 0x3F1BDBC
	private void RefreshJoinStatus() { }

	// RVA: 0x3F1C658 Offset: 0x3F1C658 VA: 0x3F1C658
	private void RefreshRoomDataToggles(List<UIRoomBaseController.RoomGameSettingData> gameSettingDataList) { }

	// RVA: 0x3F1CCC0 Offset: 0x3F1CCC0 VA: 0x3F1CCC0
	private Transform GetSettingSectionTable(UIModelCustomRoom.ECustomRoomGameSetting setting) { }

	// RVA: 0x3F1CDE4 Offset: 0x3F1CDE4 VA: 0x3F1CDE4
	private void RepositionSettingSections() { }

	// RVA: 0x3F1D4FC Offset: 0x3F1D4FC VA: 0x3F1D4FC
	private void OnCloseBtnClick() { }

	// RVA: 0x3F1D570 Offset: 0x3F1D570 VA: 0x3F1D570
	private void OnOBJoinRoomClick() { }

	// RVA: 0x3F1D654 Offset: 0x3F1D654 VA: 0x3F1D654
	private void OnPlayJoinRoomClick() { }

	// RVA: 0x3F1D738 Offset: 0x3F1D738 VA: 0x3F1D738
	public void .ctor() { }

	// RVA: 0x3F1D818 Offset: 0x3F1D818 VA: 0x3F1D818
	public void <>iFixBaseProxy_OnUIInit() { }
}
