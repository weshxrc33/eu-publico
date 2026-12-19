// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIWorkshopLeaderboardItemController : UIEasyListItemController // TypeDefIndex: 18972
{

	// Fields
	private UIWorkshopLeaderboardItemView m_View; // 0xC8
	private UIModelUGCDatabase m_ModelDatabase; // 0xD0
	private UIBaseProfileInfoController m_PlayerProfileInfoUI; // 0xD8
	private BaseProfileInfo m_ProfileInfo; // 0xE0
	private WidgetAutoScrollLabel[] m_ColumnLabels; // 0xE8
	private List<UIModelUGCDatabase.LeaderboardShowHeader> m_Headers; // 0xF0
	private Func<int, WorkshopDataStorageContent> m_GetAssociationContentFunc; // 0xF8
	private Func<int, DataStoragePlatformInfo> m_GetPlatformProfileFunc; // 0x100
	private EventLogger.EventTypeUGCViewMapLeaderboard m_ViewLeaderboardLog; // 0x108
	private ulong m_AccountID; // 0x110

	// Methods

	// RVA: 0x298B3D4 Offset: 0x298B3D4 VA: 0x298B3D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x298B488 Offset: 0x298B488 VA: 0x298B488 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x298B708 Offset: 0x298B708 VA: 0x298B708 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2989C04 Offset: 0x2989C04 VA: 0x2989C04
	public void SetCommonData(List<UIModelUGCDatabase.LeaderboardShowHeader> headers, Func<int, WorkshopDataStorageContent> getAssociationContentFunc, Func<int, DataStoragePlatformInfo> getPlatformProfileFunc, EventLogger.EventTypeUGCViewMapLeaderboard viewLeaderboardLog) { }

	// RVA: 0x298B890 Offset: 0x298B890 VA: 0x298B890
	private void ShowUI(WorkshopLeaderboardContent leaderboardContent, WorkshopDataStorageContent dataStorageContent, DataStoragePlatformInfo platformInfo) { }

	// RVA: 0x298BE14 Offset: 0x298BE14 VA: 0x298BE14
	private void ShowPlatformInfo(DataStoragePlatformInfo info) { }

	// RVA: 0x298C6D8 Offset: 0x298C6D8 VA: 0x298C6D8
	private void OnProfileClick() { }

	// RVA: 0x298C2B4 Offset: 0x298C2B4 VA: 0x298C2B4
	private void SetRank(uint rank) { }

	// RVA: 0x298C094 Offset: 0x298C094 VA: 0x298C094
	private void ShowColumnLabel(int index, string value) { }

	// RVA: 0x298C840 Offset: 0x298C840 VA: 0x298C840
	public void .ctor() { }

	// RVA: 0x298C848 Offset: 0x298C848 VA: 0x298C848
	public void <>iFixBaseProxy_OnUIInit() { }
}
