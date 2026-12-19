// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchSeasonCertificationController : UIBaseController // TypeDefIndex: 22428
{

	// Fields
	private const string ANIM_IN = "UIFX_UILadderMatchSeasonCertification_In_Ani";
	private const string ANIM_KAISUO = "UIFX_UILadderMatchSeasonCertification_KaiSuo_Ani";
	private const string ANIM_UPDATE = "UIFX_UILadderMatchSeasonCertification_Update_Ani";
	private const string ANIM_UPDATE_FROM_LOCK = "UIFX_UILadderMatchSeasonCertification_Update_Ani02";
	private const string ANIM_HUANGDO = "UIFX_UILadderMatchSeasonCertification_HuangDo_Ani";
	private const string LAST_SEEN_LEVEL_KEY = "SeasonCertificationLastSeenLevel_";
	private const int NO_LAST_SEEN_LEVEL = -1;
	private UILadderMatchSeasonCertificationView m_View; // 0xB0
	private UIModelLadderMatch m_ModelLadderMatch; // 0xB8
	private UILadderMatchSeasonCertificationPointsController m_PointsCtrl; // 0xC0
	private JAOINJHFCPM m_MatchMode; // 0xC8
	private bool m_IsTakePhotoMode; // 0xCC
	private bool m_IsTakingScreenshot; // 0xCD
	private JAOINJHFCPM m_AnimMatchMode; // 0xD0
	private ERatingLevel m_AnimLevel; // 0xD4

	// Methods

	// RVA: 0x3AB9248 Offset: 0x3AB9248 VA: 0x3AB9248
	public static ResourceID GetResourceID() { }

	// RVA: 0x3AB92FC Offset: 0x3AB92FC VA: 0x3AB92FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3AB96A8 Offset: 0x3AB96A8 VA: 0x3AB96A8
	private void OnDisable() { }

	// RVA: 0x3AB9708 Offset: 0x3AB9708 VA: 0x3AB9708
	public void SetViewData(JAOINJHFCPM matchMode, bool isTakePhotoMode = false) { }

	// RVA: 0x3AB9CB0 Offset: 0x3AB9CB0 VA: 0x3AB9CB0
	private void RefreshBadge(bool scoreReached, bool isNearSilver) { }

	// RVA: 0x3ABA0D8 Offset: 0x3ABA0D8 VA: 0x3ABA0D8
	private void RefreshBadgeAnim(ERatingLevel level, bool isNearSilver) { }

	// RVA: 0x3ABA54C Offset: 0x3ABA54C VA: 0x3ABA54C
	private uint GetSeasonId() { }

	// RVA: 0x3AB9DD4 Offset: 0x3AB9DD4 VA: 0x3AB9DD4
	private void RefreshPoints() { }

	// RVA: 0x3ABA6E0 Offset: 0x3ABA6E0 VA: 0x3ABA6E0
	public void TryShowRankPageGuide() { }

	// RVA: 0x3ABA9EC Offset: 0x3ABA9EC VA: 0x3ABA9EC
	private void OnMedalClick() { }

	// RVA: 0x3ABACD8 Offset: 0x3ABACD8 VA: 0x3ABACD8
	private void OnScoreClick() { }

	// RVA: 0x3ABAD64 Offset: 0x3ABAD64 VA: 0x3ABAD64
	private void OnTipsClick() { }

	// RVA: 0x3ABAA78 Offset: 0x3ABAA78 VA: 0x3ABAA78
	private void OpenRulePopup(string clickName) { }

	// RVA: 0x3ABAE88 Offset: 0x3ABAE88 VA: 0x3ABAE88
	private void OnScreenshot(UiScreenshotContext ctx) { }

	// RVA: 0x3AB9B74 Offset: 0x3AB9B74 VA: 0x3AB9B74
	private void RefreshTipsVisibility() { }

	// RVA: 0x3ABA060 Offset: 0x3ABA060 VA: 0x3ABA060
	private string FormatRating(float rating) { }

	// RVA: 0x3ABAF08 Offset: 0x3ABAF08 VA: 0x3ABAF08
	public void .ctor() { }

	// RVA: 0x3ABAFA0 Offset: 0x3ABAFA0 VA: 0x3ABAFA0
	public void <>iFixBaseProxy_OnUIInit() { }
}
