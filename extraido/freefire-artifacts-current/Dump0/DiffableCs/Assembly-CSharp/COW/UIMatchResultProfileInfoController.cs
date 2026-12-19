// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIMatchResultProfileInfoController : UIBaseController // TypeDefIndex: 17941
{

	// Fields
	private const string HONOR_CHALLENGE_WINNER_NAME_BG = "FF_ingame_hud_LoneWolf_Score_TitleBg";
	private const string HONOR_CHALLENGE_LOSER_NAME_BG = "FF_ingame_hud_LoneWolf_Score_TitleBg_Grey";
	private const string HONOR_CHALLENGE_WINNER_SCORE_BG = "FF_ingame_hud_LoneWolf_Score_Bg";
	private const string HONOR_CHALLENGE_LOSER_SCORE_BG = "FF_ingame_hud_LoneWolf_Score_Bg_Grey";
	private UIMatchResultProfileInfoView m_View; // 0xB0
	private uint m_DelayCall; // 0xB8
	private List<uint> m_battleTags; // 0xC0
	private int count; // 0xC8
	private float m_showTimeStamp; // 0xCC
	private float m_showTimeInterval; // 0xD0
	private string moveAnim; // 0xD8
	private int index; // 0xE0
	private bool m_ActiveAnim; // 0xE4
	private bool m_IsHonorChallenge; // 0xE5
	private UILeaderBoardTitleSingleController m_LeaderBoardTitleCtrl; // 0xE8
	private bool m_showMvp; // 0xF0
	private int width; // 0xF4
	private Vector3 scrollViewLocalPosition; // 0xF8
	private List<MacthAchievementItem> mlistMacthAchievementItems; // 0x108
	private UITitleCommonController m_TitleCommonCtrl; // 0x110
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x118
	private int PLAYER_NAME_WIDTH; // 0x120
	private uint mDelayKey; // 0x124

	// Methods

	// RVA: 0x24F9DDC Offset: 0x24F9DDC VA: 0x24F9DDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x24F9E88 Offset: 0x24F9E88 VA: 0x24F9E88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24FA18C Offset: 0x24FA18C VA: 0x24FA18C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x24FA4AC Offset: 0x24FA4AC VA: 0x24FA4AC Slot: 56
	public virtual void SetData(UIHudResultShowBaseController.AvatarProfileInfo data, MatchStats matchStats) { }

	// RVA: 0x24FBA70 Offset: 0x24FBA70 VA: 0x24FBA70
	private void RefreshHonorChallengeProfileInfo(UIHudResultShowBaseController.AvatarProfileInfo data, string nickName, MatchStats matchStats, bool isShowBadge) { }

	// RVA: 0x24FB358 Offset: 0x24FB358 VA: 0x24FB358
	private void RefreshRatingUI(UIHudResultShowBaseController.AvatarProfileInfo data, MatchStats matchStats) { }

	// RVA: 0x24FBEDC Offset: 0x24FBEDC VA: 0x24FBEDC
	private void RefreshContentLabelColor(float alpha) { }

	// RVA: 0x24FB0AC Offset: 0x24FB0AC VA: 0x24FB0AC
	private void ShowWeaponPowerInfo(LeaderBoardTitleShowingParams showParams) { }

	// RVA: 0x24FBFD8 Offset: 0x24FBFD8 VA: 0x24FBFD8
	public void ShowMVPFlag(bool isWin) { }

	// RVA: 0x24FC0A8 Offset: 0x24FC0A8 VA: 0x24FC0A8
	public void ShowMatchAchievement(uint[] achievements) { }

	// RVA: 0x24FC10C Offset: 0x24FC10C VA: 0x24FC10C
	public void SetIsSelf() { }

	// RVA: 0x24FC1C4 Offset: 0x24FC1C4 VA: 0x24FC1C4
	private void SetWeaponPowerVFXVisibility(bool isVisible) { }

	// RVA: 0x24FC2B8 Offset: 0x24FC2B8 VA: 0x24FC2B8
	public void ActiveBattleTagsAnim() { }

	// RVA: 0x24FADDC Offset: 0x24FADDC VA: 0x24FADDC
	private void SetTitleShow(uint titleId) { }

	// RVA: 0x24FAA64 Offset: 0x24FAA64 VA: 0x24FAA64
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x24FC324 Offset: 0x24FC324 VA: 0x24FC324
	public void .ctor() { }

	// RVA: 0x24FC46C Offset: 0x24FC46C VA: 0x24FC46C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24FC474 Offset: 0x24FC474 VA: 0x24FC474
	public void <>iFixBaseProxy_OnUIDestory() { }
}
