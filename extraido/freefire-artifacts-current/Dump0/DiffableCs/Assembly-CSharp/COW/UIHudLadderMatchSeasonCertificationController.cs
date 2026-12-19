// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLadderMatchSeasonCertificationController : UIBaseController // TypeDefIndex: 17853
{

	// Fields
	private const string ANIM_IN = "UIFX_UIHudLadderMatchSeasonCertification_In_Ani";
	private const string ANIM_HUANGDO = "UIFX_UIHudLadderMatchSeasonCertification_HuangDo_Ani";
	private const string ANIM_HUANGDO_GOLD_LOCK = "UIFX_UIHudLadderMatchSeasonCertification_HuangDo_Ani_02";
	private const string ANIM_JIESUO = "UIFX_UIHudLadderMatchSeasonCertification_JieSuo_Ani";
	private const string ANIM_UPDATE = "UIFX_UIHudLadderMatchSeasonCertification_Update_Ani";
	private const string ANIM_UPDATE_FROM_LOCK = "UIFX_UIHudLadderMatchSeasonCertification_Update_Ani02";
	private const float EARNED_MEDAL_SCALE = 1;
	public const string SHOW_ANIM_EVT = "RankYearChest2027WingShowCertification";
	private UIHudLadderMatchSeasonCertificationView m_View; // 0xB0
	private UIModelLadderMatch m_ModelLadderMatch; // 0xB8
	private JAOINJHFCPM m_MatchMode; // 0xC0
	private string m_BadgeClip; // 0xC8
	private UILadderMatchSeasonCertificationPointsController m_PathOpenedPointsCtrl; // 0xD0
	private UILadderMatchSeasonCertificationPointsController m_BeforeUnlockPointsCtrl; // 0xD8
	private UILadderMatchSeasonCertificationPointsController m_UnlockGoldPointsCtrl; // 0xE0
	private UILadderMatchSeasonCertificationPointsController m_UnlockSiliverPointsCtrl; // 0xE8
	private List<UILadderMatchSeasonCertificationMedalController> m_EarnedMedalCtrls; // 0xF0

	// Methods

	// RVA: 0x249C854 Offset: 0x249C854 VA: 0x249C854
	public static ResourceID GetResourceID() { }

	// RVA: 0x249C908 Offset: 0x249C908 VA: 0x249C908 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x249CBE0 Offset: 0x249CBE0 VA: 0x249CBE0
	public void SetViewData(JAOINJHFCPM matchMode) { }

	// RVA: 0x249D420 Offset: 0x249D420 VA: 0x249D420
	private void ShowStateContainer(GameObject container) { }

	// RVA: 0x249CC9C Offset: 0x249CC9C VA: 0x249CC9C
	private void ShowPathOpened() { }

	// RVA: 0x249D73C Offset: 0x249D73C VA: 0x249D73C
	private void RefreshEarnedMedals() { }

	// RVA: 0x249CDDC Offset: 0x249CDDC VA: 0x249CDDC
	private void ShowUnlock() { }

	// RVA: 0x249D22C Offset: 0x249D22C VA: 0x249D22C
	private void ShowLock() { }

	// RVA: 0x249DE54 Offset: 0x249DE54 VA: 0x249DE54
	private string GetProgress(float seasonBest, float nextPoint) { }

	// RVA: 0x249DFAC Offset: 0x249DFAC VA: 0x249DFAC
	private void OnEnable() { }

	// RVA: 0x249DBE0 Offset: 0x249DBE0 VA: 0x249DBE0
	private void PlayBadgeAnim(string clipName) { }

	// RVA: 0x249E010 Offset: 0x249E010 VA: 0x249E010
	public void SetRuleBtnVisible(bool visible) { }

	// RVA: 0x249E0C0 Offset: 0x249E0C0 VA: 0x249E0C0
	private void OnRuleBtnClick() { }

	// RVA: 0x249D554 Offset: 0x249D554 VA: 0x249D554
	private UILadderMatchSeasonCertificationPointsController SetPoints(UILadderMatchSeasonCertificationPointsController pointsCtrl, Transform container, ERatingLevel ratingLevel, string ratingText) { }

	// RVA: 0x249DDDC Offset: 0x249DDDC VA: 0x249DDDC
	private string FormatRating(float rating) { }

	// RVA: 0x249E340 Offset: 0x249E340 VA: 0x249E340
	public void .ctor() { }

	// RVA: 0x249E400 Offset: 0x249E400 VA: 0x249E400
	public void <>iFixBaseProxy_OnUIInit() { }
}
