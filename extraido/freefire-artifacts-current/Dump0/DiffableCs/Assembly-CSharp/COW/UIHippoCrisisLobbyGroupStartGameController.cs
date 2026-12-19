// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisLobbyGroupStartGameController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16949
{

	// Fields
	private UIHippoCrisisLobbyGroupStartGameView m_View; // 0xB0
	private UIModelGroup m_ModelGroup; // 0xB8
	private UIModelMapOpeningInfo m_ModelMap; // 0xC0
	private UIModelMatch m_ModelMatch; // 0xC8
	private UIModelInventory m_ModelInventory; // 0xD0
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0xD8
	private UIHippoCrisisLobbyTeamInfoController m_TeamInfoController; // 0xE0
	private UIHippoCrisisRankIconController m_HippoCrisisRankIconController; // 0xE8
	private MHDHIJFMCHE m_GroupMode; // 0xF0
	private bool m_IsInGame; // 0xF4
	private uint m_PlayDelayCall; // 0xF8
	private uint m_AllReadyDelayCall; // 0xFC
	private bool m_UpdateAfterPurchase; // 0x100
	private bool m_AllReady; // 0x101
	private bool m_IsNeedPreStart; // 0x102
	private UIPopupMessageBoxController m_QuitDialog; // 0x108
	private GameObject m_RemindPlayShot; // 0x110
	private IEnumerator m_ResetReadyButtonCoroutine; // 0x118

	// Methods

	// RVA: 0x200AE90 Offset: 0x200AE90 VA: 0x200AE90
	public static ResourceID GetResourceID() { }

	// RVA: 0x200AF3C Offset: 0x200AF3C VA: 0x200AF3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x200C290 Offset: 0x200C290 VA: 0x200C290 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x200C350 Offset: 0x200C350 VA: 0x200C350 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x200C6C8 Offset: 0x200C6C8 VA: 0x200C6C8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x200C72C Offset: 0x200C72C VA: 0x200C72C
	private void OnRemindSuccess() { }

	// RVA: 0x200C8D0 Offset: 0x200C8D0 VA: 0x200C8D0
	private void OnGetRemind(int param) { }

	// RVA: 0x200CAC0 Offset: 0x200CAC0 VA: 0x200CAC0
	private void RefreshGroupLeaderView() { }

	// RVA: 0x200CD74 Offset: 0x200CD74 VA: 0x200CD74
	private void OnGroupNotReady() { }

	// RVA: 0x200D008 Offset: 0x200D008 VA: 0x200D008
	public void StopRemindAnim(bool flag) { }

	// RVA: 0x200D2A8 Offset: 0x200D2A8 VA: 0x200D2A8
	private void OnSelfNotReady() { }

	// RVA: 0x200D1EC Offset: 0x200D1EC VA: 0x200D1EC
	private void CancelPlayDelayCall() { }

	// RVA: 0x200D578 Offset: 0x200D578 VA: 0x200D578
	private void RefreshReadyState(GroupChangeAvailableMapsNtfContext ctx) { }

	// RVA: 0x200E010 Offset: 0x200E010 VA: 0x200E010
	private bool CheckIsMapAvailabe() { }

	// RVA: 0x200E0A0 Offset: 0x200E0A0 VA: 0x200E0A0
	private void RequestPlayAfterCreateGroup() { }

	// RVA: 0x200E25C Offset: 0x200E25C VA: 0x200E25C
	private void RefreshBtnTeamInfoView() { }

	// RVA: 0x200C054 Offset: 0x200C054 VA: 0x200C054
	private void UpdateGroupInfo() { }

	// RVA: 0x200EAE8 Offset: 0x200EAE8 VA: 0x200EAE8
	public void CloseGroupUI() { }

	// RVA: 0x200E2F0 Offset: 0x200E2F0 VA: 0x200E2F0
	private void UpdateSkillBtnState() { }

	// RVA: 0x200EE18 Offset: 0x200EE18 VA: 0x200EE18
	private void HideReadyEffect() { }

	// RVA: 0x200EE7C Offset: 0x200EE7C VA: 0x200EE7C
	private void RefreshReadyBtnStyle() { }

	// RVA: 0x200EFE0 Offset: 0x200EFE0 VA: 0x200EFE0
	private void OnGroupAllReadyStateChanged(bool allReady) { }

	// RVA: 0x200F0F0 Offset: 0x200F0F0 VA: 0x200F0F0
	private void RefreshStartBtn(bool showAllReady = false, bool showAllReadyTips = false) { }

	// RVA: 0x200F5C4 Offset: 0x200F5C4 VA: 0x200F5C4
	private void RefreshPreStartBtn() { }

	// RVA: 0x200D3A0 Offset: 0x200D3A0 VA: 0x200D3A0
	private void ShowReadyEffect(GroupEffectShow show) { }

	// RVA: 0x200F684 Offset: 0x200F684 VA: 0x200F684
	private void OnJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x200F6EC Offset: 0x200F6EC VA: 0x200F6EC
	private void OnLeaveNtf(GroupLeaveNtfContext ctx) { }

	// RVA: 0x200F754 Offset: 0x200F754 VA: 0x200F754
	private void OnGroupChangeNtf() { }

	// RVA: 0x200F7C4 Offset: 0x200F7C4 VA: 0x200F7C4
	private void OnServiceOff(int value) { }

	// RVA: 0x200FAA8 Offset: 0x200FAA8 VA: 0x200FAA8
	private void HandleLeaveNtf(int value) { }

	// RVA: 0x200FC24 Offset: 0x200FC24 VA: 0x200FC24
	private void OnGroupStartNtf(GroupStartNtfContext data) { }

	// RVA: 0x200FD68 Offset: 0x200FD68 VA: 0x200FD68
	private void OnGroupStopNtf(GroupStopNtfContext ctx) { }

	// RVA: 0x2010238 Offset: 0x2010238 VA: 0x2010238
	private void OnGroupReadyNtf(GroupReadyNtfContext ctx) { }

	// RVA: 0x201041C Offset: 0x201041C VA: 0x201041C
	private void OnQuitToSolo() { }

	// RVA: 0x201048C Offset: 0x201048C VA: 0x201048C
	private void OnCreateGroupFail() { }

	// RVA: 0x2010508 Offset: 0x2010508 VA: 0x2010508
	private void OnDismissNtf(GroupDismissNtfContext ctx) { }

	// RVA: 0x2010618 Offset: 0x2010618 VA: 0x2010618
	private void OnGroupQuit() { }

	// RVA: 0x2010728 Offset: 0x2010728 VA: 0x2010728
	private void NotInGroup() { }

	// RVA: 0x2010788 Offset: 0x2010788 VA: 0x2010788
	public void SetData(uint groupMode) { }

	// RVA: 0x20107F0 Offset: 0x20107F0 VA: 0x20107F0
	private void OnClickLeaveGroup() { }

	// RVA: 0x201087C Offset: 0x201087C VA: 0x201087C
	private void onLeaveBtnClick() { }

	// RVA: 0x200C204 Offset: 0x200C204 VA: 0x200C204
	private void OnMatchmakingHide() { }

	// RVA: 0x200C17C Offset: 0x200C17C VA: 0x200C17C
	private void OnMatchmakingShow() { }

	// RVA: 0x200CBC8 Offset: 0x200CBC8 VA: 0x200CBC8
	private void RefreshBtnView() { }

	// RVA: 0x2010D0C Offset: 0x2010D0C VA: 0x2010D0C
	private void GroupInfoSync() { }

	// RVA: 0x2010D78 Offset: 0x2010D78 VA: 0x2010D78
	private void GroupVoiceRejoin(GroupVoiceJoinContext ctx) { }

	// RVA: 0x2011014 Offset: 0x2011014 VA: 0x2011014
	public void SetPanelDepth(int depth) { }

	// RVA: 0x2011108 Offset: 0x2011108 VA: 0x2011108
	public void OnPlayBtnClick() { }

	// RVA: 0x201150C Offset: 0x201150C VA: 0x201150C
	public void OnPreStartBtnClick() { }

	// RVA: 0x20115CC Offset: 0x20115CC VA: 0x20115CC
	public void OnReadyBtnClick() { }

	// RVA: 0x2011630 Offset: 0x2011630 VA: 0x2011630
	private void OnHighPingExpire() { }

	// RVA: 0x200DA24 Offset: 0x200DA24 VA: 0x200DA24
	private void OnReady(bool manualClick) { }

	// RVA: 0x2011780 Offset: 0x2011780 VA: 0x2011780
	private void OnBtnTeamInfoClick() { }

	[IteratorStateMachine]
	// RVA: 0x2011694 Offset: 0x2011694 VA: 0x2011694
	private IEnumerator SetButtonCoolDown(UIButton btn, float delayTime) { }

	// RVA: 0x2011BA8 Offset: 0x2011BA8 VA: 0x2011BA8
	private void OnEnable() { }

	// RVA: 0x2011C50 Offset: 0x2011C50 VA: 0x2011C50
	private void PreStartCompleted() { }

	// RVA: 0x2011D04 Offset: 0x2011D04 VA: 0x2011D04 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2011E9C Offset: 0x2011E9C VA: 0x2011E9C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2011FE8 Offset: 0x2011FE8 VA: 0x2011FE8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2012080 Offset: 0x2012080 VA: 0x2012080
	private void <OnGroupNotReady>b__26_0() { }

	[CompilerGenerated]
	// RVA: 0x20120A8 Offset: 0x20120A8 VA: 0x20120A8
	private void <RefreshStartBtn>b__40_0() { }

	[CompilerGenerated]
	// RVA: 0x20120D4 Offset: 0x20120D4 VA: 0x20120D4
	private void <onLeaveBtnClick>b__58_0() { }

	[CompilerGenerated]
	// RVA: 0x20120F8 Offset: 0x20120F8 VA: 0x20120F8
	private void <onLeaveBtnClick>b__58_1() { }

	// RVA: 0x2012108 Offset: 0x2012108 VA: 0x2012108
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2012110 Offset: 0x2012110 VA: 0x2012110
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2012118 Offset: 0x2012118 VA: 0x2012118
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2012120 Offset: 0x2012120 VA: 0x2012120
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetButtonCoolDown>d__71 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16948
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delayTime; // 0x20
	public UIHippoCrisisLobbyGroupStartGameController <>4__this; // 0x28
	public UIButton btn; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2011B7C Offset: 0x2011B7C VA: 0x2011B7C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2012128 Offset: 0x2012128 VA: 0x2012128 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x201212C Offset: 0x201212C VA: 0x201212C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2012228 Offset: 0x2012228 VA: 0x2012228 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2012230 Offset: 0x2012230 VA: 0x2012230 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2012270 Offset: 0x2012270 VA: 0x2012270 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
