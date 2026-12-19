// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLadderMatchSeasonCertificationItemController : UIBaseController // TypeDefIndex: 17854
{

	// Fields
	private const string AnimBg = "UIFX_UIHudLadderMatchSeasonCertificationItem_Animation_Bg";
	private const string AnimGlowBg = "UIFX_UIHudLadderMatchSeasonCertificationItem_Animation_GlowBg";
	private UIHudLadderMatchSeasonCertificationItemView m_View; // 0xB0
	private UIModelLadderMatch m_ModelLadderMatch; // 0xB8
	private UILadderMatchSeasonCertificationPointsController m_PointsCtrl; // 0xC0
	private JAOINJHFCPM m_MatchMode; // 0xC8
	private string m_CommonClip; // 0xD0

	// Methods

	// RVA: 0x249E408 Offset: 0x249E408 VA: 0x249E408
	public static ResourceID GetResourceID() { }

	// RVA: 0x249E4BC Offset: 0x249E4BC VA: 0x249E4BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x249E764 Offset: 0x249E764 VA: 0x249E764
	public void SetViewData(JAOINJHFCPM matchMode) { }

	// RVA: 0x249E7D0 Offset: 0x249E7D0 VA: 0x249E7D0
	private void ShowCommon() { }

	// RVA: 0x249E92C Offset: 0x249E92C VA: 0x249E92C
	private string GetRatingUnchangedLocKey(ERankingCertification.RatingSkipReason reason) { }

	// RVA: 0x249EA14 Offset: 0x249EA14 VA: 0x249EA14
	private void ShowRatingSkipped(string subtitleLocKey) { }

	// RVA: 0x249EB78 Offset: 0x249EB78 VA: 0x249EB78
	private void ShowMatchProgress() { }

	// RVA: 0x249EE3C Offset: 0x249EE3C VA: 0x249EE3C
	private void ShowScore() { }

	// RVA: 0x249F5B8 Offset: 0x249F5B8 VA: 0x249F5B8
	private void OnEnable() { }

	// RVA: 0x249F1C0 Offset: 0x249F1C0 VA: 0x249F1C0
	private void PlayCommonAnim(string clipName) { }

	// RVA: 0x249F2B0 Offset: 0x249F2B0 VA: 0x249F2B0
	private void RefreshPoints(ERatingLevel ratingLevel, string ratingText) { }

	// RVA: 0x249F61C Offset: 0x249F61C VA: 0x249F61C
	public void SetTipsBtnVisible(bool visible) { }

	// RVA: 0x249F6A4 Offset: 0x249F6A4 VA: 0x249F6A4
	private void OnTipsBtnClick() { }

	// RVA: 0x249F534 Offset: 0x249F534 VA: 0x249F534
	private void ReplayFx(GameObject fx) { }

	// RVA: 0x249F4BC Offset: 0x249F4BC VA: 0x249F4BC
	private string FormatRating(float rating) { }

	// RVA: 0x249F924 Offset: 0x249F924 VA: 0x249F924
	public void .ctor() { }

	// RVA: 0x249F9BC Offset: 0x249F9BC VA: 0x249F9BC
	public void <>iFixBaseProxy_OnUIInit() { }
}
