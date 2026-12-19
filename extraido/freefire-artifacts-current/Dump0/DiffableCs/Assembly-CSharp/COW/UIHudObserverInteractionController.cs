// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudObserverInteractionController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21738
{

	// Fields
	private HMGPJFPFGNN m_TargetPlayerID; // 0xB0
	private ulong m_TargetUserID; // 0xC8
	private string m_LockRegion; // 0xD0
	private string m_TargetPlayerName; // 0xD8
	private float m_EmojiSendTime; // 0xE0
	private float m_TargetUserLikeEndTime; // 0xE4
	private float m_TargetUserRewardEndTime; // 0xE8
	private float m_TargetUserEmojiEndTime; // 0xEC
	private bool m_NeedFirstShowGift; // 0xF0
	private UIModelFriendObserve m_ModelFriendObserver; // 0xF8
	private bool m_CanShowSendWnd; // 0x100
	private bool m_IsFriendObserver; // 0x101
	private bool m_IsTargetFriend; // 0x102
	private bool m_IsTrackTeammateFriend; // 0x103
	private bool m_IsShowRewardBtn; // 0x104
	protected UIHudObserverInteractionView m_View; // 0x108
	private UIHudObserverRewardWndController m_ObserverRewardCtrl; // 0x110
	private const string CAN_ADD_FRIEND = "UI_Icon_Friend";
	private const string ALREADY_ADDED_FRIEND = "UI_Icon_Friend_02";
	private const string CAN_RESERVE = "FF_Icon_Ingame_Reservation";
	private Color RESERVING_COLOR; // 0x118
	private const string RESERVED = "FF_Icon_Ingame_Determine";
	private const string RESERVE_REJECTED = "FF_Icon_Ingame_Ban";
	private const string ALREADY_LIKED = "UI_icon_like_02";
	private Color NORMAL_LIKED_COLOR; // 0x128
	private const string HAVE_NOT_LIKED = "UI_icon_like";
	private UIAtlas m_LikeIconOriginAtlas; // 0x138
	private bool m_IsLikeInCd; // 0x140
	private bool m_IsRewardInCd; // 0x141
	private bool m_IsEmojiInCd; // 0x142
	private List<UIHudObserverStickerItem> observerStickerItems; // 0x148
	private Dictionary<ulong, float> m_PlayerLikeEndTime; // 0x150
	private Dictionary<ulong, float> m_PlayerRewardEndTime; // 0x158
	private UIHudObserverInteractionController.EObserverRewardState m_ObserverRewardState; // 0x160
	private ulong m_ReceiverPlayerID; // 0x168

	// Methods

	// RVA: 0x374501C Offset: 0x374501C VA: 0x374501C
	public static ResourceID GetResourceID() { }

	// RVA: 0x37450C8 Offset: 0x37450C8 VA: 0x37450C8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3745A28 Offset: 0x3745A28 VA: 0x3745A28 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3747290 Offset: 0x3747290 VA: 0x3747290 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37462AC Offset: 0x37462AC VA: 0x37462AC
	private void InitStaticAtlasSprites() { }

	// RVA: 0x3747368 Offset: 0x3747368 VA: 0x3747368
	private void SetObserverEmojiSprite(UISprite sprite, string resourceName) { }

	// RVA: 0x374529C Offset: 0x374529C VA: 0x374529C
	public void RefreshSomeUIVisable() { }

	// RVA: 0x3746D70 Offset: 0x3746D70 VA: 0x3746D70
	private void SetBtnRewardState() { }

	// RVA: 0x3747A48 Offset: 0x3747A48 VA: 0x3747A48
	internal void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x374853C Offset: 0x374853C VA: 0x374853C
	public void RefreshCD() { }

	// RVA: 0x3748590 Offset: 0x3748590 VA: 0x3748590
	private void Update() { }

	// RVA: 0x374807C Offset: 0x374807C VA: 0x374807C
	private void RefreshLikeCD() { }

	// RVA: 0x3747F9C Offset: 0x3747F9C VA: 0x3747F9C
	private void RefreshRewardCD() { }

	// RVA: 0x37489D8 Offset: 0x37489D8 VA: 0x37489D8
	public void OnOpenReviveUI(UiPveOpenReviveUiContext ctx) { }

	// RVA: 0x3748A48 Offset: 0x3748A48 VA: 0x3748A48
	private void OnObserverReward(UiObserverIngameReceiveRewardContext ctx) { }

	// RVA: 0x3748CB0 Offset: 0x3748CB0 VA: 0x3748CB0
	private void OnRewardFailed() { }

	// RVA: 0x3748BB4 Offset: 0x3748BB4 VA: 0x3748BB4
	private void ShowRewardSuccessView(uint rewardID) { }

	// RVA: 0x37476C0 Offset: 0x37476C0 VA: 0x37476C0
	private void RefreshRewardBtnView() { }

	// RVA: 0x3748D18 Offset: 0x3748D18 VA: 0x3748D18
	private bool CheckIsLastSendReward() { }

	// RVA: 0x3747538 Offset: 0x3747538 VA: 0x3747538
	private void UpdateRewardState() { }

	// RVA: 0x3746A50 Offset: 0x3746A50 VA: 0x3746A50
	private void RefreshLikeBtn() { }

	// RVA: 0x3748E6C Offset: 0x3748E6C VA: 0x3748E6C
	private void SetDefaultLikeIcon(string spriteName) { }

	// RVA: 0x3748124 Offset: 0x3748124 VA: 0x3748124
	private void RefreshFriendIcon() { }

	// RVA: 0x3748F70 Offset: 0x3748F70 VA: 0x3748F70
	private void OnLikeClick() { }

	// RVA: 0x374926C Offset: 0x374926C VA: 0x374926C
	private void PlayLikeVfx() { }

	// RVA: 0x37495BC Offset: 0x37495BC VA: 0x37495BC
	private void OnAddFriendOrReserveClick() { }

	// RVA: 0x374997C Offset: 0x374997C VA: 0x374997C
	private void SendReward() { }

	// RVA: 0x3749A7C Offset: 0x3749A7C VA: 0x3749A7C
	private void OnRewardClick() { }

	// RVA: 0x374A1F4 Offset: 0x374A1F4 VA: 0x374A1F4
	private void OnReportCheatSent(UiReportCheatSentContext ctx) { }

	// RVA: 0x374A2F4 Offset: 0x374A2F4 VA: 0x374A2F4
	private void onReportClick() { }

	// RVA: 0x3746410 Offset: 0x3746410 VA: 0x3746410
	private void InitEmojiAndGiftTable() { }

	// RVA: 0x374A50C Offset: 0x374A50C VA: 0x374A50C
	private void OnEmojiClick() { }

	// RVA: 0x374AC40 Offset: 0x374AC40 VA: 0x374AC40
	private void OnEmojiSend(string resName, uint sendType) { }

	// RVA: 0x374B054 Offset: 0x374B054 VA: 0x374B054
	public void HideRewardWnd() { }

	// RVA: 0x3749FBC Offset: 0x3749FBC VA: 0x3749FBC
	public void StickerHide() { }

	// RVA: 0x37457D0 Offset: 0x37457D0 VA: 0x37457D0
	private void ReSetEmoji() { }

	// RVA: 0x374B140 Offset: 0x374B140 VA: 0x374B140
	private void OnShowEmojiGuide(int value) { }

	// RVA: 0x374B244 Offset: 0x374B244 VA: 0x374B244
	private void OnObserverGroupInviteRefused(GroupRefuseNtfContext data) { }

	// RVA: 0x374B384 Offset: 0x374B384 VA: 0x374B384 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x374B53C Offset: 0x374B53C VA: 0x374B53C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x374B6BC Offset: 0x374B6BC VA: 0x374B6BC
	private void RefreshView() { }

	// RVA: 0x374B718 Offset: 0x374B718 VA: 0x374B718
	public void .ctor() { }

	// RVA: 0x374B894 Offset: 0x374B894 VA: 0x374B894
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x374B89C Offset: 0x374B89C VA: 0x374B89C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x374B8A4 Offset: 0x374B8A4 VA: 0x374B8A4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EObserverRewardState // TypeDefIndex: 21737
{

	// Fields
	public int value__; // 0x0
	public const UIHudObserverInteractionController.EObserverRewardState None = 0;
	public const UIHudObserverInteractionController.EObserverRewardState Normal = 1;
	public const UIHudObserverInteractionController.EObserverRewardState BeginObserverdCannotAccept = 2;
	public const UIHudObserverInteractionController.EObserverRewardState GameLimit = 3;
	public const UIHudObserverInteractionController.EObserverRewardState DayLimit = 4;
}
