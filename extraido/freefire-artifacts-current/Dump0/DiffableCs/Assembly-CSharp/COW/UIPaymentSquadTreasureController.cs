// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureController : UIPaymentController.PaymentTabContentController, IUIModelDataChangeObserver // TypeDefIndex: 16794
{

	// Fields
	private UIPaymentSquadTreasureView m_View; // 0xB0
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0xB8
	private List<UIPaymentSquadTreasureTeammateItemController> m_TeammateItemList; // 0xC0
	private UICountDownController m_CountDownCtrl; // 0xC8
	private UICountDownController m_TopupCountDownCtrl; // 0xD0
	private SquadTreasureSettingDesc m_SquadTreasureSetting; // 0xD8
	private UIModelClan m_ModelClan; // 0xE0
	private UIModelFriends m_ModelFriends; // 0xE8
	private UIPaymentSquadTreasureTeamListBoxController m_TeamListCtrl; // 0xF0
	private UIPaymentSquadTreasureFriendListBoxController m_FriendListCtrl; // 0xF8
	private ulong m_CurrentGroupId; // 0x100
	private ulong m_CurrentGroupInvitationId; // 0x108
	private uint m_CurFriendInvitionIndex; // 0x110
	private uint m_CurSortedTeamIndex; // 0x114
	private List<SortedTeamInfo> m_SortedTeamList; // 0x118
	private bool m_NeedResortTeams; // 0x120
	private List<UIPaymentSquadTreasureRewardItemController> m_RewardItemList; // 0x128
	private List<UIPaymentSquadTreasureTeammateItemController> m_FinishTopUpTeammateItemList; // 0x130
	private UITipsNormalController m_ClaimBtnTipsCtrl; // 0x138
	private UITipsNormalController m_TeamListTipsCtrl; // 0x140
	private uint m_PrivateTeamReminderDelayCall; // 0x148
	private bool m_IsShowingGuide; // 0x14C
	private bool m_NeedShowTakePhotoBubble; // 0x14D
	private uint m_TakePhotoBubbleDelayCall; // 0x150
	private const float TAKE_PHOTO_BUBBLE_DISPLAY_TIME = 5;
	private bool m_IsContentReady; // 0x154
	private AutoPopup m_SquadTreasurePopup; // 0x158
	private const float m_TopupFinishEffectTime = 1;
	private const float m_TopupFinishEffectDelayTime = 0.5;
	private uint m_TopupFinishEffectDelayCall; // 0x160
	private uint m_TopupFinishEffectCall; // 0x164
	private float m_FlyTime; // 0x168
	private float m_BurstTime; // 0x16C
	private uint m_AnimDelayCall; // 0x170
	private uint m_BurstVFXDelayCall; // 0x174
	private uint m_PlayOutVFXDelayCall; // 0x178
	private GameObject m_VFXObj; // 0x180
	private ResourceID m_VFXResId; // 0x188

	// Methods

	// RVA: 0x1F346EC Offset: 0x1F346EC VA: 0x1F346EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F347A0 Offset: 0x1F347A0 VA: 0x1F347A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F3583C Offset: 0x1F3583C VA: 0x1F3583C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1F35B88 Offset: 0x1F35B88 VA: 0x1F35B88 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1F35E4C Offset: 0x1F35E4C VA: 0x1F35E4C Slot: 57
	public override void RefreshContent() { }

	// RVA: 0x1F37DD8 Offset: 0x1F37DD8 VA: 0x1F37DD8
	public void OnJoinCurrentTeam() { }

	// RVA: 0x1F37FB8 Offset: 0x1F37FB8 VA: 0x1F37FB8
	private List<SortedTeamInfo> BuildSortedTeamList() { }

	// RVA: 0x1F36160 Offset: 0x1F36160 VA: 0x1F36160
	private void EnqueueSquadTreasurePopups() { }

	// RVA: 0x1F38A30 Offset: 0x1F38A30 VA: 0x1F38A30
	private void Update() { }

	// RVA: 0x1F38A98 Offset: 0x1F38A98 VA: 0x1F38A98
	private void InitTeammateItem(uint teammateNum) { }

	// RVA: 0x1F38C8C Offset: 0x1F38C8C VA: 0x1F38C8C
	private void InitRewardList(uint rewardNum) { }

	// RVA: 0x1F34B08 Offset: 0x1F34B08 VA: 0x1F34B08
	private void InitEvent() { }

	// RVA: 0x1F35268 Offset: 0x1F35268 VA: 0x1F35268
	private void InitView() { }

	// RVA: 0x1F35778 Offset: 0x1F35778 VA: 0x1F35778
	private void SetContentVisible(bool visible) { }

	// RVA: 0x1F35584 Offset: 0x1F35584 VA: 0x1F35584
	private void InitSortData() { }

	// RVA: 0x1F35640 Offset: 0x1F35640 VA: 0x1F35640
	private void InitBackgroundVFX() { }

	// RVA: 0x1F398E4 Offset: 0x1F398E4 VA: 0x1F398E4
	private void OnHelpBtnClick() { }

	// RVA: 0x1F399E8 Offset: 0x1F399E8 VA: 0x1F399E8
	private void OnProgressHelpBtnClick() { }

	// RVA: 0x1F39B14 Offset: 0x1F39B14 VA: 0x1F39B14
	private void OnBtnCopyTeamCodeClick() { }

	// RVA: 0x1F39D0C Offset: 0x1F39D0C VA: 0x1F39D0C
	private void OnBtnShareClick() { }

	// RVA: 0x1F39ED8 Offset: 0x1F39ED8 VA: 0x1F39ED8
	private void OnBtnExitClick() { }

	// RVA: 0x1F3A340 Offset: 0x1F3A340 VA: 0x1F3A340
	private void OnBtnConfigClick() { }

	// RVA: 0x1F3A56C Offset: 0x1F3A56C VA: 0x1F3A56C
	private void OnBtnJoinClick() { }

	// RVA: 0x1F3A6FC Offset: 0x1F3A6FC VA: 0x1F3A6FC
	private void OnBtnCountDownTipsClick() { }

	// RVA: 0x1F3AA00 Offset: 0x1F3AA00 VA: 0x1F3AA00
	private void OnBtnTakePhotoClick() { }

	// RVA: 0x1F3AC74 Offset: 0x1F3AC74 VA: 0x1F3AC74
	private void OpenSquadTreasureGroupPhoto() { }

	// RVA: 0x1F3932C Offset: 0x1F3932C VA: 0x1F3932C
	private void RefreshCountDown() { }

	// RVA: 0x1F3B648 Offset: 0x1F3B648 VA: 0x1F3B648
	private void RefreshTeammateIconShow() { }

	// RVA: 0x1F3B720 Offset: 0x1F3B720 VA: 0x1F3B720
	private void OnBtnTeamListClick() { }

	// RVA: 0x1F3BA74 Offset: 0x1F3BA74 VA: 0x1F3BA74
	public void OnBtnInviteClick() { }

	// RVA: 0x1F3BC18 Offset: 0x1F3BC18 VA: 0x1F3BC18
	private void OnBtnTopupClick() { }

	// RVA: 0x1F3BD74 Offset: 0x1F3BD74 VA: 0x1F3BD74
	private void OnBtnClaimRewardClick() { }

	// RVA: 0x1F3BA08 Offset: 0x1F3BA08 VA: 0x1F3BA08
	private ESquadTreasureTeamListType GetCurrentTeamListType() { }

	// RVA: 0x1F3BE4C Offset: 0x1F3BE4C VA: 0x1F3BE4C
	private void OnBtnCreateClick() { }

	// RVA: 0x1F36370 Offset: 0x1F36370 VA: 0x1F36370
	private void RefreshMyTeamView() { }

	// RVA: 0x1F36D3C Offset: 0x1F36D3C VA: 0x1F36D3C
	private void RefreshRecommendTeamView(ulong teamId) { }

	// RVA: 0x1F3765C Offset: 0x1F3765C VA: 0x1F3765C
	private void ShowEmptyView() { }

	// RVA: 0x1F3CEE8 Offset: 0x1F3CEE8 VA: 0x1F3CEE8
	private void RefreshRewardList(uint progress) { }

	[IDTag(1)]
	// RVA: 0x1F3CFD8 Offset: 0x1F3CFD8 VA: 0x1F3CFD8
	private void RefreshRewardProgress() { }

	[IDTag(0)]
	// RVA: 0x1F3D318 Offset: 0x1F3D318 VA: 0x1F3D318
	private void RefreshRewardProgress(int progress) { }

	// RVA: 0x1F3D168 Offset: 0x1F3D168 VA: 0x1F3D168
	private void RefreshRewardTeamNumberVFX(uint progress) { }

	// RVA: 0x1F3C918 Offset: 0x1F3C918 VA: 0x1F3C918
	private void RefreshButtonView(TopUpTeam teamInfo) { }

	// RVA: 0x1F3D4C4 Offset: 0x1F3D4C4 VA: 0x1F3D4C4
	private void RefreshTopupCountDown(ulong endTimestamp, bool isTopUpCompleted) { }

	// RVA: 0x1F3BFB4 Offset: 0x1F3BFB4 VA: 0x1F3BFB4
	private void RefreshTeamState(TopUpTeam teamInfo) { }

	// RVA: 0x1F3C600 Offset: 0x1F3C600 VA: 0x1F3C600
	private void RefreshTeammateView(TopUpTeam teamInfo) { }

	// RVA: 0x1F3DF04 Offset: 0x1F3DF04 VA: 0x1F3DF04
	private void RefreshSortedTeamList() { }

	// RVA: 0x1F36B80 Offset: 0x1F36B80 VA: 0x1F36B80
	private ulong GetDisplayTeamId() { }

	// RVA: 0x1F3DF80 Offset: 0x1F3DF80 VA: 0x1F3DF80
	private void OnBtnRefreshClick() { }

	// RVA: 0x1F3E20C Offset: 0x1F3E20C VA: 0x1F3E20C
	private void OnOpenInviteWnd() { }

	// RVA: 0x1F3A7D8 Offset: 0x1F3A7D8 VA: 0x1F3A7D8
	private void ShowJoinTeamWnd() { }

	// RVA: 0x1F37590 Offset: 0x1F37590 VA: 0x1F37590
	private void PlayRefreshEffect() { }

	// RVA: 0x1F36790 Offset: 0x1F36790 VA: 0x1F36790
	private void PlayTopUpFinishEffect() { }

	// RVA: 0x1F3E26C Offset: 0x1F3E26C VA: 0x1F3E26C
	private void PlayTopUpFinishEffectSequence(bool hasNewEffect) { }

	// RVA: 0x1F3E428 Offset: 0x1F3E428 VA: 0x1F3E428
	private void OnCloseTeammateNoticePopupWindow() { }

	// RVA: 0x1F3E68C Offset: 0x1F3E68C VA: 0x1F3E68C
	private bool CanClaimReward() { }

	// RVA: 0x1F3DAD8 Offset: 0x1F3DAD8 VA: 0x1F3DAD8
	private void RefreshClaimBtnState() { }

	// RVA: 0x1F3DBBC Offset: 0x1F3DBBC VA: 0x1F3DBBC
	private void RefreshTakePhotoBtnState(bool isTeamFull) { }

	// RVA: 0x1F3AAC8 Offset: 0x1F3AAC8 VA: 0x1F3AAC8
	private void HideTakePhotoBubble() { }

	// RVA: 0x1F3E728 Offset: 0x1F3E728 VA: 0x1F3E728
	private void ClearCountDown() { }

	// RVA: 0x1F36500 Offset: 0x1F36500 VA: 0x1F36500
	private void CheckTeamPrivateToPublicRemind() { }

	// RVA: 0x1F3E820 Offset: 0x1F3E820 VA: 0x1F3E820
	private bool NeedReminderForPrivateToPublic() { }

	// RVA: 0x1F3E93C Offset: 0x1F3E93C VA: 0x1F3E93C
	private void ExecuteFlyEffect() { }

	// RVA: 0x1F39638 Offset: 0x1F39638 VA: 0x1F39638
	private void InstantVFXObj() { }

	// RVA: 0x1F35A6C Offset: 0x1F35A6C VA: 0x1F35A6C
	private void DestroyVFXObj() { }

	// RVA: 0x1F362B8 Offset: 0x1F362B8 VA: 0x1F362B8
	private void CheckShowGuide() { }

	// RVA: 0x1F3EE1C Offset: 0x1F3EE1C VA: 0x1F3EE1C
	private void ShowStep1Guide() { }

	// RVA: 0x1F3EC50 Offset: 0x1F3EC50 VA: 0x1F3EC50
	private bool ShowStep2Guide() { }

	// RVA: 0x1F3F018 Offset: 0x1F3F018 VA: 0x1F3F018
	private void RefreshBubblesAfterGuide() { }

	// RVA: 0x1F379D0 Offset: 0x1F379D0 VA: 0x1F379D0
	private void CheckAutoPopupInvitationWnd() { }

	// RVA: 0x1F3F1F4 Offset: 0x1F3F1F4 VA: 0x1F3F1F4 Slot: 61
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F3F2E0 Offset: 0x1F3F2E0 VA: 0x1F3F2E0 Slot: 62
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F3FA40 Offset: 0x1F3FA40 VA: 0x1F3FA40
	private bool ShouldShowJoinButtonBubble() { }

	// RVA: 0x1F37AF4 Offset: 0x1F37AF4 VA: 0x1F37AF4
	private void UpdateJoinButtonBubble() { }

	// RVA: 0x1F3F8E0 Offset: 0x1F3F8E0 VA: 0x1F3F8E0
	private void ProcessAutoFindTopUpTeamResult(bool isSuccess) { }

	// RVA: 0x1F3FACC Offset: 0x1F3FACC VA: 0x1F3FACC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1F3FCB0 Offset: 0x1F3FCB0 VA: 0x1F3FCB0
	private void <RefreshCountDown>b__53_0() { }

	[CompilerGenerated]
	// RVA: 0x1F3FE14 Offset: 0x1F3FE14 VA: 0x1F3FE14
	private void <RefreshTopupCountDown>b__69_0() { }

	[CompilerGenerated]
	// RVA: 0x1F3FFC0 Offset: 0x1F3FFC0 VA: 0x1F3FFC0
	private void <RefreshTopupCountDown>b__69_1() { }

	[CompilerGenerated]
	// RVA: 0x1F3FFE0 Offset: 0x1F3FFE0 VA: 0x1F3FFE0
	private void <PlayTopUpFinishEffectSequence>b__83_0() { }

	[CompilerGenerated]
	// RVA: 0x1F401C8 Offset: 0x1F401C8 VA: 0x1F401C8
	private void <PlayTopUpFinishEffectSequence>b__83_1() { }

	[CompilerGenerated]
	// RVA: 0x1F40358 Offset: 0x1F40358 VA: 0x1F40358
	private void <RefreshTakePhotoBtnState>b__87_0() { }

	[CompilerGenerated]
	// RVA: 0x1F4035C Offset: 0x1F4035C VA: 0x1F4035C
	private void <CheckTeamPrivateToPublicRemind>b__90_0() { }

	[CompilerGenerated]
	// RVA: 0x1F403E4 Offset: 0x1F403E4 VA: 0x1F403E4
	private void <ExecuteFlyEffect>b__99_0() { }

	[CompilerGenerated]
	// RVA: 0x1F4041C Offset: 0x1F4041C VA: 0x1F4041C
	private void <ExecuteFlyEffect>b__99_1() { }

	[CompilerGenerated]
	// RVA: 0x1F406C4 Offset: 0x1F406C4 VA: 0x1F406C4
	private void <ExecuteFlyEffect>b__99_2() { }

	[CompilerGenerated]
	// RVA: 0x1F406F8 Offset: 0x1F406F8 VA: 0x1F406F8
	private void <ShowStep1Guide>b__103_0() { }

	[CompilerGenerated]
	// RVA: 0x1F40788 Offset: 0x1F40788 VA: 0x1F40788
	private void <ShowStep2Guide>b__104_0() { }

	// RVA: 0x1F407FC Offset: 0x1F407FC VA: 0x1F407FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F40804 Offset: 0x1F40804 VA: 0x1F40804
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1F4080C Offset: 0x1F4080C VA: 0x1F4080C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1F40814 Offset: 0x1F40814 VA: 0x1F40814
	public void <>iFixBaseProxy_RefreshContent() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16792
{

	// Fields
	public static readonly UIPaymentSquadTreasureController.<>c <>9; // 0x0
	public static Comparison<SortedTeamInfo> <>9__33_0; // 0x8
	public static Comparison<SquadTreasureAwardDesc> <>9__37_0; // 0x10
	public static Comparison<TopUpMember> <>9__71_0; // 0x18

	// Methods

	// RVA: 0x1F4081C Offset: 0x1F4081C VA: 0x1F4081C
	private static void .cctor() { }

	// RVA: 0x1F40880 Offset: 0x1F40880 VA: 0x1F40880
	public void .ctor() { }

	// RVA: 0x1F40888 Offset: 0x1F40888 VA: 0x1F40888
	internal int <BuildSortedTeamList>b__33_0(SortedTeamInfo a, SortedTeamInfo b) { }

	// RVA: 0x1F409C4 Offset: 0x1F409C4 VA: 0x1F409C4
	internal int <InitRewardList>b__37_0(SquadTreasureAwardDesc a, SquadTreasureAwardDesc b) { }

	// RVA: 0x1F409E8 Offset: 0x1F409E8 VA: 0x1F409E8
	internal int <RefreshTeammateView>b__71_0(TopUpMember a, TopUpMember b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_0 // TypeDefIndex: 16793
{

	// Fields
	public UIPaymentSquadTreasureTeamSecondConfirmWindowController confirmWnd; // 0x10
	public UIPaymentSquadTreasureController <>4__this; // 0x18

	// Methods

	// RVA: 0x1F40A14 Offset: 0x1F40A14 VA: 0x1F40A14
	public void .ctor() { }

	// RVA: 0x1F40A1C Offset: 0x1F40A1C VA: 0x1F40A1C
	internal void <OnBtnExitClick>b__0() { }

	// RVA: 0x1F40A88 Offset: 0x1F40A88 VA: 0x1F40A88
	internal void <OnBtnExitClick>b__1() { }
}
