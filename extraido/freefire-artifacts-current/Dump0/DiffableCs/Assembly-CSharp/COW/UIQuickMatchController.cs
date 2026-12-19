// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIQuickMatchController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23183
{

	// Fields
	private static readonly Dictionary<uint, string> RematchReasonToLocKey; // 0x0
	public UIButton SoloQuickNextBtn; // 0xB0
	public UIButton MultQuickNextBtn; // 0xB8
	public UIButton ReadyBtn; // 0xC0
	public GameObject MatchMaking; // 0xC8
	public GameObject ReadyLabel; // 0xD0
	public GameObject CancelReadyLabel; // 0xD8
	public UIButton DisableBtn; // 0xE0
	public UILabel DisableBtnLabel; // 0xE8
	public UILabel MentionLabel; // 0xF0
	public UIMatchMakingManager m_MatchMakingManager; // 0xF8
	public GameObject NoticeVFX; // 0x100
	public UIButton InviteDuelBtn; // 0x108
	public GameObject WaitingDuelWidget; // 0x110
	public UIButton AcceptDuelBtn; // 0x118
	public GameObject RefuseDuelWidget; // 0x120
	public UIButton PostMatchTeamUpBtn; // 0x128
	public UILabel PostMatchTeamUpBtnLabel; // 0x130
	public UIProgressBar RematchCountDownProgressBar; // 0x138
	public GameObject RematchCountDownContainer; // 0x140
	public UISprite RematchCountDownIcon; // 0x148
	public UILabel RematchCountDownLabel; // 0x150
	public UIButton PostMatchTeamUpQuickStartBtn; // 0x158
	public UIButton PostMatchTeamUpDropDownBtn; // 0x160
	public UIButton PostMatchTeamUpCancelBtn; // 0x168
	public GameObject PostMatchTeammateContainerPos; // 0x170
	public UILabel NewPostMatchTeamUpBtnLabel; // 0x178
	private UIPostMacthButtonTeammatesContainerController m_PostMatchTeammatesContainerController; // 0x180
	public VFXCreateHelper ThumbPos; // 0x188
	private Coroutine m_RematchCountDownCoroutine; // 0x190
	private bool m_IsInitCountDownState; // 0x198
	private GameObject PostMatchTeamUpBtnPopup; // 0x1A0
	private UILabel PostMatchTeamUpBtnPopupLabel; // 0x1A8
	private UIQuickMatchController.EQuickMatchType m_QuickMatchType; // 0x1B0
	private UIQuickMatchController.InterfaceType m_InterfaceType; // 0x1B4
	private string MentionLabelText; // 0x1B8
	private string MentionKey; // 0x1C0
	private string SoloBtnKey; // 0x1C8
	private string GroupBtnKey; // 0x1D0
	public bool m_EnableQuickMatch; // 0x1D8
	private UIQuickMatchController.EDisplayMode m_DisplayMode; // 0x1DC
	private bool IsSoloGame; // 0x1E0
	private float m_VFXDuration; // 0x1E4
	private uint m_CloseNoticeVFXDelayCall; // 0x1E8
	private ulong m_RemindeeTs; // 0x1F0
	private ulong m_RemindeeCD; // 0x1F8
	private uint m_LatestClickedType; // 0x200
	public bool m_IsRankingTipsBubbleShow; // 0x204
	public bool IsRematchPostMatching; // 0x205
	private float m_EmergencyEffect; // 0x208
	private UIModelMatch m_ModelMatch; // 0x210
	private UIModelGroup m_ModelGroup; // 0x218
	private UIModelMapOpeningInfo m_ModelMap; // 0x220
	private UIModelUser m_ModelUser; // 0x228
	private UIModelTeamReserve m_ModelTeamReserve; // 0x230

	// Properties
	public bool IsRankingTipsBubbleShow { get; set; }

	// Methods

	// RVA: 0x3E6E574 Offset: 0x3E6E574 VA: 0x3E6E574
	public bool get_IsRankingTipsBubbleShow() { }

	// RVA: 0x3E6E5CC Offset: 0x3E6E5CC VA: 0x3E6E5CC
	public void set_IsRankingTipsBubbleShow(bool value) { }

	// RVA: 0x3E6E660 Offset: 0x3E6E660 VA: 0x3E6E660
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E6E70C Offset: 0x3E6E70C VA: 0x3E6E70C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E6E904 Offset: 0x3E6E904 VA: 0x3E6E904 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3E6EBBC Offset: 0x3E6EBBC VA: 0x3E6EBBC
	private void Init() { }

	// RVA: 0x3E709DC Offset: 0x3E709DC VA: 0x3E709DC
	private void RefreshGroupWaiting() { }

	// RVA: 0x3E70C40 Offset: 0x3E70C40 VA: 0x3E70C40
	private void StartSoloMatchMaking() { }

	// RVA: 0x3E6FE50 Offset: 0x3E6FE50 VA: 0x3E6FE50
	public void CloseAllGameObject() { }

	// RVA: 0x3E70880 Offset: 0x3E70880 VA: 0x3E70880
	public void RefreshBtnState() { }

	// RVA: 0x3E71870 Offset: 0x3E71870 VA: 0x3E71870
	private void RefreshQuickMatchUI() { }

	// RVA: 0x3E728EC Offset: 0x3E728EC VA: 0x3E728EC
	private bool IsWinBooyahTeam() { }

	// RVA: 0x3E71670 Offset: 0x3E71670 VA: 0x3E71670
	private void RefreshPostMatchUI() { }

	// RVA: 0x3E71EDC Offset: 0x3E71EDC VA: 0x3E71EDC
	private bool CanShowPostMatchCancelReadyUI() { }

	// RVA: 0x3E72954 Offset: 0x3E72954 VA: 0x3E72954
	private void RefreshRematchInvitePopupState() { }

	// RVA: 0x3E734E0 Offset: 0x3E734E0 VA: 0x3E734E0
	private void ShowRematchInvitePopup() { }

	// RVA: 0x3E6EB08 Offset: 0x3E6EB08 VA: 0x3E6EB08
	private void CloseRematchInvitePopup() { }

	// RVA: 0x3E73594 Offset: 0x3E73594 VA: 0x3E73594
	private void SaveRematchInviteIgnoreTodayIfChecked() { }

	// RVA: 0x3E71200 Offset: 0x3E71200 VA: 0x3E71200
	public bool CheckCanRematchStart(ref ERematch.QuitReason reason) { }

	// RVA: 0x3E73650 Offset: 0x3E73650 VA: 0x3E73650
	public void RefreshDisableQuickMatchBtn() { }

	// RVA: 0x3E71FE4 Offset: 0x3E71FE4 VA: 0x3E71FE4
	private void RefreshReadyLabel() { }

	// RVA: 0x3E72328 Offset: 0x3E72328 VA: 0x3E72328
	private void CheckCanQuickMatch() { }

	// RVA: 0x3E73858 Offset: 0x3E73858 VA: 0x3E73858
	private void OnMapIsError() { }

	// RVA: 0x3E73A9C Offset: 0x3E73A9C VA: 0x3E73A9C
	private void OnMatchMakingHide() { }

	// RVA: 0x3E73BEC Offset: 0x3E73BEC VA: 0x3E73BEC
	private void OnMatchMakingShow() { }

	// RVA: 0x3E73CD8 Offset: 0x3E73CD8 VA: 0x3E73CD8
	private void OnSwitchToQuickMatchMode() { }

	// RVA: 0x3E73D3C Offset: 0x3E73D3C VA: 0x3E73D3C
	private void OnGroupStopNtf(GroupStopNtfContext ctx) { }

	// RVA: 0x3E74310 Offset: 0x3E74310 VA: 0x3E74310
	private void OnGroupReadyNtf(GroupReadyNtfContext ctx) { }

	// RVA: 0x3E74378 Offset: 0x3E74378 VA: 0x3E74378
	private void OnSoloQuickNextBtnClick() { }

	// RVA: 0x3E7512C Offset: 0x3E7512C VA: 0x3E7512C
	private void OnReadyBtnClick() { }

	// RVA: 0x3E759D0 Offset: 0x3E759D0 VA: 0x3E759D0
	private void OnDisableReadyBtnClick() { }

	// RVA: 0x3E75AE4 Offset: 0x3E75AE4 VA: 0x3E75AE4
	private void OnMultQuickNextBtnClick() { }

	// RVA: 0x3E71CB0 Offset: 0x3E71CB0 VA: 0x3E71CB0
	private void OnDisableQuickMatchBtn(uint type) { }

	[IDTag(1)]
	// RVA: 0x3E76570 Offset: 0x3E76570 VA: 0x3E76570
	private void OnLeaveGroup(GroupDismissNtfContext ctx) { }

	[IDTag(0)]
	// RVA: 0x3E7663C Offset: 0x3E7663C VA: 0x3E7663C
	private void OnLeaveGroup(GroupLeaveNtfContext ctx) { }

	// RVA: 0x3E767F8 Offset: 0x3E767F8 VA: 0x3E767F8
	private void RefeshMentionLabel() { }

	// RVA: 0x3E76C88 Offset: 0x3E76C88 VA: 0x3E76C88
	private void OnGroupAllReadyStateChanged(bool allReady) { }

	// RVA: 0x3E76D00 Offset: 0x3E76D00 VA: 0x3E76D00
	private void OnGroupErr() { }

	// RVA: 0x3E73FC8 Offset: 0x3E73FC8 VA: 0x3E73FC8
	private void OnGetRemind(int data = 0) { }

	// RVA: 0x3E76D98 Offset: 0x3E76D98 VA: 0x3E76D98
	public void OnDragonSkip() { }

	// RVA: 0x3E7112C Offset: 0x3E7112C VA: 0x3E7112C
	private void CloseNoticeVFX() { }

	// RVA: 0x3E737F0 Offset: 0x3E737F0 VA: 0x3E737F0
	private void RefreshByDisableState() { }

	// RVA: 0x3E76F4C Offset: 0x3E76F4C VA: 0x3E76F4C
	private void OnQuickMatchEnd(uint endReasonValue, ulong id) { }

	// RVA: 0x3E772D4 Offset: 0x3E772D4 VA: 0x3E772D4
	public void SetData(UIQuickMatchController.InterfaceType interfaceType, UIButton SoloQuickNextBtn, UIButton MultQuickNextBtn, UIButton ReadyBtn, GameObject MatchMaking, GameObject ReadyLabel, GameObject CancelReadyLabel, UIButton DisableBtn, UILabel DisableBtnLabel, UILabel MentionLabel, GameObject NoticeVFX, UIButton PostMatchTeamUpBtn, UILabel PostMatchTeamUpBtnLabel, UIProgressBar RematchCountDownProgressBar, UIButton PostMatchTeamUpQuickStartBtn, GameObject PostMatchTeamUpBtnPopup, UILabel PostMatchTeamUpBtnPopupLabel, UIButton PostMatchTeamUpCancelBtn, VFXCreateHelper ThumbPos, GameObject RematchCountDownContainer, UISprite RematchCountDownIcon, UILabel RematchCountDownLabel, GameObject PostMatchTeammateContainerPos, UILabel NewPostMatchTeamUpBtnLabel) { }

	// RVA: 0x3E775D4 Offset: 0x3E775D4 VA: 0x3E775D4
	public void SetDuelData(UIButton InviteDuelBtn, GameObject WaitingDuelWidget, UIButton AcceptDuelBtn, GameObject RefuseDuelWidget) { }

	// RVA: 0x3E776A4 Offset: 0x3E776A4 VA: 0x3E776A4
	public void SetRequestDuelState() { }

	// RVA: 0x3E74BD4 Offset: 0x3E74BD4 VA: 0x3E74BD4
	public void SetClickQuickMatchLog() { }

	// RVA: 0x3E77718 Offset: 0x3E77718 VA: 0x3E77718
	public void SetClickReturnLobby(bool isReturnToLobby = false) { }

	// RVA: 0x3E77A34 Offset: 0x3E77A34 VA: 0x3E77A34
	public void SetClickReturnToMatchResultLog() { }

	// RVA: 0x3E77D00 Offset: 0x3E77D00 VA: 0x3E77D00
	public void DisableQuickMatch() { }

	// RVA: 0x3E77DE8 Offset: 0x3E77DE8 VA: 0x3E77DE8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3E77E4C Offset: 0x3E77E4C VA: 0x3E77E4C
	public bool IsQuickMatchCanShow() { }

	// RVA: 0x3E707D4 Offset: 0x3E707D4 VA: 0x3E707D4
	private void CheckAndSwitchToRematchModeIfNeeded() { }

	// RVA: 0x3E77ED8 Offset: 0x3E77ED8 VA: 0x3E77ED8
	public void SetRematchMode() { }

	// RVA: 0x3E77FDC Offset: 0x3E77FDC VA: 0x3E77FDC
	public void SetQuickMatchMode() { }

	// RVA: 0x3E780E4 Offset: 0x3E780E4 VA: 0x3E780E4
	public UIQuickMatchController.EDisplayMode GetDisplayMode() { }

	// RVA: 0x3E7813C Offset: 0x3E7813C VA: 0x3E7813C
	public void OnInviteDuelBtnClick() { }

	// RVA: 0x3E78768 Offset: 0x3E78768 VA: 0x3E78768
	private void OnAcceptDuelBtnClick() { }

	// RVA: 0x3E78928 Offset: 0x3E78928 VA: 0x3E78928
	private void OnGroupInviteSent(ulong inviteAccountId) { }

	// RVA: 0x3E789C4 Offset: 0x3E789C4 VA: 0x3E789C4
	private void OnGroupInviteNtf(GroupInviteNtfContext ctx) { }

	// RVA: 0x3E78B20 Offset: 0x3E78B20 VA: 0x3E78B20
	private void OnGroupRefuseNtf(GroupRefuseNtfContext ctx) { }

	// RVA: 0x3E78C88 Offset: 0x3E78C88 VA: 0x3E78C88
	private void OnGroupCreateSuccess() { }

	// RVA: 0x3E78D04 Offset: 0x3E78D04 VA: 0x3E78D04
	private void OnGroupJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x3E78F64 Offset: 0x3E78F64 VA: 0x3E78F64
	private void TargetRefuseDuel() { }

	// RVA: 0x3E79014 Offset: 0x3E79014 VA: 0x3E79014
	private void OnLonewolfPlayerLogoutGameserverNtf(ulong data) { }

	// RVA: 0x3E78C18 Offset: 0x3E78C18 VA: 0x3E78C18
	private void SetTargetRefuseDuel() { }

	// RVA: 0x3E790FC Offset: 0x3E790FC VA: 0x3E790FC
	private void OnGroupStartNtf(GroupStartNtfContext data) { }

	// RVA: 0x3E78E88 Offset: 0x3E78E88 VA: 0x3E78E88
	private void ClearDuelState() { }

	// RVA: 0x3E732E0 Offset: 0x3E732E0 VA: 0x3E732E0
	private void RefreshPlayerIcon() { }

	// RVA: 0x3E72A5C Offset: 0x3E72A5C VA: 0x3E72A5C
	private void RefreshPostMatchTeamUpBtnState() { }

	// RVA: 0x3E79238 Offset: 0x3E79238 VA: 0x3E79238
	private string GetPostMatchTeamUpBtnPopupLabelText() { }

	// RVA: 0x3E79450 Offset: 0x3E79450 VA: 0x3E79450
	private void StartRematchCountDown() { }

	// RVA: 0x3E6EA88 Offset: 0x3E6EA88 VA: 0x3E6EA88
	private void StopRematchCountDown() { }

	[IteratorStateMachine]
	// RVA: 0x3E79604 Offset: 0x3E79604 VA: 0x3E79604
	private IEnumerator RematchCountDownCoroutine() { }

	// RVA: 0x3E796B0 Offset: 0x3E796B0 VA: 0x3E796B0
	private void OnPostMatchTeamUpBtnClick() { }

	// RVA: 0x3E75750 Offset: 0x3E75750 VA: 0x3E75750
	private void OnPostMatchTeamUpCancelBtnClick() { }

	// RVA: 0x3E79CEC Offset: 0x3E79CEC VA: 0x3E79CEC
	private void OnPostMatchTeamUpQuickStartBtnClick() { }

	// RVA: 0x3E79F2C Offset: 0x3E79F2C VA: 0x3E79F2C
	public void OnRematchPopupClosed() { }

	// RVA: 0x3E79F94 Offset: 0x3E79F94 VA: 0x3E79F94
	public void OnRematchStartQuickMatchNoDisableNtf() { }

	// RVA: 0x3E79FF8 Offset: 0x3E79FF8 VA: 0x3E79FF8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E7A09C Offset: 0x3E7A09C VA: 0x3E7A09C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E7A104 Offset: 0x3E7A104 VA: 0x3E7A104
	public void .ctor() { }

	// RVA: 0x3E7A1CC Offset: 0x3E7A1CC VA: 0x3E7A1CC
	private static void .cctor() { }

	// RVA: 0x3E7A354 Offset: 0x3E7A354 VA: 0x3E7A354
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E7A35C Offset: 0x3E7A35C VA: 0x3E7A35C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3E7A364 Offset: 0x3E7A364 VA: 0x3E7A364
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum InterfaceType // TypeDefIndex: 23176
{

	// Fields
	public int value__; // 0x0
	public const UIQuickMatchController.InterfaceType Booyah = 1;
	public const UIQuickMatchController.InterfaceType Observer = 2;
	public const UIQuickMatchController.InterfaceType Result = 3;
	public const UIQuickMatchController.InterfaceType DragonTaskSkip = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EQuickMatchType // TypeDefIndex: 23177
{

	// Fields
	public int value__; // 0x0
	public const UIQuickMatchController.EQuickMatchType Normal = 0;
	public const UIQuickMatchController.EQuickMatchType InviteDuel = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum QuickMatchEnd // TypeDefIndex: 23178
{

	// Fields
	public int value__; // 0x0
	public const UIQuickMatchController.QuickMatchEnd TeamingRankLimit = 1;
	public const UIQuickMatchController.QuickMatchEnd CreditPunish = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDisplayMode // TypeDefIndex: 23179
{

	// Fields
	public int value__; // 0x0
	public const UIQuickMatchController.EDisplayMode QuickMatch = 0;
	public const UIQuickMatchController.EDisplayMode Rematch = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RematchReason // TypeDefIndex: 23180
{

	// Fields
	public int value__; // 0x0
	public const UIQuickMatchController.RematchReason Default = 0;
	public const UIQuickMatchController.RematchReason Win = 1;
	public const UIQuickMatchController.RematchReason TeamKills = 2;
	public const UIQuickMatchController.RematchReason AvgRating = 3;
	public const UIQuickMatchController.RematchReason TeamRevives = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23181
{

	// Fields
	public static readonly UIQuickMatchController.<>c <>9; // 0x0
	public static Action <>9__66_0; // 0x8
	public static Converter<MapModeData, uint> <>9__68_0; // 0x10
	public static Converter<MapModeData, uint> <>9__117_0; // 0x18

	// Methods

	// RVA: 0x3E7A36C Offset: 0x3E7A36C VA: 0x3E7A36C
	private static void .cctor() { }

	// RVA: 0x3E7A3D0 Offset: 0x3E7A3D0 VA: 0x3E7A3D0
	public void .ctor() { }

	// RVA: 0x3E7A3D8 Offset: 0x3E7A3D8 VA: 0x3E7A3D8
	internal void <Init>b__66_0() { }

	// RVA: 0x3E7A470 Offset: 0x3E7A470 VA: 0x3E7A470
	internal uint <StartSoloMatchMaking>b__68_0(MapModeData x) { }

	// RVA: 0x3E7A488 Offset: 0x3E7A488 VA: 0x3E7A488
	internal uint <OnInviteDuelBtnClick>b__117_0(MapModeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RematchCountDownCoroutine>d__134 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23182
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIQuickMatchController <>4__this; // 0x20
	private float <elapsedTime>5__2; // 0x28
	private float <totalTime>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3E7A4A0 Offset: 0x3E7A4A0 VA: 0x3E7A4A0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3E7A4CC Offset: 0x3E7A4CC VA: 0x3E7A4CC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3E7A4D0 Offset: 0x3E7A4D0 VA: 0x3E7A4D0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3E7A7DC Offset: 0x3E7A7DC VA: 0x3E7A7DC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3E7A7E4 Offset: 0x3E7A7E4 VA: 0x3E7A7E4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3E7A824 Offset: 0x3E7A824 VA: 0x3E7A824 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
