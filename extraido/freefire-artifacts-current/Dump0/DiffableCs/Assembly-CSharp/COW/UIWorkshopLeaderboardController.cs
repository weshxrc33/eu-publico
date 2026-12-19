// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIWorkshopLeaderboardController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 18971
{

	// Fields
	private UIWorkshopLeaderboardView m_View; // 0xF0
	private UIModelUGCDatabase m_ModelDatabase; // 0xF8
	private List<WidgetAutoScrollLabel> m_HeaderLabels; // 0x100
	private UIWorkshopLeaderboardItemController m_SelfItemCtrl; // 0x108
	private UIModelUGCDatabase.LeaderboardShowMetaData m_LeaderboardMetaData; // 0x110
	private WorkshopLeaderboard m_CurrentLeaderboard; // 0x118
	private WorkshopDataStorage m_CurrentAssociationStorage; // 0x120
	private EventLogger.EventTypeUGCViewMapLeaderboard m_ViewLeaderboardLog; // 0x128
	private Vector4 m_ScrollViewInitClipRegion; // 0x130
	private string m_CurrentWorkshopCode; // 0x140
	private string m_CurrentLeaderboardName; // 0x148
	private string m_CurrentDataStorageName; // 0x150
	private float m_LastRefreshTimeMs; // 0x158
	private bool m_LeaderboardPrepared; // 0x15C
	private bool m_AssociationStoragePrepared; // 0x15D
	private bool m_PlatformProfilePrepared; // 0x15E
	private bool m_SelfDataPrepared; // 0x15F
	private uint m_PlatformProfileRequestID; // 0x160
	private uint m_DataStorageRequestID; // 0x164

	// Methods

	// RVA: 0x29886AC Offset: 0x29886AC VA: 0x29886AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2988760 Offset: 0x2988760 VA: 0x2988760 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2988BBC Offset: 0x2988BBC VA: 0x2988BBC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2988C94 Offset: 0x2988C94 VA: 0x2988C94 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x29875F0 Offset: 0x29875F0 VA: 0x29875F0
	public void SetViewData(string workshopCode, List<string> leaderboardNames, int index = 0) { }

	// RVA: 0x2989604 Offset: 0x2989604 VA: 0x2989604 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2989974 Offset: 0x2989974 VA: 0x2989974 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2989A00 Offset: 0x2989A00 VA: 0x2989A00 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2989D70 Offset: 0x2989D70 VA: 0x2989D70 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2989DE0 Offset: 0x2989DE0 VA: 0x2989DE0
	private bool IsAllReady() { }

	// RVA: 0x2988FFC Offset: 0x2988FFC VA: 0x2988FFC
	private void OnGetWorkshopLeaderboard(WorkshopLeaderboard leaderboard) { }

	// RVA: 0x2988CF4 Offset: 0x2988CF4 VA: 0x2988CF4
	private void RefreshUI() { }

	// RVA: 0x2989EBC Offset: 0x2989EBC VA: 0x2989EBC
	private void ShowClearTime(WorkshopLeaderboard leaderboard) { }

	// RVA: 0x298A150 Offset: 0x298A150 VA: 0x298A150
	private void ShowHeader() { }

	// RVA: 0x298A50C Offset: 0x298A50C VA: 0x298A50C
	private void ShowSelfItem() { }

	[IteratorStateMachine]
	// RVA: 0x298A990 Offset: 0x298A990 VA: 0x298A990
	private IEnumerator RefreshCountdownRoutine() { }

	// RVA: 0x298AA6C Offset: 0x298AA6C VA: 0x298AA6C
	private void OnRefreshBtnClick() { }

	// RVA: 0x298ABEC Offset: 0x298ABEC VA: 0x298ABEC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x298ABF4 Offset: 0x298ABF4 VA: 0x298ABF4
	private WorkshopDataStorageContent <OpenItemController>b__26_0(int index) { }

	[CompilerGenerated]
	// RVA: 0x298AC8C Offset: 0x298AC8C VA: 0x298AC8C
	private DataStoragePlatformInfo <OpenItemController>b__26_1(int index) { }

	// RVA: 0x298AD60 Offset: 0x298AD60 VA: 0x298AD60
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x298AD68 Offset: 0x298AD68 VA: 0x298AD68
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x298AD70 Offset: 0x298AD70 VA: 0x298AD70
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 18969
{

	// Fields
	public UIWorkshopLeaderboardController <>4__this; // 0x10
	public ulong localUserId; // 0x18

	// Methods

	// RVA: 0x298A988 Offset: 0x298A988 VA: 0x298A988
	public void .ctor() { }

	// RVA: 0x298AD78 Offset: 0x298AD78 VA: 0x298AD78
	internal WorkshopDataStorageContent <ShowSelfItem>b__0(int index) { }

	// RVA: 0x298AE60 Offset: 0x298AE60 VA: 0x298AE60
	internal DataStoragePlatformInfo <ShowSelfItem>b__1(int index) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshCountdownRoutine>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18970
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWorkshopLeaderboardController <>4__this; // 0x20
	private UIWidget <widget>5__2; // 0x28
	private int <remainTimeS>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x298AA40 Offset: 0x298AA40 VA: 0x298AA40
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x298AE90 Offset: 0x298AE90 VA: 0x298AE90 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x298AE94 Offset: 0x298AE94 VA: 0x298AE94 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x298B384 Offset: 0x298B384 VA: 0x298B384 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x298B38C Offset: 0x298B38C VA: 0x298B38C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x298B3CC Offset: 0x298B3CC VA: 0x298B3CC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
