// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPlayerStatsSPEPType1Controller : UIBaseController // TypeDefIndex: 21818
{

	// Fields
	private UIHudPlayerStatsSPEPType1View m_View; // 0xB0
	private Player m_Player; // 0xB8
	private bool m_ShowEp; // 0xC0
	private uint m_HideEPNodeDelayCall; // 0xC4
	private bool m_IsShowMushroomEp; // 0xC8
	private int MushroomEp; // 0xCC
	private UIFXProgressHelper m_PersonaEPUp; // 0xD0
	private UIFXProgressHelper m_PersonaEPDown; // 0xD8
	private UGC_CommonHudSwitchController.ESwitchValue m_IsEPNodeVisibilityByUGC; // 0xE0
	private List<UIHudPlayerSPItem> m_CachedItemList; // 0xE8
	private Vector3 m_SPPos; // 0xF0
	private int m_CurActiveItemCnt; // 0xFC
	private int m_HPBarWidth; // 0x100
	private float m_MaxItemWidth; // 0x104
	private const int INTERVAL_PER_ITEM = 2;
	private UIHudPlayerSPItem.ESPEffectType m_SPEffectType; // 0x108
	private float m_SPEffectTime; // 0x10C
	private uint m_SPDelta; // 0x110
	private const float SP_UP_EFFECT_TIME = 2;
	private const float SP_DOWN_EFFECT_TIME = 0.4;
	private UIHudPlayerStatsController m_ParentCtrl; // 0x118
	private VisualInstanceHolder m_EPBarInfiniteHealerEpVfx; // 0x120
	private VisualInstanceHolder m_StatsSPEPVfx; // 0x128

	// Methods

	// RVA: 0x37E2A70 Offset: 0x37E2A70 VA: 0x37E2A70
	public static ResourceID GetResourceID() { }

	// RVA: 0x37E2B24 Offset: 0x37E2B24 VA: 0x37E2B24 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37E338C Offset: 0x37E338C VA: 0x37E338C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37E358C Offset: 0x37E358C VA: 0x37E358C Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x37E35F8 Offset: 0x37E35F8 VA: 0x37E35F8 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x37E372C Offset: 0x37E372C VA: 0x37E372C
	public void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x37E395C Offset: 0x37E395C VA: 0x37E395C
	private void OnPlayerDead(Player ctx) { }

	// RVA: 0x37E3B5C Offset: 0x37E3B5C VA: 0x37E3B5C
	private void OnObserveTarget(StartObserveTargetContext ctx) { }

	// RVA: 0x37E3C38 Offset: 0x37E3C38 VA: 0x37E3C38
	private void Update() { }

	// RVA: 0x37E344C Offset: 0x37E344C VA: 0x37E344C
	public void CancelDelayCall() { }

	// RVA: 0x37E3E34 Offset: 0x37E3E34 VA: 0x37E3E34
	private void OnMushRoomDataChange(int value) { }

	// RVA: 0x37E3E9C Offset: 0x37E3E9C VA: 0x37E3E9C
	private void OnMushRoomEpChange(bool data) { }

	// RVA: 0x37E43D8 Offset: 0x37E43D8 VA: 0x37E43D8
	private void OnPlayerPersonaEPStateChanged(uint playerID) { }

	// RVA: 0x37E494C Offset: 0x37E494C VA: 0x37E494C
	public GameObject GetEPNode() { }

	// RVA: 0x37E49B4 Offset: 0x37E49B4 VA: 0x37E49B4
	public void HideEPByUGC(UGC_CommonHudSwitchController.ESwitchValue switchValue) { }

	// RVA: 0x37E314C Offset: 0x37E314C VA: 0x37E314C
	public void ShowHideEPNode(bool flag, bool directSet = false) { }

	// RVA: 0x37E4A58 Offset: 0x37E4A58 VA: 0x37E4A58
	private void RefreshNodeHeightBySPEP(bool currentShow) { }

	// RVA: 0x37E4B50 Offset: 0x37E4B50 VA: 0x37E4B50
	private void RefreshMushroomEp() { }

	// RVA: 0x37E3F0C Offset: 0x37E3F0C VA: 0x37E3F0C
	public void RefreshEP(bool directSet = false) { }

	// RVA: 0x37E4E48 Offset: 0x37E4E48 VA: 0x37E4E48
	private void RefreshBloodPoolEPMark() { }

	// RVA: 0x37E4550 Offset: 0x37E4550 VA: 0x37E4550
	private void RefreshPersonaEPEffect() { }

	// RVA: 0x37E51C0 Offset: 0x37E51C0 VA: 0x37E51C0
	private void OnShowMushroomEpTutorial() { }

	// RVA: 0x37E52AC Offset: 0x37E52AC VA: 0x37E52AC
	private void OnShowEPChangeTutorial() { }

	// RVA: 0x37E53E4 Offset: 0x37E53E4 VA: 0x37E53E4
	public void ShowEighth_GP_InfiniteHealerEpVfx(bool show) { }

	// RVA: 0x37E557C Offset: 0x37E557C VA: 0x37E557C
	private void OnShowStatsSPEPVFX(GEvent gEvent) { }

	// RVA: 0x37E3508 Offset: 0x37E3508 VA: 0x37E3508
	private void ReleaseStatsSPEPVFX() { }

	// RVA: 0x37E5788 Offset: 0x37E5788 VA: 0x37E5788
	private void OnShieldRecoverSpChanged(UiPlayerstatsChangeShieldrecoverSpContext ctx) { }

	// RVA: 0x37E5880 Offset: 0x37E5880 VA: 0x37E5880
	private void OnPersonaBreakSP(GEvent evt) { }

	// RVA: 0x37E5DDC Offset: 0x37E5DDC VA: 0x37E5DDC
	public void InitHPBarWidth(int width) { }

	// RVA: 0x37E5E44 Offset: 0x37E5E44 VA: 0x37E5E44
	public void RefreshSP(uint type = 0, uint newValue = 0, uint oldValue = 0) { }

	// RVA: 0x37E5A94 Offset: 0x37E5A94 VA: 0x37E5A94
	private Vector3 GetSPNodeCenterPos() { }

	// RVA: 0x37E3C98 Offset: 0x37E3C98 VA: 0x37E3C98
	private void UpdateSpEffect() { }

	// RVA: 0x37E6624 Offset: 0x37E6624 VA: 0x37E6624
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x37E66BC Offset: 0x37E66BC VA: 0x37E66BC
	private void <ShowHideEPNode>b__36_0() { }

	// RVA: 0x37E6750 Offset: 0x37E6750 VA: 0x37E6750
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37E6758 Offset: 0x37E6758 VA: 0x37E6758
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x37E6760 Offset: 0x37E6760 VA: 0x37E6760
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x37E6768 Offset: 0x37E6768 VA: 0x37E6768
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0 // TypeDefIndex: 21817
{

	// Fields
	public bool fromHideToShow; // 0x10

	// Methods

	// RVA: 0x37E661C Offset: 0x37E661C VA: 0x37E661C
	public void .ctor() { }

	// RVA: 0x37E6770 Offset: 0x37E6770 VA: 0x37E6770
	internal void <RefreshSP>b__0(bool changed) { }
}
