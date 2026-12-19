// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBRRankIconController : UIBaseController // TypeDefIndex: 19921
{

	// Fields
	private UIBRRankIconView m_View; // 0xB0
	private ResourceID m_BRRankIconUIFXRes; // 0xB8
	private GameObject m_BRRankIconUIFX; // 0xC0
	private ResourceID m_CrossModeUIFXRes; // 0xC8
	private GameObject m_CrossModeUIFX; // 0xD0
	private UIModelLadderMatch m_ModelLadderMatch; // 0xD8
	private List<GameObject> m_ListGoStars; // 0xE0
	private Vector3 m_NormalIconPos; // 0xE8
	private bool m_IsReachPeakRank; // 0xF4
	private float m_BRGroupSpecialGrandmasterScale; // 0xF8
	private float m_SeasonReplayOverviewTitleScale; // 0xFC
	private uint m_CurRankStage; // 0x100
	private Vector3 m_UnderHeroicCrossScale; // 0x104
	private Vector3 m_ReachHeroicCrossScale; // 0x110

	// Methods

	// RVA: 0x2E3D8C4 Offset: 0x2E3D8C4 VA: 0x2E3D8C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E3D970 Offset: 0x2E3D970 VA: 0x2E3D970 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E3DAEC Offset: 0x2E3DAEC VA: 0x2E3DAEC Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x2E3DF24 Offset: 0x2E3DF24 VA: 0x2E3DF24 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2E3E1EC Offset: 0x2E3E1EC VA: 0x2E3E1EC
	public void SetBRRankViewData(int rank, int peakRankPos, uint iconDisplayType, uint ladderRankIconType, int rankScore = 0, bool isShowUIFX = false, uint rankMasterLevel = 0, bool getUIFXFromPool = true, ERankIconSpecialAdaptTypes adaptType = 0, bool applyPeakRankIconScale = true, Vector3 rankIconOffset) { }

	// RVA: 0x2E3F190 Offset: 0x2E3F190 VA: 0x2E3F190
	private void AdaptBySpecialAdaptTypes(ERankIconSpecialAdaptTypes adaptType, bool isGrandMaster = false) { }

	// RVA: 0x2E3F074 Offset: 0x2E3F074 VA: 0x2E3F074
	private void SetBRRankIconPos(bool isGrandMaster) { }

	// RVA: 0x2E3ECC4 Offset: 0x2E3ECC4 VA: 0x2E3ECC4
	private void SetStarView(int rank, int rankScore) { }

	// RVA: 0x2E3F260 Offset: 0x2E3F260 VA: 0x2E3F260 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x2E3F304 Offset: 0x2E3F304 VA: 0x2E3F304
	public static bool DontDestroy() { }

	// RVA: 0x2E3F3A0 Offset: 0x2E3F3A0 VA: 0x2E3F3A0
	public void SetCrossModeView(int csRank, ECrossModeDisplayTypes displayType, bool getUIFXFromPool = true) { }

	// RVA: 0x2E3FA38 Offset: 0x2E3FA38 VA: 0x2E3FA38
	public void SetCrossModeViewVisible(bool isVisible) { }

	// RVA: 0x2E3FB8C Offset: 0x2E3FB8C VA: 0x2E3FB8C
	public void .ctor() { }

	// RVA: 0x2E3FC34 Offset: 0x2E3FC34 VA: 0x2E3FC34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E3FC3C Offset: 0x2E3FC3C VA: 0x2E3FC3C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x2E3FC44 Offset: 0x2E3FC44 VA: 0x2E3FC44
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2E3FC4C Offset: 0x2E3FC4C VA: 0x2E3FC4C
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }
}
