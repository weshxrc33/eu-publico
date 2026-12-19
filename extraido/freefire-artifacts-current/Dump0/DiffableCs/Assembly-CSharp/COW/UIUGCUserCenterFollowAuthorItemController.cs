// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCUserCenterFollowAuthorItemController : UIEasyListItemController // TypeDefIndex: 18954
{

	// Fields
	private const string CreatorUpdateHourLocKey = "T_54_SQF_WS_CREATOR_UPDATE_HOUR";
	private const string CreatorUpdateDayLocKey = "T_54_SQF_WS_CREATOR_UPDATE_DAY";
	private const string CreatorWorkCountLocKey = "T_54_SQF_WS_CRAFTLAND_MAP_COUNT";
	private UIUGCUserCenterFollowAuthorItemView m_View; // 0xC8
	public Action<UIButton> OnClickSetAction; // 0xD0
	public Action<int> OnClickSelectAction; // 0xD8
	private UIUGCUserCenterFollowAuthorItemData m_ItemData; // 0xE0

	// Methods

	// RVA: 0x29721DC Offset: 0x29721DC VA: 0x29721DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2972290 Offset: 0x2972290 VA: 0x2972290 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2972578 Offset: 0x2972578 VA: 0x2972578 Slot: 56
	public override void SetViewData(object viewData, int data_index) { }

	// RVA: 0x2972A24 Offset: 0x2972A24 VA: 0x2972A24
	private string FormatLatestUpdateInfo(long latestUpdateAt, uint mapCount) { }

	// RVA: 0x2972EFC Offset: 0x2972EFC VA: 0x2972EFC Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2972F90 Offset: 0x2972F90 VA: 0x2972F90 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2972DB8 Offset: 0x2972DB8 VA: 0x2972DB8
	private void RefreshSetBtnVisible() { }

	// RVA: 0x2972FFC Offset: 0x2972FFC VA: 0x2972FFC
	private void OnClickSetBtn() { }

	// RVA: 0x2973084 Offset: 0x2973084 VA: 0x2973084
	private void OnClickHaedBtn() { }

	// RVA: 0x29731B8 Offset: 0x29731B8 VA: 0x29731B8
	public void .ctor() { }

	// RVA: 0x29731C0 Offset: 0x29731C0 VA: 0x29731C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29731C8 Offset: 0x29731C8 VA: 0x29731C8
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x29731D0 Offset: 0x29731D0 VA: 0x29731D0
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18953
{

	// Fields
	public static readonly UIUGCUserCenterFollowAuthorItemController.<>c <>9; // 0x0
	public static Comparison<CreatorLevelInfo> <>9__9_0; // 0x8

	// Methods

	// RVA: 0x29731D8 Offset: 0x29731D8 VA: 0x29731D8
	private static void .cctor() { }

	// RVA: 0x297323C Offset: 0x297323C VA: 0x297323C
	public void .ctor() { }

	// RVA: 0x2973244 Offset: 0x2973244 VA: 0x2973244
	internal int <SetViewData>b__9_0(CreatorLevelInfo a, CreatorLevelInfo b) { }
}
