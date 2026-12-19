// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UICloseFriendController : UIBaseController, IUIModelDataChangeObserver, ITipsDelegate // TypeDefIndex: 20152
{

	// Fields
	public const float IntimacyAwardShowAwardPaddingX = 1.15;
	public const float VFXSkillShareAwardStayTime = 1;
	public const int BtnTableEachBtnWidth = 80;
	private UICloseFriendView m_View; // 0xB0
	private uint m_ShareSkillAwardLevel; // 0xB8
	private uint m_DelayCallId; // 0xBC
	private UIModelRelationShip m_RelationshipModel; // 0xC0
	private FriendAccountInfo m_CurrentInviteFriend; // 0xC8
	private RelationshipInfo m_CurrentRelationshipInfo; // 0xD0
	private RelationTypeInfoData m_ConfigRelationshipData; // 0xD8
	private Dictionary<uint, UIRelationshipRewardItemController> m_ItemList; // 0xE0
	private bool m_isDismissApplicant; // 0xE8
	private bool m_GroupBuildInCurPage; // 0xE9

	// Methods

	// RVA: 0x2F62034 Offset: 0x2F62034 VA: 0x2F62034
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F620E0 Offset: 0x2F620E0 VA: 0x2F620E0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2F62510 Offset: 0x2F62510 VA: 0x2F62510 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F632B0 Offset: 0x2F632B0 VA: 0x2F632B0
	public void UpdateCheckboxforNotify() { }

	// RVA: 0x2F63388 Offset: 0x2F63388 VA: 0x2F63388
	private void OnShowInviteWnd(UiShowRelationshipInviteSuccessContext param) { }

	// RVA: 0x2F6352C Offset: 0x2F6352C VA: 0x2F6352C
	private void OnClickSettingBtn() { }

	// RVA: 0x2F635AC Offset: 0x2F635AC VA: 0x2F635AC
	private void OnClickAnniversaryTips() { }

	// RVA: 0x2F63734 Offset: 0x2F63734 VA: 0x2F63734
	private void OnClickBtnSkillShareTip() { }

	// RVA: 0x2F6386C Offset: 0x2F6386C VA: 0x2F6386C
	private void OnNotifyCheckboxChange() { }

	// RVA: 0x2F63944 Offset: 0x2F63944 VA: 0x2F63944
	private void OnClickDescTips() { }

	// RVA: 0x2F63AAC Offset: 0x2F63AAC VA: 0x2F63AAC
	private void OnClickRequestBreakBtn() { }

	// RVA: 0x2F640D4 Offset: 0x2F640D4 VA: 0x2F640D4
	private void OnClickChatBtn() { }

	// RVA: 0x2F64234 Offset: 0x2F64234 VA: 0x2F64234
	private void OnClickRequestGroup() { }

	// RVA: 0x2F64668 Offset: 0x2F64668 VA: 0x2F64668
	private void OnShowRewardWnd(UiRelationshipOpenextrapreviewwndContext ctx) { }

	// RVA: 0x2F64A64 Offset: 0x2F64A64 VA: 0x2F64A64
	private void OnChooseFriend(FriendAccountInfo ctx) { }

	// RVA: 0x2F64D64 Offset: 0x2F64D64 VA: 0x2F64D64
	private void OnClickCallBackBtn() { }

	// RVA: 0x2F64E44 Offset: 0x2F64E44 VA: 0x2F64E44
	private void OnClickMaskBtn() { }

	// RVA: 0x2F64EC4 Offset: 0x2F64EC4 VA: 0x2F64EC4
	private void OnClickMaskBtn_2() { }

	// RVA: 0x2F64F44 Offset: 0x2F64F44 VA: 0x2F64F44
	private void OnClickBreakRelationshipBtn() { }

	// RVA: 0x2F65498 Offset: 0x2F65498 VA: 0x2F65498
	private void OnClickSendGift() { }

	// RVA: 0x2F6573C Offset: 0x2F6573C VA: 0x2F6573C
	private void OnClickInvite() { }

	// RVA: 0x2F66020 Offset: 0x2F66020 VA: 0x2F66020
	private void OnClickSelectFriend() { }

	// RVA: 0x2F661A4 Offset: 0x2F661A4 VA: 0x2F661A4
	private void OnClickInvitationList() { }

	// RVA: 0x2F66320 Offset: 0x2F66320 VA: 0x2F66320
	public void ShowContent(RelationshipInfo CurrentInfo) { }

	// RVA: 0x2F668C0 Offset: 0x2F668C0 VA: 0x2F668C0
	private void RefreshStateNone() { }

	// RVA: 0x2F66CBC Offset: 0x2F66CBC VA: 0x2F66CBC
	private void RefreshStateSent() { }

	// RVA: 0x2F672C4 Offset: 0x2F672C4 VA: 0x2F672C4
	private void RefreshStateAlreadyBe() { }

	// RVA: 0x2F67F6C Offset: 0x2F67F6C VA: 0x2F67F6C
	private void RefreshIntimacyState() { }

	// RVA: 0x2F67BE4 Offset: 0x2F67BE4 VA: 0x2F67BE4
	private void RefreshStateWaitBroken() { }

	// RVA: 0x2F69084 Offset: 0x2F69084 VA: 0x2F69084
	private void OnSkillShareReward() { }

	// RVA: 0x2F631A4 Offset: 0x2F631A4 VA: 0x2F631A4
	private void UpdateBtnSkillShareTip(bool showSkillShareTip) { }

	// RVA: 0x2F682A4 Offset: 0x2F682A4 VA: 0x2F682A4
	private void RefreshRewardList() { }

	// RVA: 0x2F69394 Offset: 0x2F69394 VA: 0x2F69394 Slot: 32
	protected override void OnUIDestory() { }

	[IteratorStateMachine]
	// RVA: 0x2F6928C Offset: 0x2F6928C VA: 0x2F6928C
	private IEnumerator StartProgressBarChange(float IntimacyMax) { }

	// RVA: 0x2F694C0 Offset: 0x2F694C0 VA: 0x2F694C0
	private void OnReceivedIntimacyRewards(List<CommonRewardItemInfo> rewardData) { }

	// RVA: 0x2F69664 Offset: 0x2F69664 VA: 0x2F69664 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F69BEC Offset: 0x2F69BEC VA: 0x2F69BEC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F69D08 Offset: 0x2F69D08 VA: 0x2F69D08 Slot: 58
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x2F69DE0 Offset: 0x2F69DE0 VA: 0x2F69DE0
	private void ClearChooseFriend() { }

	// RVA: 0x2F69EC8 Offset: 0x2F69EC8 VA: 0x2F69EC8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2F69F80 Offset: 0x2F69F80 VA: 0x2F69F80
	private void <RefreshStateWaitBroken>b__41_0() { }

	[CompilerGenerated]
	// RVA: 0x2F69FB8 Offset: 0x2F69FB8 VA: 0x2F69FB8
	private void <OnSkillShareReward>b__42_0() { }

	// RVA: 0x2F69FC0 Offset: 0x2F69FC0 VA: 0x2F69FC0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2F69FC8 Offset: 0x2F69FC8 VA: 0x2F69FC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F69FD0 Offset: 0x2F69FD0 VA: 0x2F69FD0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20147
{

	// Fields
	public static readonly UICloseFriendController.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__26_0; // 0x8
	public static Action <>9__47_0; // 0x10
	public static Converter<ExchangedAward, CommonRewardItemInfo> <>9__48_0; // 0x18

	// Methods

	// RVA: 0x2F69FD8 Offset: 0x2F69FD8 VA: 0x2F69FD8
	private static void .cctor() { }

	// RVA: 0x2F6A03C Offset: 0x2F6A03C VA: 0x2F6A03C
	public void .ctor() { }

	// RVA: 0x2F6A044 Offset: 0x2F6A044 VA: 0x2F6A044
	internal BaseItemInfo <OnShowRewardWnd>b__26_0(AwardDesc item) { }

	// RVA: 0x2F6A0CC Offset: 0x2F6A0CC VA: 0x2F6A0CC
	internal void <OnReceivedIntimacyRewards>b__47_0() { }

	// RVA: 0x2F6A1E4 Offset: 0x2F6A1E4 VA: 0x2F6A1E4
	internal CommonRewardItemInfo <OnDataChanged>b__48_0(ExchangedAward item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 20148
{

	// Fields
	public UICloseFriendController <>4__this; // 0x10
	public UISecondConfirmSmallContoller controller; // 0x18

	// Methods

	// RVA: 0x2F640CC Offset: 0x2F640CC VA: 0x2F640CC
	public void .ctor() { }

	// RVA: 0x2F6A1F0 Offset: 0x2F6A1F0 VA: 0x2F6A1F0
	internal void <OnClickRequestBreakBtn>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 20149
{

	// Fields
	public UICloseFriendController <>4__this; // 0x10
	public UISecondConfirmSmallContoller controller; // 0x18

	// Methods

	// RVA: 0x2F65490 Offset: 0x2F65490 VA: 0x2F65490
	public void .ctor() { }

	// RVA: 0x2F6A2A0 Offset: 0x2F6A2A0 VA: 0x2F6A2A0
	internal void <OnClickBreakRelationshipBtn>b__0() { }

	// RVA: 0x2F6A35C Offset: 0x2F6A35C VA: 0x2F6A35C
	internal void <OnClickBreakRelationshipBtn>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 20150
{

	// Fields
	public UICloseFriendController <>4__this; // 0x10
	public UISecondConfirmSmallContoller inviteConfirmCtrl; // 0x18

	// Methods

	// RVA: 0x2F66018 Offset: 0x2F66018 VA: 0x2F66018
	public void .ctor() { }

	// RVA: 0x2F6A418 Offset: 0x2F6A418 VA: 0x2F6A418
	internal void <OnClickInvite>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartProgressBarChange>d__46 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20151
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICloseFriendController <>4__this; // 0x20
	public float IntimacyMax; // 0x28
	private float <updateTime>5__2; // 0x2C
	private int <oldValue>5__3; // 0x30
	private uint <newValue>5__4; // 0x34
	private float <currentValue>5__5; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2F69494 Offset: 0x2F69494 VA: 0x2F69494
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2F6A4C0 Offset: 0x2F6A4C0 VA: 0x2F6A4C0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2F6A4C4 Offset: 0x2F6A4C4 VA: 0x2F6A4C4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2F6A644 Offset: 0x2F6A644 VA: 0x2F6A644 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2F6A64C Offset: 0x2F6A64C VA: 0x2F6A64C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2F6A68C Offset: 0x2F6A68C VA: 0x2F6A68C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
