// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayController : UIHudAdminAbuseSubPanelBase, IAdminAbuseHistoryItemOwner, IUIModelDataChangeObserver // TypeDefIndex: 15730
{

	// Fields
	private UIHudAdminAbuseGamePlayView m_View; // 0xB0
	private readonly Dictionary<uint, UIHudAdminAbuseGamePlaySubPanelBase> m_SubPanelCache; // 0xB8
	private UIHudAdminAbuseGamePlaySubPanelBase m_CurSubPanel; // 0xC0
	private UIHudAdminAbuseGamePlayController.EGamePlayOption m_CurOption; // 0xC8
	private readonly List<UIHudAdminAbuseGamePlayOnGoingEventBaseController> m_OnGoingEventItems; // 0xD0
	private int m_LastCenteredIndex; // 0xD8
	private float m_CarouselTimer; // 0xDC
	private Coroutine m_CarouselCoroutine; // 0xE0
	private bool m_OnGoingEventPressed; // 0xE8
	private uint m_OnGoingHintBuffID; // 0xEC
	private bool m_OnGoingHintActive; // 0xF0
	private uint m_OnGoingHintEndTimeMs; // 0xF4
	private int m_OnGoingHintLastSeconds; // 0xF8
	private const float CarouselInterval = 5;
	private const float HistoryItemSpacing = 6;
	private const float HistoryItemMinHeight = 44;
	private UIModelAdminAbuse m_Model; // 0x100
	private AdminAbuseChatHistoryFeed m_HistoryFeed; // 0x108
	private UIEventListener m_HistoryScrollClickListener; // 0x110
	private bool m_HistoryDirty; // 0x118
	private bool m_ForceHistoryScrollBottom; // 0x119
	private UIHudAdminAbuseSecondConfirmController m_SecondConfirmPopup; // 0x120
	private AdminAbuseSecondConfirmRequest m_SecondConfirmRequest; // 0x128
	private bool m_SecondConfirmDispatching; // 0x130
	private UIHudAdminAbuseGamePlayExecutionResultController m_ExecutionResult; // 0x138
	private UIHudAdminAbuseGamePlaySubPanelBase m_ExecutionResultOwner; // 0x140

	// Properties
	public bool IsSecondConfirmOpen { get; }

	// Methods

	// RVA: 0x1A85AD8 Offset: 0x1A85AD8 VA: 0x1A85AD8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A85B84 Offset: 0x1A85B84 VA: 0x1A85B84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A86FEC Offset: 0x1A86FEC VA: 0x1A86FEC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1A8646C Offset: 0x1A8646C VA: 0x1A8646C
	public void RefreshExecuteButtonState() { }

	// RVA: 0x1A876B4 Offset: 0x1A876B4 VA: 0x1A876B4 Slot: 56
	protected override void OnPanelShow() { }

	// RVA: 0x1A87DBC Offset: 0x1A87DBC VA: 0x1A87DBC Slot: 57
	protected override void OnPanelHide() { }

	// RVA: 0x1A880E0 Offset: 0x1A880E0 VA: 0x1A880E0 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x1A883DC Offset: 0x1A883DC VA: 0x1A883DC
	public static UIHudAdminAbuseGamePlayController FindGamePlayController(UIBaseController start) { }

	// RVA: 0x1A88524 Offset: 0x1A88524 VA: 0x1A88524
	public Transform GetBgSepAnchor() { }

	// RVA: 0x1A8858C Offset: 0x1A8858C VA: 0x1A8858C
	private static bool IsEditableSavedPresetType(IGODHBIMNNH skillType) { }

	// RVA: 0x1A885EC Offset: 0x1A885EC VA: 0x1A885EC
	public bool EditSavedPreset(NJNJIKMMBGK preset) { }

	// RVA: 0x1A88B7C Offset: 0x1A88B7C VA: 0x1A88B7C
	public bool OpenCommonWithTargetPlayer(HMGPJFPFGNN playerID, string playerName) { }

	// RVA: 0x1A88A00 Offset: 0x1A88A00 VA: 0x1A88A00
	private void SelectOptionToggle(UIToggleButton optionButton) { }

	// RVA: 0x1A888E8 Offset: 0x1A888E8 VA: 0x1A888E8
	private UIToggleButton GetOptionButton(UIHudAdminAbuseGamePlayController.EGamePlayOption option) { }

	// RVA: 0x1A88E28 Offset: 0x1A88E28 VA: 0x1A88E28
	public bool ConfirmGameplay(FNOPAFHGCEC context, Action<GDCEBPEOFIK> completed) { }

	// RVA: 0x1A89A38 Offset: 0x1A89A38 VA: 0x1A89A38
	public bool get_IsSecondConfirmOpen() { }

	// RVA: 0x1A895EC Offset: 0x1A895EC VA: 0x1A895EC
	public bool TryShowSecondConfirm(AdminAbuseSecondConfirmRequest request) { }

	// RVA: 0x1A89B18 Offset: 0x1A89B18 VA: 0x1A89B18
	private void OnSecondConfirmClick(bool dontShowToday) { }

	// RVA: 0x1A894B4 Offset: 0x1A894B4 VA: 0x1A894B4
	private bool DispatchSecondConfirm(AdminAbuseSecondConfirmRequest request, bool dontShowToday) { }

	// RVA: 0x1A89B98 Offset: 0x1A89B98 VA: 0x1A89B98
	private void OnSecondConfirmClosed() { }

	// RVA: 0x1A882E4 Offset: 0x1A882E4 VA: 0x1A882E4
	private void CloseSecondConfirmPopup() { }

	// RVA: 0x1A89C10 Offset: 0x1A89C10 VA: 0x1A89C10
	public bool ShowExecutionResult(UIHudAdminAbuseGamePlaySubPanelBase owner, NJNJIKMMBGK config, string randomPlayerName, string executionDetail, bool rollPlayerName, string confirmedTargetPlayerName) { }

	// RVA: 0x1A8A368 Offset: 0x1A8A368 VA: 0x1A8A368
	public void HideExecutionResult() { }

	// RVA: 0x1A87F7C Offset: 0x1A87F7C VA: 0x1A87F7C
	private void CloseExecutionResult() { }

	// RVA: 0x1A87894 Offset: 0x1A87894 VA: 0x1A87894
	private static void SetChatCompactSuppressed(bool suppressed) { }

	// RVA: 0x1A866AC Offset: 0x1A866AC VA: 0x1A866AC
	private void SetupHistoryFeed() { }

	// RVA: 0x1A8A6F8 Offset: 0x1A8A6F8 VA: 0x1A8A6F8
	private void BindHistoryScrollClick() { }

	// RVA: 0x1A88154 Offset: 0x1A88154 VA: 0x1A88154
	private void UnbindHistoryScrollClick() { }

	// RVA: 0x1A8A934 Offset: 0x1A8A934 VA: 0x1A8A934
	private void OnHistoryScrollClick(GameObject go) { }

	// RVA: 0x1A8AAC8 Offset: 0x1A8AAC8 VA: 0x1A8AAC8
	private UIBaseScene.AsyncUICreationRequest CreateHistoryItem(Transform parent, Func<bool> valid, Action<UIAdminAbuseChatHistoryItemController> completed) { }

	// RVA: 0x1A8ACA8 Offset: 0x1A8ACA8 VA: 0x1A8ACA8 Slot: 58
	public float GetHistoryItemWidth() { }

	// RVA: 0x1A8ADAC Offset: 0x1A8ADAC VA: 0x1A8ADAC Slot: 59
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1A8AFD0 Offset: 0x1A8AFD0 VA: 0x1A8AFD0 Slot: 60
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1A8794C Offset: 0x1A8794C VA: 0x1A8794C
	private void RefreshHistoryFeedIfNeeded() { }

	// RVA: 0x1A8B030 Offset: 0x1A8B030 VA: 0x1A8B030
	private void OnPresetBtnClick() { }

	// RVA: 0x1A8B08C Offset: 0x1A8B08C VA: 0x1A8B08C
	private void OnSpinBtnClick() { }

	// RVA: 0x1A8B0E8 Offset: 0x1A8B0E8 VA: 0x1A8B0E8
	private void OnCommonBtnClick() { }

	// RVA: 0x1A8B144 Offset: 0x1A8B144 VA: 0x1A8B144
	private void OnTargetEventBtnClick() { }

	// RVA: 0x1A8B1A0 Offset: 0x1A8B1A0 VA: 0x1A8B1A0
	private void OnVoteBtnClick() { }

	// RVA: 0x1A8B1FC Offset: 0x1A8B1FC VA: 0x1A8B1FC
	private void OnAdminSettingBtnClick() { }

	// RVA: 0x1A8A994 Offset: 0x1A8A994 VA: 0x1A8A994
	private void OnExpandChatBtnClick() { }

	// RVA: 0x1A8B258 Offset: 0x1A8B258 VA: 0x1A8B258
	private void OnHistoryItemClick(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x1A89308 Offset: 0x1A89308 VA: 0x1A89308
	private bool IsOptionAvailable(UIHudAdminAbuseGamePlayController.EGamePlayOption option) { }

	// RVA: 0x1A8705C Offset: 0x1A8705C VA: 0x1A8705C
	private void RefreshFeatureTabs() { }

	// RVA: 0x1A872C0 Offset: 0x1A872C0 VA: 0x1A872C0
	private void SelectOption(UIHudAdminAbuseGamePlayController.EGamePlayOption option) { }

	// RVA: 0x1A8B2B8 Offset: 0x1A8B2B8 VA: 0x1A8B2B8
	private UIHudAdminAbuseGamePlaySubPanelBase GetOrCreateSubPanel(UIHudAdminAbuseGamePlayController.EGamePlayOption option) { }

	// RVA: 0x1A8A4CC Offset: 0x1A8A4CC VA: 0x1A8A4CC
	private void RefreshOptionSelectedState(UIHudAdminAbuseGamePlayController.EGamePlayOption option) { }

	// RVA: 0x1A8B7E4 Offset: 0x1A8B7E4 VA: 0x1A8B7E4
	public void SetCancelAllShapeButtonVisible(bool visible) { }

	// RVA: 0x1A8B780 Offset: 0x1A8B780 VA: 0x1A8B780
	public void SetOnGoingHintBuff(uint buffID) { }

	// RVA: 0x1A8AE8C Offset: 0x1A8AE8C VA: 0x1A8AE8C
	private void RefreshOnGoingHint() { }

	// RVA: 0x1A8B8C8 Offset: 0x1A8B8C8 VA: 0x1A8B8C8
	private void RefreshOnGoingHintCountDown(float serverTime) { }

	// RVA: 0x1A86384 Offset: 0x1A86384 VA: 0x1A86384
	private void SetOnGoingHintActive(bool active) { }

	// RVA: 0x1A8B6C0 Offset: 0x1A8B6C0 VA: 0x1A8B6C0
	private static bool IsAdvanceOption(UIHudAdminAbuseGamePlayController.EGamePlayOption option) { }

	// RVA: 0x1A8B720 Offset: 0x1A8B720 VA: 0x1A8B720
	private static bool IsSaveAsPresetOption(UIHudAdminAbuseGamePlayController.EGamePlayOption option) { }

	// RVA: 0x1A8B9D4 Offset: 0x1A8B9D4 VA: 0x1A8B9D4
	private void OnOnGoingEventChanged() { }

	// RVA: 0x1A877CC Offset: 0x1A877CC VA: 0x1A877CC
	private void RebuildOnGoingEvents() { }

	// RVA: 0x1A8BA2C Offset: 0x1A8BA2C VA: 0x1A8BA2C
	private void SetOnGoingEventData(IList<NFOCKODELJE> dataList) { }

	// RVA: 0x1A8C498 Offset: 0x1A8C498 VA: 0x1A8C498
	private UIHudAdminAbuseGamePlayOnGoingEventBaseController CreateOnGoingEventItem(IOBLLOPJKIP eventType) { }

	// RVA: 0x1A8C6F0 Offset: 0x1A8C6F0 VA: 0x1A8C6F0
	private void ShowOnGoingEvent() { }

	// RVA: 0x1A862FC Offset: 0x1A862FC VA: 0x1A862FC
	private void ShowDefaultEvent() { }

	// RVA: 0x1A8C210 Offset: 0x1A8C210 VA: 0x1A8C210
	private void ClearOnGoingEventItems() { }

	// RVA: 0x1A8C13C Offset: 0x1A8C13C VA: 0x1A8C13C
	private void StartOnGoingEventCarousel() { }

	// RVA: 0x1A87F14 Offset: 0x1A87F14 VA: 0x1A87F14
	private void StopOnGoingEventCarousel() { }

	[IteratorStateMachine]
	// RVA: 0x1A8C7B8 Offset: 0x1A8C7B8 VA: 0x1A8C7B8
	private IEnumerator CoOnGoingEventCarousel() { }

	// RVA: 0x1A8C88C Offset: 0x1A8C88C VA: 0x1A8C88C
	private void Update() { }

	// RVA: 0x1A8CD04 Offset: 0x1A8CD04 VA: 0x1A8CD04
	private void CenterOnNextItem() { }

	// RVA: 0x1A8CDDC Offset: 0x1A8CDDC VA: 0x1A8CDDC
	private void OnOnGoingEventCentered(GameObject centerGo) { }

	// RVA: 0x1A8CF4C Offset: 0x1A8CF4C VA: 0x1A8CF4C
	private void OnOnGoingEventPress(bool pressed) { }

	// RVA: 0x1A8CFB0 Offset: 0x1A8CFB0 VA: 0x1A8CFB0
	private void OnConfirmClick() { }

	// RVA: 0x1A8D208 Offset: 0x1A8D208 VA: 0x1A8D208
	private void OnSaveClick() { }

	// RVA: 0x1A8D460 Offset: 0x1A8D460 VA: 0x1A8D460
	private void OnCancelAllShapeClick() { }

	// RVA: 0x1A8D670 Offset: 0x1A8D670 VA: 0x1A8D670
	public void .ctor() { }

	// RVA: 0x1A8D760 Offset: 0x1A8D760 VA: 0x1A8D760
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A8D768 Offset: 0x1A8D768 VA: 0x1A8D768
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1A8D770 Offset: 0x1A8D770 VA: 0x1A8D770
	public void <>iFixBaseProxy_OnPanelShow() { }

	// RVA: 0x1A8D778 Offset: 0x1A8D778 VA: 0x1A8D778
	public void <>iFixBaseProxy_OnPanelHide() { }

	// RVA: 0x1A8D780 Offset: 0x1A8D780 VA: 0x1A8D780
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EGamePlayOption // TypeDefIndex: 15726
{

	// Fields
	public int value__; // 0x0
	public const UIHudAdminAbuseGamePlayController.EGamePlayOption Preset = 0;
	public const UIHudAdminAbuseGamePlayController.EGamePlayOption Spin = 1;
	public const UIHudAdminAbuseGamePlayController.EGamePlayOption Common = 2;
	public const UIHudAdminAbuseGamePlayController.EGamePlayOption TargetEvent = 3;
	public const UIHudAdminAbuseGamePlayController.EGamePlayOption Vote = 4;
	public const UIHudAdminAbuseGamePlayController.EGamePlayOption AdminSetting = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15727
{

	// Fields
	public static readonly UIHudAdminAbuseGamePlayController.<>c <>9; // 0x0
	public static Func<GDCEBPEOFIK> <>9__98_0; // 0x8

	// Methods

	// RVA: 0x1A8D788 Offset: 0x1A8D788 VA: 0x1A8D788
	private static void .cctor() { }

	// RVA: 0x1A8D7EC Offset: 0x1A8D7EC VA: 0x1A8D7EC
	public void .ctor() { }

	// RVA: 0x1A8D7F4 Offset: 0x1A8D7F4 VA: 0x1A8D7F4
	internal GDCEBPEOFIK <OnCancelAllShapeClick>b__98_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass57_0 // TypeDefIndex: 15728
{

	// Fields
	public Action<UIAdminAbuseChatHistoryItemController> completed; // 0x10

	// Methods

	// RVA: 0x1A8ACA0 Offset: 0x1A8ACA0 VA: 0x1A8ACA0
	public void .ctor() { }

	// RVA: 0x1A8D884 Offset: 0x1A8D884 VA: 0x1A8D884
	internal void <CreateHistoryItem>b__0(UIBaseController controller) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoOnGoingEventCarousel>d__91 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15729
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudAdminAbuseGamePlayController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1A8C860 Offset: 0x1A8C860 VA: 0x1A8C860
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1A8D924 Offset: 0x1A8D924 VA: 0x1A8D924 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1A8D928 Offset: 0x1A8D928 VA: 0x1A8D928 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1A8D9E8 Offset: 0x1A8D9E8 VA: 0x1A8D9E8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1A8D9F0 Offset: 0x1A8D9F0 VA: 0x1A8D9F0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1A8DA30 Offset: 0x1A8DA30 VA: 0x1A8DA30 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
