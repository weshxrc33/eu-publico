// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCUserCenterHistoryPlayedController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18959
{

	// Fields
	private UIModelSceneEdit m_ModelSceneEdit; // 0xB0
	private UIUGCUserCenterHistoryPlayedView m_View; // 0xB8
	private List<WorkshopLatestInfo> m_WorkshopLatestInfoList; // 0xC0
	private List<UIUGCUnifiedMapSlot1Controller> m_CachedHistoryItemList; // 0xC8

	// Methods

	// RVA: 0x2976C68 Offset: 0x2976C68 VA: 0x2976C68
	public static ResourceID GetResourceID() { }

	// RVA: 0x2976D1C Offset: 0x2976D1C VA: 0x2976D1C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29771C8 Offset: 0x29771C8 VA: 0x29771C8
	private void OnEmptyLableBtnClick() { }

	// RVA: 0x2976FE8 Offset: 0x2976FE8 VA: 0x2976FE8
	private void RefreshData() { }

	// RVA: 0x29772C4 Offset: 0x29772C4 VA: 0x29772C4
	private void RefreshUIGrid() { }

	// RVA: 0x297767C Offset: 0x297767C VA: 0x297767C
	private void SetMapSlotEventLog() { }

	// RVA: 0x29777EC Offset: 0x29777EC VA: 0x29777EC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2977878 Offset: 0x2977878 VA: 0x2977878 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2977944 Offset: 0x2977944 VA: 0x2977944
	public void .ctor() { }

	// RVA: 0x2977A50 Offset: 0x2977A50 VA: 0x2977A50
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18958
{

	// Fields
	public static readonly UIUGCUserCenterHistoryPlayedController.<>c <>9; // 0x0
	public static Comparison<WorkshopLatestInfo> <>9__7_0; // 0x8

	// Methods

	// RVA: 0x2977A58 Offset: 0x2977A58 VA: 0x2977A58
	private static void .cctor() { }

	// RVA: 0x2977ABC Offset: 0x2977ABC VA: 0x2977ABC
	public void .ctor() { }

	// RVA: 0x2977AC4 Offset: 0x2977AC4 VA: 0x2977AC4
	internal int <RefreshData>b__7_0(WorkshopLatestInfo a, WorkshopLatestInfo b) { }
}
