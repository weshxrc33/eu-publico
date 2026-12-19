// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSRankIconController : UIBaseController // TypeDefIndex: 20324
{

	// Fields
	private UICSRankIconView m_View; // 0xB0
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xB8
	private UIModelPeriodicLadderMatch m_ModelPeriodicLadderMatch; // 0xC0
	private ResourceID m_CSRankIconUIFXRes; // 0xC8
	private GameObject m_CSRankIconUIFX; // 0xD0
	private ResourceID m_CrossModeUIFXRes; // 0xD8
	private GameObject m_CrossModeUIFX; // 0xE0
	private bool m_IsReachPeakRank; // 0xE8
	private UISprite[] m_CSStarArray; // 0xF0
	private UISprite[] m_CSBlackStarArray; // 0xF8
	private Vector3 m_NormalIconPos; // 0x100
	private uint m_CurRankStage; // 0x10C
	private float m_CSGroupSpecialGrandmasterScale; // 0x110
	private float m_SeasonReplayOverviewTitleScale; // 0x114
	private Vector3 m_UnderHeroicCrossScale; // 0x118
	private Vector3 m_ReachHeroicCrossScale; // 0x124
	private Vector3 m_StarContainerPos; // 0x130
	private Vector3 m_NormalMaxRankTxtScale; // 0x13C

	// Methods

	// RVA: 0x3032FB8 Offset: 0x3032FB8 VA: 0x3032FB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3033064 Offset: 0x3033064 VA: 0x3033064 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30331E0 Offset: 0x30331E0 VA: 0x30331E0 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x30337AC Offset: 0x30337AC VA: 0x30337AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30336BC Offset: 0x30336BC VA: 0x30336BC
	private void SetDefaultStates() { }

	// RVA: 0x3033AC4 Offset: 0x3033AC4 VA: 0x3033AC4
	public void SetCSRankViewData(int rank, int peakRankPos, uint iconDisplayType, uint ladderRankIconType, int rankScore = 0, bool isShowUIFX = false, uint rankMasterLevel = 0, bool getUIFXFromPool = true, ERankIconSpecialAdaptTypes adaptType = 0, bool applyPeakRankIconScale = true, Vector3 rankIconOffset) { }

	// RVA: 0x3034D34 Offset: 0x3034D34 VA: 0x3034D34
	public void SetPeriodicViewData(int rank, int rankScore, uint iconDisplayType, uint ladderRankIconType, ERankIconSpecialAdaptTypes adaptType = 0) { }

	// RVA: 0x303490C Offset: 0x303490C VA: 0x303490C
	private void SetUIViewByRankIconDisplayType(uint type) { }

	// RVA: 0x3034C3C Offset: 0x3034C3C VA: 0x3034C3C
	private void SetCSRankIconPos(bool isGrandMaster) { }

	// RVA: 0x3034B2C Offset: 0x3034B2C VA: 0x3034B2C
	private void AdaptBySpecialAdaptTypes(ERankIconSpecialAdaptTypes adaptType, bool isGrandMaster = false) { }

	// RVA: 0x303444C Offset: 0x303444C VA: 0x303444C
	private void SetStarView(int stars, int num) { }

	// RVA: 0x3034FF4 Offset: 0x3034FF4 VA: 0x3034FF4
	public void RepositionStars() { }

	// RVA: 0x3035074 Offset: 0x3035074 VA: 0x3035074 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3035118 Offset: 0x3035118 VA: 0x3035118
	public static bool DontDestroy() { }

	// RVA: 0x30351B4 Offset: 0x30351B4 VA: 0x30351B4
	public void SetCrossModeView(int brRank, ECrossModeDisplayTypes displayType, bool getUIFXFromPool = true) { }

	// RVA: 0x3035858 Offset: 0x3035858 VA: 0x3035858
	public void SetCrossModeViewVisible(bool isVisible) { }

	// RVA: 0x30359AC Offset: 0x30359AC VA: 0x30359AC
	public void .ctor() { }

	// RVA: 0x3035A3C Offset: 0x3035A3C VA: 0x3035A3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3035A44 Offset: 0x3035A44 VA: 0x3035A44
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3035A4C Offset: 0x3035A4C VA: 0x3035A4C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3035A54 Offset: 0x3035A54 VA: 0x3035A54
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }
}
