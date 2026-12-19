// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWorkshopLeaderboardV2Controller : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 23918
{

	// Fields
	private UIWorkshopLeaderboardV2View m_View; // 0xB0
	private UIModelUGCDatabase m_ModelDatabase; // 0xB8
	private List<WidgetAutoScrollLabel> m_HeaderLabels; // 0xC0
	private UIWorkshopLeaderboardItemController m_SelfItemCtrl; // 0xC8
	private UIModelUGCDatabase.LeaderboardShowMetaData m_LeaderboardMetaData; // 0xD0
	private WorkshopLeaderboard m_CurrentLeaderboard; // 0xD8
	private WorkshopDataStorage m_CurrentAssociationStorage; // 0xE0
	private EventLogger.EventTypeUGCViewMapLeaderboard m_ViewLeaderboardLog; // 0xE8
	private Vector4 m_ScrollViewInitClipRegion; // 0xF0
	private string m_CurrentWorkshopCode; // 0x100
	private string m_CurrentLeaderboardName; // 0x108
	private string m_CurrentDataStorageName; // 0x110
	private float m_LastRefreshTimeMs; // 0x118
	private bool m_LeaderboardPrepared; // 0x11C
	private bool m_AssociationStoragePrepared; // 0x11D
	private bool m_PlatformProfilePrepared; // 0x11E
	private bool m_SelfDataPrepared; // 0x11F
	private uint m_PlatformProfileRequestID; // 0x120
	private uint m_DataStorageRequestID; // 0x124
	private Coroutine m_RefreshCountdownCor; // 0x128

	// Methods

	// RVA: 0x41D5EC0 Offset: 0x41D5EC0 VA: 0x41D5EC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x41D5F74 Offset: 0x41D5F74 VA: 0x41D5F74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41D64D0 Offset: 0x41D64D0 VA: 0x41D64D0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x41D65A8 Offset: 0x41D65A8 VA: 0x41D65A8
	public void SetViewData(string workshopCode, List<string> leaderboardNames, int index = 0) { }

	// RVA: 0x41D697C Offset: 0x41D697C VA: 0x41D697C
	private void UpdateTitle(string title) { }

	// RVA: 0x41D738C Offset: 0x41D738C VA: 0x41D738C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x41D76FC Offset: 0x41D76FC VA: 0x41D76FC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x41D7788 Offset: 0x41D7788 VA: 0x41D7788 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x41D7990 Offset: 0x41D7990 VA: 0x41D7990 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x41D7A00 Offset: 0x41D7A00 VA: 0x41D7A00
	private bool IsAllReady() { }

	// RVA: 0x41D6D70 Offset: 0x41D6D70 VA: 0x41D6D70
	private void OnGetWorkshopLeaderboard(WorkshopLeaderboard leaderboard) { }

	// RVA: 0x41D6A78 Offset: 0x41D6A78 VA: 0x41D6A78
	private void RefreshUI() { }

	// RVA: 0x41D7AD4 Offset: 0x41D7AD4 VA: 0x41D7AD4
	private void ShowClearTime(WorkshopLeaderboard leaderboard) { }

	// RVA: 0x41D856C Offset: 0x41D856C VA: 0x41D856C
	private void UpdateResetTime(string text) { }

	// RVA: 0x41D7D4C Offset: 0x41D7D4C VA: 0x41D7D4C
	private void ShowHeader() { }

	// RVA: 0x41D8100 Offset: 0x41D8100 VA: 0x41D8100
	private void ShowSelfItem() { }

	// RVA: 0x41D68C8 Offset: 0x41D68C8 VA: 0x41D68C8
	private void RestartRefreshCountdown() { }

	// RVA: 0x41D63DC Offset: 0x41D63DC VA: 0x41D63DC
	private void SetRefreshButtonWaiting(bool waiting) { }

	[IteratorStateMachine]
	// RVA: 0x41D8670 Offset: 0x41D8670 VA: 0x41D8670
	private IEnumerator RefreshCountdownRoutine() { }

	// RVA: 0x41D8744 Offset: 0x41D8744 VA: 0x41D8744
	private void OnRefreshBtnClick() { }

	// RVA: 0x41D88B4 Offset: 0x41D88B4 VA: 0x41D88B4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x41D893C Offset: 0x41D893C VA: 0x41D893C
	private WorkshopDataStorageContent <OpenItemController>b__27_0(int index) { }

	[CompilerGenerated]
	// RVA: 0x41D89D4 Offset: 0x41D89D4 VA: 0x41D89D4
	private DataStoragePlatformInfo <OpenItemController>b__27_1(int index) { }

	// RVA: 0x41D8AA8 Offset: 0x41D8AA8 VA: 0x41D8AA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41D8AB0 Offset: 0x41D8AB0 VA: 0x41D8AB0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 23916
{

	// Fields
	public UIWorkshopLeaderboardV2Controller <>4__this; // 0x10
	public ulong localUserId; // 0x18

	// Methods

	// RVA: 0x41D8668 Offset: 0x41D8668 VA: 0x41D8668
	public void .ctor() { }

	// RVA: 0x41D8AB8 Offset: 0x41D8AB8 VA: 0x41D8AB8
	internal WorkshopDataStorageContent <ShowSelfItem>b__0(int index) { }

	// RVA: 0x41D8BA0 Offset: 0x41D8BA0 VA: 0x41D8BA0
	internal DataStoragePlatformInfo <ShowSelfItem>b__1(int index) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshCountdownRoutine>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23917
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWorkshopLeaderboardV2Controller <>4__this; // 0x20
	private int <remainTimeS>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x41D8718 Offset: 0x41D8718 VA: 0x41D8718
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x41D8BD0 Offset: 0x41D8BD0 VA: 0x41D8BD0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x41D8BD4 Offset: 0x41D8BD4 VA: 0x41D8BD4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x41D8F94 Offset: 0x41D8F94 VA: 0x41D8F94 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x41D8F9C Offset: 0x41D8F9C VA: 0x41D8F9C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x41D8FDC Offset: 0x41D8FDC VA: 0x41D8FDC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
