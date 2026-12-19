// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudFriendAddController : UIBaseController // TypeDefIndex: 19316
{

	// Fields
	private UIHudFriendaddView m_View; // 0xB0
	private UIBaseProfileInfoController m_Profile; // 0xB8
	private HMGPJFPFGNN m_PlayerId; // 0xC0
	private ulong m_BindAccountID; // 0xD8
	private string m_nickName; // 0xE0
	private bool m_IsFriend; // 0xE8
	private HashSet<ulong> m_ReportedID; // 0xF0
	private bool IsMute; // 0xF8
	private Vector3 m_VoicePos; // 0xFC
	private string m_LockRegion; // 0x108
	private bool m_IsWishContainerOpen; // 0x110
	private bool m_IsStickerContainerOpen; // 0x111
	private UIHudCabinWaitingWishController m_HudCabinWaitingWishController; // 0x118
	private UIHudCabinWaitingStickerController m_HudCabinWaitingStickerController; // 0x120
	private float m_AutoHideTimeSec; // 0x128
	private UIRightReigonClickMask m_ClickMask; // 0x130
	private int m_CachedTime; // 0x138
	private UIHudHighlightTargetPlayerController m_HighlightTargetPlayerController; // 0x140
	private float m_TimerStart; // 0x148
	private int m_LastTimerValue; // 0x14C
	private UIModelMatch m_ModelMatch; // 0x150
	private EInGameFriendAddType m_InGameFriendAddType; // 0x158
	private uint m_ID; // 0x15C

	// Properties
	public EInGameFriendAddType InGameFriendAddType { get; }
	private bool IsReportedSuccess { get; }
	private bool UseLowProfileInfo { get; }

	// Methods

	// RVA: 0x2B4C324 Offset: 0x2B4C324 VA: 0x2B4C324
	public EInGameFriendAddType get_InGameFriendAddType() { }

	// RVA: 0x2B4C37C Offset: 0x2B4C37C VA: 0x2B4C37C
	private bool get_IsReportedSuccess() { }

	// RVA: 0x2B4C42C Offset: 0x2B4C42C VA: 0x2B4C42C
	private bool get_UseLowProfileInfo() { }

	// RVA: 0x2B4C4DC Offset: 0x2B4C4DC VA: 0x2B4C4DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B4C588 Offset: 0x2B4C588 VA: 0x2B4C588 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B4CDF8 Offset: 0x2B4CDF8 VA: 0x2B4CDF8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2B4CE78 Offset: 0x2B4CE78 VA: 0x2B4CE78
	private void Update() { }

	// RVA: 0x2B4D00C Offset: 0x2B4D00C VA: 0x2B4D00C
	private void UpdateTimer() { }

	// RVA: 0x2B4D1E4 Offset: 0x2B4D1E4 VA: 0x2B4D1E4
	public bool TimeCheck() { }

	// RVA: 0x2B4D2F4 Offset: 0x2B4D2F4 VA: 0x2B4D2F4
	public void UpdateSecondTime() { }

	// RVA: 0x2B4CC04 Offset: 0x2B4CC04 VA: 0x2B4CC04
	private void InitUiState() { }

	// RVA: 0x2B4D3FC Offset: 0x2B4D3FC VA: 0x2B4D3FC
	public void BindPlayer(HMGPJFPFGNN player_id, EInGameFriendAddType eInGameFriendAddType = 0, uint id = 0) { }

	// RVA: 0x2B4E244 Offset: 0x2B4E244 VA: 0x2B4E244
	private void ResetAutoHide() { }

	// RVA: 0x2B4E5A0 Offset: 0x2B4E5A0 VA: 0x2B4E5A0
	private void onAddBtnClicked() { }

	// RVA: 0x2B4E76C Offset: 0x2B4E76C VA: 0x2B4E76C
	private void onReportClicked() { }

	// RVA: 0x2B4E390 Offset: 0x2B4E390 VA: 0x2B4E390
	private void RefreshReport() { }

	// RVA: 0x2B4E8D0 Offset: 0x2B4E8D0 VA: 0x2B4E8D0
	private void onMuteClicked() { }

	// RVA: 0x2B4EA18 Offset: 0x2B4EA18 VA: 0x2B4EA18
	private void onWishClicked() { }

	// RVA: 0x2B4EF38 Offset: 0x2B4EF38 VA: 0x2B4EF38
	private void onStickerClicked() { }

	// RVA: 0x2B4E300 Offset: 0x2B4E300 VA: 0x2B4E300
	private void RefreshMute() { }

	// RVA: 0x2B4F280 Offset: 0x2B4F280 VA: 0x2B4F280 Slot: 56
	protected virtual void OnReportCheatSent(UiReportCheatSentContext ctx) { }

	// RVA: 0x2B4F454 Offset: 0x2B4F454 VA: 0x2B4F454
	private void OnStickerChatHide(UiHudShowCabinwaitingChatContext data) { }

	// RVA: 0x2B4F638 Offset: 0x2B4F638 VA: 0x2B4F638
	private void OnCabinWaitingEnd() { }

	// RVA: 0x2B4F6C0 Offset: 0x2B4F6C0 VA: 0x2B4F6C0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2B4EE4C Offset: 0x2B4EE4C VA: 0x2B4EE4C
	private void HideSticker() { }

	// RVA: 0x2B4F194 Offset: 0x2B4F194 VA: 0x2B4F194
	private void HideWishCon() { }

	// RVA: 0x2B4F864 Offset: 0x2B4F864 VA: 0x2B4F864
	private void OnMuteStateChange(string text, bool isMute) { }

	// RVA: 0x2B4F954 Offset: 0x2B4F954 VA: 0x2B4F954
	public void SetHighlightCtrl(UIHudHighlightTargetPlayerController ctrl) { }

	// RVA: 0x2B4F9BC Offset: 0x2B4F9BC VA: 0x2B4F9BC
	private void OnLikeBtnClick() { }

	// RVA: 0x2B4E430 Offset: 0x2B4E430 VA: 0x2B4E430
	private void RefreshLikeBtn() { }

	// RVA: 0x2B4FB24 Offset: 0x2B4FB24 VA: 0x2B4FB24
	public void .ctor() { }

	// RVA: 0x2B4FC38 Offset: 0x2B4FC38 VA: 0x2B4FC38
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B4FC40 Offset: 0x2B4FC40 VA: 0x2B4FC40
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2B4FC48 Offset: 0x2B4FC48 VA: 0x2B4FC48
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
