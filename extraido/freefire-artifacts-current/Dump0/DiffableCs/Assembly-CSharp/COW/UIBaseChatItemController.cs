// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBaseChatItemController : UIBaseController // TypeDefIndex: 19832
{

	// Fields
	protected BaseChatMessageView LeftView; // 0xB0
	protected UIButton headbtnleft; // 0xB8
	protected UIButton LeftContentBtn; // 0xC0
	protected BaseChatMessageView RightView; // 0xC8
	protected UIButton headbtn; // 0xD0
	protected UIButton RightContentBtn; // 0xD8
	protected Transform TipsTrans; // 0xE0
	protected MessageInfo m_Data; // 0xE8
	private float defaultLeftViewOffset; // 0xF0
	private float defaultRightViewOffset; // 0xF4
	private float defaultItemWidth; // 0xF8
	private float defaultViewYAxis; // 0xFC
	private float changeViewYAxis; // 0x100
	private float defaultTable2ItemWidth; // 0x104
	private UIBigEventChatMsgItemController m_LeftBigEventMsgItemCtrl; // 0x108
	private UIBigEventChatMsgItemController m_RightBigEventMsgItemCtrl; // 0x110
	private UILuckyBuffMsgBannerController m_LeftLuckyBuffMsgBannerCtrl; // 0x118
	private UILuckyBuffMsgBannerController m_RightLuckyBuffMsgBannerCtrl; // 0x120
	private UIEVOGunShareBannerController m_LeftEVOGunShareBannerCtrl; // 0x128
	private UIEVOGunShareBannerController m_RightEVOGunShareBannerCtrl; // 0x130
	private UIPaymentSquadTreasureInviteItemDetailController m_LeftSquadTreasureTeamShareCtrl; // 0x138
	private UIPaymentSquadTreasureInviteItemDetailController m_RightSquadTreasureTeamShareCtrl; // 0x140
	private UIRelayMartDiscountCodeShareItemDetailController m_LeftRelayMartDiscountCodeShareItemDetailCtrl; // 0x148
	private UIRelayMartDiscountCodeShareItemDetailController m_RightRelayMartDiscountCodeShareItemDetailCtrl; // 0x150
	private UIPrimeShareClothesBannerController m_LeftPrimeSetShareBannerCtrl; // 0x158
	private UIClanTrendMemberTrendController m_RightClanTrendCtrl; // 0x160
	private UIClanTrendMemberTrendController m_LeftClanTrendCtrl; // 0x168
	private UIUGCMapShareBannerController m_LeftUGCMapShareBannerCtrl; // 0x170
	private UIUGCMapShareBannerController m_RightUGCMapShareBannerCtrl; // 0x178
	private UIHUDShareBannerController m_LeftHUDShareBannerCtrl; // 0x180
	private UIHUDShareBannerController m_RightHUDShareBannerCtrl; // 0x188
	private UIChatMessageItemRoomInviteController m_LeftRoomInviteCtrl; // 0x190
	private UIChatMessageItemRoomInviteController m_RightRoomInviteCtrl; // 0x198
	private UIChatMessageItemRoomWinRateController m_LeftRoomWinRateCtrl; // 0x1A0
	private UIChatMessageItemRoomWinRateController m_RightRoomWinRateCtrl; // 0x1A8
	private UIChatRoomRuleChangeItemController m_LeftRoomRuleCtrl; // 0x1B0
	private UIChatRoomRuleChangeItemController m_RightRoomRuleCtrl; // 0x1B8
	private UIChatMessageItemNewBieQuizController m_LeftItemNewBieQuizCtrl; // 0x1C0
	private UIChatMessageItemNewbieTopRankController m_LeftItemNewbieTopRankCtrl; // 0x1C8
	private UIChatMessageItemTipsController m_ChatMessageItemTipsController; // 0x1D0
	protected Transform LeftFastMsgTrans; // 0x1D8
	protected Transform RightFastMsgTrans; // 0x1E0
	private UIChatMessageItemClanInviteController m_LeftItemClanInviteCtrl; // 0x1E8
	private UIChatMessageItemClanInviteController m_RightItemClanInviteCtrl; // 0x1F0
	private UIChatMessageItemClanGroupInviteController m_LeftItemClanGroupInviteCtrl; // 0x1F8
	private UIChatMessageItemClanGroupInviteController m_RightItemClanGroupInviteCtrl; // 0x200
	private UIChatMessageItemNewGroupInviteController m_LeftItemNewGroupInviteCtrl; // 0x208
	private UIChatMessageItemNewGroupInviteController m_RightItemNewGroupInviteCtrl; // 0x210
	private UIChatMessageItemChampionshipTeamInviteController m_LeftItemChampionshipTeamInviteCtrl; // 0x218
	private UIChatMessageItemChampionshipTeamInviteController m_RightItemChampionshipTeamInviteCtrl; // 0x220
	private UIChatMessageItemCupMatchTeamInviteController m_LeftItemCupMatchTeamInviteCtrl; // 0x228
	private UIChatMessageItemCupMatchTeamInviteController m_RightItemCupMatchTeamInviteCtrl; // 0x230
	private UIPrivilegeIconController m_PrivilegeIconControllerLeft; // 0x238
	private UIPrivilegeIconController m_PrivilegeIconControllerRight; // 0x240
	protected EChatInterfaceType InterfaceType; // 0x248

	// Properties
	public Bounds bounds { get; }
	public MessageInfo Data { get; }

	// Methods

	// RVA: 0x2D88760 Offset: 0x2D88760 VA: 0x2D88760
	public Bounds get_bounds() { }

	// RVA: 0x2D88460 Offset: 0x2D88460 VA: 0x2D88460
	public MessageInfo get_Data() { }

	// RVA: 0x2D887DC Offset: 0x2D887DC VA: 0x2D887DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D88B94 Offset: 0x2D88B94 VA: 0x2D88B94 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D88BF8 Offset: 0x2D88BF8 VA: 0x2D88BF8 Slot: 56
	protected virtual EChannel.ChannelType GetParentChannelType() { }

	// RVA: 0x2D88C58 Offset: 0x2D88C58 VA: 0x2D88C58
	protected void OnHeadBtnClick() { }

	// RVA: 0x2D891D0 Offset: 0x2D891D0 VA: 0x2D891D0 Slot: 57
	public virtual void OpenIteractionPanel(InteractionPopUtil.UIInteractionPoptype PopType, string region) { }

	// RVA: 0x2D8928C Offset: 0x2D8928C VA: 0x2D8928C
	private void SetMessageUI(BaseChatMessageView view, bool showState) { }

	// RVA: 0x2D89340 Offset: 0x2D89340 VA: 0x2D89340 Slot: 58
	public virtual void SetUIData(MessageInfo info, Transform parent) { }

	// RVA: 0x2D8C61C Offset: 0x2D8C61C VA: 0x2D8C61C
	private void InitItemState() { }

	// RVA: 0x2D8D778 Offset: 0x2D8D778 VA: 0x2D8D778
	public void AdjustChatTable2Layout(BaseChatMessageView view, bool showState, bool isSelf) { }

	// RVA: 0x2D8DB68 Offset: 0x2D8DB68 VA: 0x2D8DB68 Slot: 59
	public virtual void UpdateProfileInfo() { }

	// RVA: 0x2D8DDAC Offset: 0x2D8DDAC VA: 0x2D8DDAC
	private void OnGoposBtnlick() { }

	// RVA: 0x2D8DF48 Offset: 0x2D8DF48 VA: 0x2D8DF48 Slot: 60
	protected virtual void OnResendBtnClick() { }

	// RVA: 0x2D8E000 Offset: 0x2D8E000 VA: 0x2D8E000 Slot: 61
	protected virtual void OnClickJoin() { }

	// RVA: 0x2D8E0BC Offset: 0x2D8E0BC VA: 0x2D8E0BC
	protected void OnContentClick() { }

	// RVA: 0x2D8E734 Offset: 0x2D8E734 VA: 0x2D8E734
	private void GoToReportBoard(object content) { }

	// RVA: 0x2D8CE34 Offset: 0x2D8CE34 VA: 0x2D8CE34
	private void SetFastMessageContainerActive(bool isLeft, UIBaseChatItemController.FastMessageContainer activeContainer) { }

	// RVA: 0x2D8D58C Offset: 0x2D8D58C VA: 0x2D8D58C
	private int GetMaxPanelDepth() { }

	// RVA: 0x2D8D99C Offset: 0x2D8D99C VA: 0x2D8D99C
	private float GetMessageListPanelWidth() { }

	// RVA: 0x2D8EBE4 Offset: 0x2D8EBE4 VA: 0x2D8EBE4
	protected EChatInterfaceType GetParentInterfaceType() { }

	// RVA: 0x2D8ED70 Offset: 0x2D8ED70 VA: 0x2D8ED70
	protected static void CopyToClipBoard(object content) { }

	// RVA: 0x2D8EF98 Offset: 0x2D8EF98 VA: 0x2D8EF98
	public void SetInterfaceType(EChatInterfaceType type) { }

	// RVA: 0x2D8CBF0 Offset: 0x2D8CBF0 VA: 0x2D8CBF0
	private void TrySetPrivilegeIcon(MessageInfo info, BaseChatMessageView currentView, bool isLeft = false) { }

	// RVA: 0x2D8F000 Offset: 0x2D8F000 VA: 0x2D8F000
	private void SetPrivilegeIcon(uint mainType, uint subType, BaseChatMessageView currentView, bool isLeft = false) { }

	// RVA: 0x2D8F4C0 Offset: 0x2D8F4C0 VA: 0x2D8F4C0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2D8F54C Offset: 0x2D8F54C VA: 0x2D8F54C
	private bool <OnHeadBtnClick>b__63_0(ClanMember temp) { }

	[CompilerGenerated]
	// RVA: 0x2D8F584 Offset: 0x2D8F584 VA: 0x2D8F584
	private bool <OnHeadBtnClick>b__63_1(ClanMember temp) { }

	// RVA: 0x2D8F5BC Offset: 0x2D8F5BC VA: 0x2D8F5BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D8F5C4 Offset: 0x2D8F5C4 VA: 0x2D8F5C4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum FastMessageContainer // TypeDefIndex: 19831
{

	// Fields
	public int value__; // 0x0
	public const UIBaseChatItemController.FastMessageContainer None = 0;
	public const UIBaseChatItemController.FastMessageContainer LuckyBuff = 1;
	public const UIBaseChatItemController.FastMessageContainer EvoGunShare = 2;
	public const UIBaseChatItemController.FastMessageContainer ClanTrend = 3;
	public const UIBaseChatItemController.FastMessageContainer UGCMapShare = 4;
	public const UIBaseChatItemController.FastMessageContainer HUDShare = 5;
	public const UIBaseChatItemController.FastMessageContainer PrimeSetShare = 6;
	public const UIBaseChatItemController.FastMessageContainer SquadTreasureTeamShare = 7;
	public const UIBaseChatItemController.FastMessageContainer RelayMartDiscountCodeShare = 8;
}
