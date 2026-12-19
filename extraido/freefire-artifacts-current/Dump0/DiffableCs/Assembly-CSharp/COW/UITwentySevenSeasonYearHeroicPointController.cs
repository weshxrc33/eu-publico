// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITwentySevenSeasonYearHeroicPointController : UISeasonYearHeroicPointController // TypeDefIndex: 19024
{

	// Fields
	private readonly Vector3 SCREENSHOT_MEDAL_OFFSET; // 0x188
	private UITwentySevenSeasonYearHeroicPointViewExt m_ViewExt; // 0x198
	private readonly List<GameObject> m_CarouselPages; // 0x1A0
	private UILadderMatchSeasonCertificationMedalController m_MedalCtrl; // 0x1A8
	private bool m_HasMedal; // 0x1B0
	private bool m_WaitRankReveal; // 0x1B1
	private bool m_ScreenshotMode; // 0x1B2
	private Transform m_TipsAnchor; // 0x1B8

	// Methods

	// RVA: 0x29F80D4 Offset: 0x29F80D4 VA: 0x29F80D4 Slot: 56
	protected override uint GetSeasonYearId() { }

	// RVA: 0x29F8134 Offset: 0x29F8134 VA: 0x29F8134 Slot: 57
	protected override bool NeedUnLightUpIconPixelPerfect() { }

	// RVA: 0x29F8190 Offset: 0x29F8190 VA: 0x29F8190 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29F8358 Offset: 0x29F8358 VA: 0x29F8358
	public static ResourceID GetResourceID() { }

	// RVA: 0x29F840C Offset: 0x29F840C VA: 0x29F840C
	public void SetTipsAnchor(Transform anchor) { }

	// RVA: 0x29F847C Offset: 0x29F847C VA: 0x29F847C Slot: 63
	protected override Transform GetTipsTrans() { }

	// RVA: 0x29F84DC Offset: 0x29F84DC VA: 0x29F84DC Slot: 59
	protected override PeakRankData GetHistoryPeakRankData(JAOINJHFCPM rankType = 2, PlayerHistorySeasonRankInfo rankInfo) { }

	// RVA: 0x29F85B4 Offset: 0x29F85B4 VA: 0x29F85B4 Slot: 61
	protected override void OnPointViewReady() { }

	// RVA: 0x29F8E74 Offset: 0x29F8E74 VA: 0x29F8E74 Slot: 62
	protected override void OnRankRevealFinished() { }

	// RVA: 0x29F8EF0 Offset: 0x29F8EF0 VA: 0x29F8EF0
	private void OnScreenshot(UiScreenshotContext ctx) { }

	// RVA: 0x29F8920 Offset: 0x29F8920 VA: 0x29F8920
	private bool TryGetCertification(out ERatingLevel level, out float peakRating) { }

	// RVA: 0x29F8BBC Offset: 0x29F8BBC VA: 0x29F8BBC
	private void RefreshCarousel() { }

	// RVA: 0x29F8F94 Offset: 0x29F8F94 VA: 0x29F8F94
	private void OnMedalPageClick(GameObject go) { }

	// RVA: 0x29F8A88 Offset: 0x29F8A88 VA: 0x29F8A88
	private bool IsMainAnimAlreadyFinished() { }

	// RVA: 0x29F9138 Offset: 0x29F9138 VA: 0x29F9138
	public void .ctor() { }

	// RVA: 0x29F91D4 Offset: 0x29F91D4 VA: 0x29F91D4
	public uint <>iFixBaseProxy_GetSeasonYearId() { }

	// RVA: 0x29F91DC Offset: 0x29F91DC VA: 0x29F91DC
	public bool <>iFixBaseProxy_NeedUnLightUpIconPixelPerfect() { }

	// RVA: 0x29F91E4 Offset: 0x29F91E4 VA: 0x29F91E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29F91EC Offset: 0x29F91EC VA: 0x29F91EC
	public Transform <>iFixBaseProxy_GetTipsTrans() { }

	// RVA: 0x29F91F4 Offset: 0x29F91F4 VA: 0x29F91F4
	public PeakRankData <>iFixBaseProxy_GetHistoryPeakRankData(JAOINJHFCPM P0, PlayerHistorySeasonRankInfo P1) { }

	// RVA: 0x29F91FC Offset: 0x29F91FC VA: 0x29F91FC
	public void <>iFixBaseProxy_OnPointViewReady() { }

	// RVA: 0x29F9204 Offset: 0x29F9204 VA: 0x29F9204
	public void <>iFixBaseProxy_OnRankRevealFinished() { }
}
