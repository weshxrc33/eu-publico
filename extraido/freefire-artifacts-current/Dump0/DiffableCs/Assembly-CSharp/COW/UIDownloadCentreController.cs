// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDownloadCentreController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 16485
{

	// Fields
	private UIDownloadCentreView m_View; // 0xF0
	private UIModelOptionalDownload m_Model; // 0xF8
	private EModelDownloadState m_LastShowedState; // 0x100
	private uint m_CurrentSelectTabTypeId; // 0x104
	private uint m_GridTabTypeId; // 0x108
	private UIWaitingForRequestController m_WaitforReqCtrl; // 0x110
	private List<uint> m_TabDownloadTypeList; // 0x118
	private List<UIDownloadCentreTabItemController> m_TabItems; // 0x120
	private DownloadCentreContentItemShowType m_ShowType; // 0x128
	private UIDownloadCentreSettingWndController m_SettingWnd; // 0x130
	private List<uint> m_DownloadInfoShowTagList; // 0x138
	private List<uint> m_TempDownloadInfoShowTagList; // 0x140
	public const int MAXLEFTTABGRID = 5;
	private Coroutine m_OpenTabItemCoroutine; // 0x148
	private bool m_TabItemInitFinished; // 0x150
	private const int MAXOPENTABITEMCOUNTONFRAME = 5;
	private EDownloadCentreDownloadState m_DownloadCentreDownloadState; // 0x154
	private EDownloadCentrePageShowType m_DownloadCentrePageShowType; // 0x158
	private List<UIDownloadCentreBaseItemController> m_BaseItemCtrl; // 0x160
	private const string PauseBtnEnableSpriteName = "UI_Btn_01_Mid_Normal";
	private const string BtnUnAbelSpriteName = "UI_Btn_0102_Mid_Disable";
	private const string DownloadBtnEnableSpriteName = "UI_Btn_02_Mid_Normal";
	private const string OptionalDownloadSizeKey = "{0}MB";
	private Vector3 RepairBtnPosInRecommend; // 0x168
	private Vector3 RepaireBtnPosInNormal; // 0x174
	private List<UIDownloadCentreBaseItemController> m_RecommendCtrls; // 0x180
	private uint m_AfterCorCallBackGoto; // 0x188
	private bool m_showLogin; // 0x18C
	private float TotalTimeForNetState; // 0x190
	private MutableString m_SelecterProgressSb; // 0x198
	private const string OptionalDownloadSizeUnit = "MB";
	private string m_CentreKeyDolocResult; // 0x1A0
	private string m_ProgressTempText; // 0x1A8
	private float m_LastShowAmount; // 0x1B0
	private float m_NowShowAmount; // 0x1B4
	private EDownloadCentreDownloadState m_LastDownloadCenterState; // 0x1B8
	private List<uint> m_needDeletedTagDownloadInfoId; // 0x1C0

	// Properties
	public EDownloadCentrePageShowType DownloadCentreShowType { get; }
	public EDownloadCentreDownloadState DownloadCentreDownloadState { get; }
	public bool SHOWINLOGIN { get; set; }

	// Methods

	// RVA: 0x1DB8DF4 Offset: 0x1DB8DF4 VA: 0x1DB8DF4
	public EDownloadCentrePageShowType get_DownloadCentreShowType() { }

	// RVA: 0x1DB5A98 Offset: 0x1DB5A98 VA: 0x1DB5A98
	public EDownloadCentreDownloadState get_DownloadCentreDownloadState() { }

	// RVA: 0x1DB8E4C Offset: 0x1DB8E4C VA: 0x1DB8E4C
	public bool get_SHOWINLOGIN() { }

	// RVA: 0x1DB8EA4 Offset: 0x1DB8EA4 VA: 0x1DB8EA4
	public void set_SHOWINLOGIN(bool value) { }

	// RVA: 0x1DB8F10 Offset: 0x1DB8F10 VA: 0x1DB8F10
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DB8FB4 Offset: 0x1DB8FB4 VA: 0x1DB8FB4 Slot: 56
	public override string Rule() { }

	// RVA: 0x1DB9034 Offset: 0x1DB9034 VA: 0x1DB9034 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DB9CE0 Offset: 0x1DB9CE0 VA: 0x1DB9CE0 Slot: 61
	public override bool EnablePlayTweenAminAgain() { }

	// RVA: 0x1DB9D38 Offset: 0x1DB9D38 VA: 0x1DB9D38 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1DB9E74 Offset: 0x1DB9E74 VA: 0x1DB9E74 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1DBA420 Offset: 0x1DBA420 VA: 0x1DBA420
	private void RefreshSettingBtnShowState() { }

	// RVA: 0x1DBA644 Offset: 0x1DBA644 VA: 0x1DBA644
	private void OnSettingBtnClick() { }

	// RVA: 0x1DBA7D4 Offset: 0x1DBA7D4 VA: 0x1DBA7D4
	private void SwitchPageShow(EDownloadCentrePageShowType showType) { }

	// RVA: 0x1DBAC68 Offset: 0x1DBAC68 VA: 0x1DBAC68
	private void CheckToggleBtnShow() { }

	// RVA: 0x1DB9F00 Offset: 0x1DB9F00 VA: 0x1DB9F00
	private void InitRecommendPage() { }

	// RVA: 0x1DBB468 Offset: 0x1DBB468 VA: 0x1DBB468
	private void Update() { }

	// RVA: 0x1DBB644 Offset: 0x1DBB644 VA: 0x1DBB644 Slot: 45
	protected override void RefreshVisibility(bool move = false) { }

	// RVA: 0x1DBA55C Offset: 0x1DBA55C VA: 0x1DBA55C
	private void RefreshTotalAmount(bool forceUpdate = false) { }

	// RVA: 0x1DBBB18 Offset: 0x1DBBB18 VA: 0x1DBBB18
	private void RefreshTotalAmount_OLD() { }

	// RVA: 0x1DBB6E0 Offset: 0x1DBB6E0 VA: 0x1DBB6E0
	private void RefreshTotalAmount_New(bool forceUpdate) { }

	// RVA: 0x1DBBEF0 Offset: 0x1DBBEF0 VA: 0x1DBBEF0
	public void GotoSpeicficOptionalReDefItemTab(uint optionalReDefId) { }

	// RVA: 0x1DBC734 Offset: 0x1DBC734 VA: 0x1DBC734
	public void GotoSpeicficTab(uint patchOptionalTypeId) { }

	// RVA: 0x1DBC87C Offset: 0x1DBC87C VA: 0x1DBC87C
	public void ScrollerToSpecificTab(uint patchOptionalTypeId) { }

	// RVA: 0x1DBCBB8 Offset: 0x1DBCBB8 VA: 0x1DBCBB8
	public void ScrollerToSpecificItem(uint patchTypeId, uint optionalReDefId) { }

	// RVA: 0x1DBD5E8 Offset: 0x1DBD5E8 VA: 0x1DBD5E8
	private void InitTabCtrlState() { }

	// RVA: 0x1DB9B24 Offset: 0x1DB9B24 VA: 0x1DB9B24
	private void InitTabItemShowState() { }

	[IteratorStateMachine]
	// RVA: 0x1DBD80C Offset: 0x1DBD80C VA: 0x1DBD80C
	private IEnumerator StartTabItemShowInit() { }

	// RVA: 0x1DBD8E0 Offset: 0x1DBD8E0 VA: 0x1DBD8E0
	private void GotoSpeicficCallBack() { }

	// RVA: 0x1DBD958 Offset: 0x1DBD958 VA: 0x1DBD958
	private UIDownloadCentreTabItemController OpenNewDownloadCentreTabItemController() { }

	// RVA: 0x1DBCDB4 Offset: 0x1DBCDB4 VA: 0x1DBCDB4
	private void RefreshNowContentShowType() { }

	// RVA: 0x1DB99D4 Offset: 0x1DB99D4 VA: 0x1DB99D4
	private void SetNowNewState() { }

	// RVA: 0x1DBDA44 Offset: 0x1DBDA44 VA: 0x1DBDA44
	public void RefreshDownloadCentreItemShow() { }

	// RVA: 0x1DB9798 Offset: 0x1DB9798 VA: 0x1DB9798
	private void RefreshLoadingIconShowState() { }

	// RVA: 0x1DBDAB0 Offset: 0x1DBDAB0 VA: 0x1DBDAB0
	private void OnPauseAllDownloadClick() { }

	// RVA: 0x1DBDC08 Offset: 0x1DBDC08 VA: 0x1DBDC08
	private void OnDownloadAllClick() { }

	// RVA: 0x1DBE250 Offset: 0x1DBE250 VA: 0x1DBE250
	private void TabItemClick(uint typeId) { }

	// RVA: 0x1DBE2B4 Offset: 0x1DBE2B4 VA: 0x1DBE2B4
	private void OnCheckToggleDeletedCheckAllClick() { }

	// RVA: 0x1DBE850 Offset: 0x1DBE850 VA: 0x1DBE850
	public void SetCoroutineCallBackGoto(uint optionalRedefId) { }

	// RVA: 0x1DBE360 Offset: 0x1DBE360 VA: 0x1DBE360
	private void ChangeTagDownloadInfoInDeteledList(bool add = true) { }

	// RVA: 0x1DBE8B0 Offset: 0x1DBE8B0 VA: 0x1DBE8B0
	private void OnRecomendPageBtnClick() { }

	// RVA: 0x1DBEA34 Offset: 0x1DBEA34 VA: 0x1DBEA34
	private void OnMoreBtnClick() { }

	// RVA: 0x1DBEBB8 Offset: 0x1DBEBB8 VA: 0x1DBEBB8
	private void OnDeleteBtnClick() { }

	// RVA: 0x1DBB068 Offset: 0x1DBB068 VA: 0x1DBB068
	private void SwitchDownloadStateShow(EDownloadCentreDownloadState downloadState) { }

	// RVA: 0x1DBECF8 Offset: 0x1DBECF8 VA: 0x1DBECF8
	private void ChangeDownloadBaseItemShowState() { }

	// RVA: 0x1DBE590 Offset: 0x1DBE590 VA: 0x1DBE590
	private void ChangeDownloadBaseItemToggleState(bool clear = false, bool Total = false) { }

	// RVA: 0x1DB54CC Offset: 0x1DB54CC VA: 0x1DB54CC
	public void DownloadCentreNeedDeletedOptionalRedefIdRefresh(uint tagDownloadInfoId, bool add = true) { }

	// RVA: 0x1DB774C Offset: 0x1DB774C VA: 0x1DB774C
	public bool CheckThisTagNeedDeleted(uint tagDownloadId) { }

	// RVA: 0x1DB9C10 Offset: 0x1DB9C10 VA: 0x1DB9C10
	private void RefreshMoreBtnRewardRedTips() { }

	// RVA: 0x1DBF0F4 Offset: 0x1DBF0F4 VA: 0x1DBF0F4 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1DBF4BC Offset: 0x1DBF4BC VA: 0x1DBF4BC Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1DB9BB0 Offset: 0x1DB9BB0 VA: 0x1DB9BB0
	private void DownloadAllBtnStateInit() { }

	// RVA: 0x1DBC438 Offset: 0x1DBC438 VA: 0x1DBC438
	private void ChangePauseAndCancelBtnShowState() { }

	// RVA: 0x1DBBFE8 Offset: 0x1DBBFE8 VA: 0x1DBBFE8
	private void ChangeDownloadAndDeletedBtnShowState() { }

	// RVA: 0x1DBF570 Offset: 0x1DBF570 VA: 0x1DBF570 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1DBF7A0 Offset: 0x1DBF7A0 VA: 0x1DBF7A0 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1DB53AC Offset: 0x1DB53AC VA: 0x1DB53AC
	public bool CheckSkipDelete(uint tagDownloadId) { }

	// RVA: 0x1DBF894 Offset: 0x1DBF894 VA: 0x1DBF894
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1DBFA9C Offset: 0x1DBFA9C VA: 0x1DBFA9C
	private void <OnDownloadAllClick>b__73_0() { }

	// RVA: 0x1DBFBE8 Offset: 0x1DBFBE8 VA: 0x1DBFBE8
	public string <>iFixBaseProxy_Rule() { }

	// RVA: 0x1DBFC34 Offset: 0x1DBFC34 VA: 0x1DBFC34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DBFC3C Offset: 0x1DBFC3C VA: 0x1DBFC3C
	public bool <>iFixBaseProxy_EnablePlayTweenAminAgain() { }

	// RVA: 0x1DBFC44 Offset: 0x1DBFC44 VA: 0x1DBFC44
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1DBFC4C Offset: 0x1DBFC4C VA: 0x1DBFC4C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1DBFC54 Offset: 0x1DBFC54 VA: 0x1DBFC54
	public void <>iFixBaseProxy_RefreshVisibility(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16481
{

	// Fields
	public static readonly UIDownloadCentreController.<>c <>9; // 0x0
	public static Action <>9__73_1; // 0x8
	public static EventDelegate.Callback <>9__73_2; // 0x10

	// Methods

	// RVA: 0x1DBFC5C Offset: 0x1DBFC5C VA: 0x1DBFC5C
	private static void .cctor() { }

	// RVA: 0x1DBFCC0 Offset: 0x1DBFCC0 VA: 0x1DBFCC0
	public void .ctor() { }

	// RVA: 0x1DBFCC8 Offset: 0x1DBFCC8 VA: 0x1DBFCC8
	internal void <OnDownloadAllClick>b__73_1() { }

	// RVA: 0x1DBFD98 Offset: 0x1DBFD98 VA: 0x1DBFD98
	internal void <OnDownloadAllClick>b__73_2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass61_0 // TypeDefIndex: 16482
{

	// Fields
	public uint patchOptionalTypeId; // 0x10

	// Methods

	// RVA: 0x1DBD5D8 Offset: 0x1DBD5D8 VA: 0x1DBD5D8
	public void .ctor() { }

	// RVA: 0x1DBFE68 Offset: 0x1DBFE68 VA: 0x1DBFE68
	internal bool <ScrollerToSpecificTab>b__0(uint x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_0 // TypeDefIndex: 16483
{

	// Fields
	public uint optionalReDefId; // 0x10

	// Methods

	// RVA: 0x1DBD5E0 Offset: 0x1DBD5E0 VA: 0x1DBD5E0
	public void .ctor() { }

	// RVA: 0x1DBFE78 Offset: 0x1DBFE78 VA: 0x1DBFE78
	internal bool <ScrollerToSpecificItem>b__0(uint x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartTabItemShowInit>d__65 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16484
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIDownloadCentreController <>4__this; // 0x20
	private int <index>5__2; // 0x28
	private int <end>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1DBD8B4 Offset: 0x1DBD8B4 VA: 0x1DBD8B4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1DBFE88 Offset: 0x1DBFE88 VA: 0x1DBFE88 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1DBFE8C Offset: 0x1DBFE8C VA: 0x1DBFE8C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1DC03E4 Offset: 0x1DC03E4 VA: 0x1DC03E4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1DC03EC Offset: 0x1DC03EC VA: 0x1DC03EC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1DC042C Offset: 0x1DC042C VA: 0x1DC042C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
