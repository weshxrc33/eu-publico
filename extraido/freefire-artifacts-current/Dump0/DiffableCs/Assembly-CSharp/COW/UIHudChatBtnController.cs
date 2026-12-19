// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudChatBtnController : UIBaseController // TypeDefIndex: 19313
{

	// Fields
	public const uint VISIBILITY_STATE_IIV1v1 = 268435456;
	public const uint VISIBILITY_STATE_GB_GPGulag = 268435456;
	public static float MaxDragDis; // 0x0
	private static float MaxDragDisSquare; // 0x4
	private static float QuickDragDis; // 0x8
	private static float QuickDragDisSquare; // 0xC
	private const string WeaponPoewerIconStar = "UI_WeaponPower_BG_Star";
	private const string ChatBubbleFist_IconSprite = "FF_UI_ingame_hud_Emoji_Fist";
	private const int MuteFlag_CD = 1;
	private const int MuteFlag_UGC = 2;
	private int m_MuteFlags; // 0xAC
	private UIHudChatBtnView m_View; // 0xB0
	private UIWidget m_Widget; // 0xB8
	private uint m_UpdateCDCallID; // 0xC0
	private float m_EndCDTime; // 0xC4
	private bool m_IsPressed; // 0xC8
	private bool m_IsFallbackDragging; // 0xC9
	private Vector3 m_FallbackDragStartPos; // 0xCC
	private Vector2 m_FallbackPressPos; // 0xD8
	private UICamera.MouseOrTouch m_FallbackTouch; // 0xE0
	private bool m_PressedForMenu; // 0xE8
	private bool m_PressedForRoulette; // 0xE9
	private bool m_CanShowMessageTips; // 0xEA
	private float m_PressTime; // 0xEC
	private Vector3 m_ChatBtnOriginalPos; // 0xF0
	private Vector3 m_ChatBtnStartPos; // 0xFC
	private Vector3 m_ChatBtnPressPos; // 0x108
	private Vector3 m_CurDirection; // 0x114
	private Camera m_Camera; // 0x120
	private bool m_RouletteSwitch; // 0x128
	private bool m_GlobalTouchEnd; // 0x129
	private float m_CurQuickChatCD; // 0x12C
	private bool m_InitLeaderboardIcon; // 0x130
	private UIHudChatBtnController.BubbleMode m_CurBubbleMode; // 0x134
	private uint m_BubbleAutoHideCallID; // 0x138
	private bool m_LeaderboardVisualCached; // 0x13C
	private string m_CachedLeaderboardIconName; // 0x140
	private string m_CachedLeaderboardStarName; // 0x148
	private bool m_LocalGiveMeFiveStickerPending; // 0x150

	// Methods

	// RVA: 0x2B45E38 Offset: 0x2B45E38 VA: 0x2B45E38
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B45EE4 Offset: 0x2B45EE4 VA: 0x2B45EE4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B47058 Offset: 0x2B47058 VA: 0x2B47058 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2B46F20 Offset: 0x2B46F20 VA: 0x2B46F20
	private void InitIsNewUI() { }

	// RVA: 0x2B470D0 Offset: 0x2B470D0 VA: 0x2B470D0 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x2B47320 Offset: 0x2B47320 VA: 0x2B47320 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2B47874 Offset: 0x2B47874 VA: 0x2B47874
	public UIWidget GetMaskContainer() { }

	// RVA: 0x2B478D4 Offset: 0x2B478D4 VA: 0x2B478D4
	private void OnMessageVisibleChange(bool visible) { }

	// RVA: 0x2B479E4 Offset: 0x2B479E4 VA: 0x2B479E4
	private void OnNewMessageReceived() { }

	// RVA: 0x2B47B10 Offset: 0x2B47B10 VA: 0x2B47B10
	private void ShowTutorialQuickChat() { }

	// RVA: 0x2B47BF8 Offset: 0x2B47BF8 VA: 0x2B47BF8
	private void InitLeaderboardTitleIcon() { }

	// RVA: 0x2B47E64 Offset: 0x2B47E64 VA: 0x2B47E64
	private void ShowLeaderboardTitleIcon() { }

	// RVA: 0x2B48680 Offset: 0x2B48680 VA: 0x2B48680
	private void OnRecvShowChatBubble(uint id) { }

	// RVA: 0x2B489D4 Offset: 0x2B489D4 VA: 0x2B489D4
	private void OnLocalGiveMeFiveStickerSent() { }

	// RVA: 0x2B48A54 Offset: 0x2B48A54 VA: 0x2B48A54
	private void OnRecvGiveMeFiveStickerResult(HudRecvGivemefiveStickerResultContext ctx) { }

	// RVA: 0x2B48C44 Offset: 0x2B48C44 VA: 0x2B48C44
	private bool IsLocalGiveMeFiveStickerResult(PMOEADFEIJL msg) { }

	// RVA: 0x2B487EC Offset: 0x2B487EC VA: 0x2B487EC
	private void ApplyChatBubbleVisual() { }

	// RVA: 0x2B482D8 Offset: 0x2B482D8 VA: 0x2B482D8
	private void ApplyLeaderboardVisual() { }

	// RVA: 0x2B48164 Offset: 0x2B48164 VA: 0x2B48164
	private void CacheLeaderboardVisualIfNeeded() { }

	// RVA: 0x2B48520 Offset: 0x2B48520 VA: 0x2B48520
	private void ScheduleAutoHide() { }

	// RVA: 0x2B47708 Offset: 0x2B47708 VA: 0x2B47708
	private void HideBubble() { }

	// RVA: 0x2B48EBC Offset: 0x2B48EBC VA: 0x2B48EBC
	private void OnLeaderboardTitleIconClick() { }

	// RVA: 0x2B491C8 Offset: 0x2B491C8 VA: 0x2B491C8
	private void OnTrySendQuickChat(HudTrySendQuickChatContext ctx) { }

	// RVA: 0x2B4955C Offset: 0x2B4955C VA: 0x2B4955C
	private void OnItemMarkEnterCD(UiItemmarkEnterCdContext ctx) { }

	// RVA: 0x2B49450 Offset: 0x2B49450 VA: 0x2B49450
	private void OnQuickChatStartCD() { }

	// RVA: 0x2B497D8 Offset: 0x2B497D8 VA: 0x2B497D8
	private void OnTextChatStartCD() { }

	// RVA: 0x2B49654 Offset: 0x2B49654 VA: 0x2B49654
	private void QuickChatStartCD() { }

	// RVA: 0x2B499E4 Offset: 0x2B499E4 VA: 0x2B499E4
	private void UpdateCDTime() { }

	// RVA: 0x2B49AF8 Offset: 0x2B49AF8 VA: 0x2B49AF8
	private void ResetCDTime() { }

	// RVA: 0x2B4989C Offset: 0x2B4989C VA: 0x2B4989C
	private void EnableChatBtn(bool enable, int muteFlag) { }

	// RVA: 0x2B49BD4 Offset: 0x2B49BD4 VA: 0x2B49BD4
	private void OnChatClick() { }

	// RVA: 0x2B49DD8 Offset: 0x2B49DD8 VA: 0x2B49DD8
	private void ResetChatBtn() { }

	// RVA: 0x2B49F28 Offset: 0x2B49F28 VA: 0x2B49F28
	private void UpdateAxisTouchingThroughArea(HudRouletteChatChangeControllerContext data) { }

	// RVA: 0x2B4A274 Offset: 0x2B4A274 VA: 0x2B4A274
	private void OnWeightChanged() { }

	// RVA: 0x2B4A330 Offset: 0x2B4A330 VA: 0x2B4A330
	private void OnRouletteGlobalTouchEnd(int value) { }

	// RVA: 0x2B4A3B0 Offset: 0x2B4A3B0 VA: 0x2B4A3B0
	private void OnPlayerDead(Player ctx) { }

	// RVA: 0x2B4A60C Offset: 0x2B4A60C VA: 0x2B4A60C
	private void OnSwitchObserver(ObserverSwitchContext ctx) { }

	// RVA: 0x2B4A4AC Offset: 0x2B4A4AC VA: 0x2B4A4AC
	private void ResetChatCtrl() { }

	// RVA: 0x2B4A880 Offset: 0x2B4A880 VA: 0x2B4A880
	private UserControlHandler GetChatUserControl() { }

	// RVA: 0x2B4AA14 Offset: 0x2B4AA14 VA: 0x2B4AA14
	private bool CanFallbackChatDrag() { }

	// RVA: 0x2B4AC3C Offset: 0x2B4AC3C VA: 0x2B4AC3C
	private void OnFallbackChatPress(GameObject go, bool isPressed) { }

	// RVA: 0x2B4AE4C Offset: 0x2B4AE4C VA: 0x2B4AE4C
	private void UpdateFallbackChatDrag() { }

	// RVA: 0x2B474C0 Offset: 0x2B474C0 VA: 0x2B474C0
	private void ResetFallbackChatDrag(bool sendChat = false) { }

	// RVA: 0x2B4B1E0 Offset: 0x2B4B1E0 VA: 0x2B4B1E0
	private void Update() { }

	// RVA: 0x2B4B938 Offset: 0x2B4B938 VA: 0x2B4B938
	public void OnUGCMute(bool mute) { }

	[IDTag(0)]
	// RVA: 0x2B46CC0 Offset: 0x2B46CC0 VA: 0x2B46CC0
	private void RefreshRedTipsView() { }

	[IDTag(1)]
	// RVA: 0x2B4B9AC Offset: 0x2B4B9AC VA: 0x2B4B9AC
	private void RefreshRedTipsView(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x2B4BA14 Offset: 0x2B4BA14 VA: 0x2B4BA14
	public void .ctor() { }

	// RVA: 0x2B4BB10 Offset: 0x2B4BB10 VA: 0x2B4BB10
	private static void .cctor() { }

	// RVA: 0x2B4BB64 Offset: 0x2B4BB64 VA: 0x2B4BB64
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B4BB6C Offset: 0x2B4BB6C VA: 0x2B4BB6C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2B4BB74 Offset: 0x2B4BB74 VA: 0x2B4BB74
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x2B4BB7C Offset: 0x2B4BB7C VA: 0x2B4BB7C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum BubbleMode // TypeDefIndex: 19312
{

	// Fields
	public int value__; // 0x0
	public const UIHudChatBtnController.BubbleMode None = 0;
	public const UIHudChatBtnController.BubbleMode LeaderboardTitle = 1;
	public const UIHudChatBtnController.BubbleMode ChatBubbleFist = 2;
}
