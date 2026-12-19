// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisLobbyController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 16941
{

	// Fields
	private UIHippoCrisisLobbyView m_View; // 0x128
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x130
	private UIModelUser m_ModelUser; // 0x138
	private UIModelActivity m_ModelActivity; // 0x140
	private UIModelChat m_ModelChat; // 0x148
	private UIModelGroup m_ModelGroup; // 0x150
	private UIModelInventory m_ModelInventory; // 0x158
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x160
	private UIModelAvatar m_ModelAvatar; // 0x168
	private UIModelCollection m_ModelCollection; // 0x170
	private uint m_NoticeRecruitDelayCallID; // 0x178
	private UILobbyV2InviteGroupBoxController m_InviteBox; // 0x180
	private UILobbyV2ResidentFriendListController m_ResidentFriendListCtrl; // 0x188
	private UIHippoCrisisLobbyMissionPanelController m_MissionPanelCtrl; // 0x190
	private UIHippoCrisisLobbyEquipmentController m_EquipmentCtrl; // 0x198
	private UIHippoCrisisLobbyStartGameController m_StartGameCtrl; // 0x1A0
	private UIHippoCrisisCommonTopCurrencyController m_TopCurrencyCtrl; // 0x1A8
	private uint m_MessageDispearCallID; // 0x1B0
	private int m_MessageLabelOrigWidth; // 0x1B4
	private const string SHOWEDRULEEFFECT = "ShowedRuleEffect";

	// Methods

	// RVA: 0x1FCDD18 Offset: 0x1FCDD18 VA: 0x1FCDD18
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FCDDC4 Offset: 0x1FCDDC4 VA: 0x1FCDDC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FCEA3C Offset: 0x1FCEA3C VA: 0x1FCEA3C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1FCF94C Offset: 0x1FCF94C VA: 0x1FCF94C Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x1FCF5FC Offset: 0x1FCF5FC VA: 0x1FCF5FC
	private void StartGuide() { }

	// RVA: 0x1FCF9AC Offset: 0x1FCF9AC VA: 0x1FCF9AC Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1FCFBB0 Offset: 0x1FCFBB0 VA: 0x1FCFBB0 Slot: 28
	protected override void OnUIOpen() { }

	[IteratorStateMachine]
	// RVA: 0x1FD000C Offset: 0x1FD000C VA: 0x1FD000C
	private IEnumerator DelayCreateResidentFriendList() { }

	// RVA: 0x1FCF05C Offset: 0x1FCF05C VA: 0x1FCF05C
	private void CreateResidentFriendList() { }

	// RVA: 0x1FD00C0 Offset: 0x1FD00C0 VA: 0x1FD00C0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1FD0254 Offset: 0x1FD0254 VA: 0x1FD0254 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1FD031C Offset: 0x1FD031C VA: 0x1FD031C
	public void OpenInviteGroupBox(GroupInviteMemberType defaultInviteType = 0) { }

	// RVA: 0x1FD04A0 Offset: 0x1FD04A0 VA: 0x1FD04A0
	public void CloseInviteBoxWithUIEffect() { }

	// RVA: 0x1FCF1FC Offset: 0x1FCF1FC VA: 0x1FCF1FC
	private void RefreshTailorEffect() { }

	// RVA: 0x1FD0578 Offset: 0x1FD0578 VA: 0x1FD0578
	private void RefreshLatestMessage() { }

	// RVA: 0x1FCF340 Offset: 0x1FCF340 VA: 0x1FCF340
	private void OnRefreshGroupModeUI() { }

	// RVA: 0x1FD0AA4 Offset: 0x1FD0AA4 VA: 0x1FD0AA4
	private void OnGroupEnter(bool flag) { }

	// RVA: 0x1FD0B08 Offset: 0x1FD0B08 VA: 0x1FD0B08
	private void OnGroupQuit() { }

	// RVA: 0x1FD0B64 Offset: 0x1FD0B64 VA: 0x1FD0B64
	private void RefreshNoticeRecruitState() { }

	// RVA: 0x1FD0848 Offset: 0x1FD0848 VA: 0x1FD0848
	private void OnGroupStateChange(bool inTeam) { }

	// RVA: 0x1FCF3B4 Offset: 0x1FCF3B4 VA: 0x1FCF3B4
	private void OnChatGroupInfoChange() { }

	// RVA: 0x1FD0DA8 Offset: 0x1FD0DA8 VA: 0x1FD0DA8
	private void OnChatRecruitBtnClick() { }

	// RVA: 0x1FD0F38 Offset: 0x1FD0F38 VA: 0x1FD0F38
	public void OnRecruitTeammateBtnClick() { }

	// RVA: 0x1FD1090 Offset: 0x1FD1090 VA: 0x1FD1090
	private void OnChatBtnClick() { }

	// RVA: 0x1FD13A0 Offset: 0x1FD13A0 VA: 0x1FD13A0
	private void OnChatMessageBtnClick() { }

	// RVA: 0x1FD15A8 Offset: 0x1FD15A8 VA: 0x1FD15A8
	private void OnFastSendGiftBtnClick() { }

	// RVA: 0x1FD19F8 Offset: 0x1FD19F8 VA: 0x1FD19F8
	private void OnChatMessageLabelScrollFinish() { }

	// RVA: 0x1FD1AFC Offset: 0x1FD1AFC VA: 0x1FD1AFC
	private void OnInviteClick() { }

	// RVA: 0x1FD1C70 Offset: 0x1FD1C70 VA: 0x1FD1C70
	private void OnInventoryBtnClick() { }

	// RVA: 0x1FD1DD4 Offset: 0x1FD1DD4 VA: 0x1FD1DD4
	private void OnMarketBtnClick() { }

	// RVA: 0x1FD1F38 Offset: 0x1FD1F38 VA: 0x1FD1F38
	private void OnLeaderboardBtnClick() { }

	// RVA: 0x1FD20D0 Offset: 0x1FD20D0 VA: 0x1FD20D0
	private void OnGoToLobbyBtnClick() { }

	// RVA: 0x1FD2250 Offset: 0x1FD2250 VA: 0x1FD2250
	private void OnRuleBtnClick() { }

	// RVA: 0x1FD2440 Offset: 0x1FD2440 VA: 0x1FD2440
	private void OnCloseBtnClick() { }

	// RVA: 0x1FD282C Offset: 0x1FD282C VA: 0x1FD282C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1FD2890 Offset: 0x1FD2890 VA: 0x1FD2890 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1FD2CD4 Offset: 0x1FD2CD4 VA: 0x1FD2CD4 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1FD2EB0 Offset: 0x1FD2EB0 VA: 0x1FD2EB0 Slot: 75
	public override bool IgnoreEsc() { }

	// RVA: 0x1FD2F80 Offset: 0x1FD2F80 VA: 0x1FD2F80
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1FD3008 Offset: 0x1FD3008 VA: 0x1FD3008
	private void <RefreshNoticeRecruitState>b__38_0() { }

	[CompilerGenerated]
	// RVA: 0x1FD3034 Offset: 0x1FD3034 VA: 0x1FD3034
	private void <OnCloseBtnClick>b__53_0() { }

	// RVA: 0x1FD31D4 Offset: 0x1FD31D4 VA: 0x1FD31D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FD31DC Offset: 0x1FD31DC VA: 0x1FD31DC
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1FD31E4 Offset: 0x1FD31E4 VA: 0x1FD31E4
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x1FD31EC Offset: 0x1FD31EC VA: 0x1FD31EC
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1FD31F4 Offset: 0x1FD31F4 VA: 0x1FD31F4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1FD31FC Offset: 0x1FD31FC VA: 0x1FD31FC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1FD3204 Offset: 0x1FD3204 VA: 0x1FD3204
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1FD320C Offset: 0x1FD320C VA: 0x1FD320C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1FD3214 Offset: 0x1FD3214 VA: 0x1FD3214
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16939
{

	// Fields
	public static readonly UIHippoCrisisLobbyController.<>c <>9; // 0x0
	public static Converter<GroupMemberInfo, FriendInfo> <>9__45_0; // 0x8

	// Methods

	// RVA: 0x2006094 Offset: 0x2006094 VA: 0x2006094
	private static void .cctor() { }

	// RVA: 0x20060F8 Offset: 0x20060F8 VA: 0x20060F8
	public void .ctor() { }

	// RVA: 0x2006100 Offset: 0x2006100 VA: 0x2006100
	internal FriendInfo <OnFastSendGiftBtnClick>b__45_0(GroupMemberInfo teammate) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayCreateResidentFriendList>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16940
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHippoCrisisLobbyController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x200610C Offset: 0x200610C VA: 0x200610C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2006138 Offset: 0x2006138 VA: 0x2006138 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x200613C Offset: 0x200613C VA: 0x200613C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x20061C0 Offset: 0x20061C0 VA: 0x20061C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x20061C8 Offset: 0x20061C8 VA: 0x20061C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2006208 Offset: 0x2006208 VA: 0x2006208 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
