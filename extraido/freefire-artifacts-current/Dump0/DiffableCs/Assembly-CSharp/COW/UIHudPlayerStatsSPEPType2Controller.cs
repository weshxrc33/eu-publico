// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPlayerStatsSPEPType2Controller : UIBaseController // TypeDefIndex: 21820
{

	// Fields
	private UIHudPlayerStatsSPEPType2View m_View; // 0xB0
	private Player m_Player; // 0xB8
	private uint m_HideEPNodeDelayCall; // 0xC0
	private bool m_IsShowMushroomEp; // 0xC4
	private int MushroomEp; // 0xC8
	private UGC_CommonHudSwitchController.ESwitchValue m_IsEPNodeVisibilityByUGC; // 0xCC
	private List<UIHudPlayerEPItem> m_CachedEPItemList; // 0xD0
	private Vector3 m_EPPos; // 0xD8
	private int m_CurActiveEPItemCnt; // 0xE4
	private UIFXProgressHelper m_PersonaEPUp; // 0xE8
	private UIFXProgressHelper m_PersonaEPDown; // 0xF0
	private float m_BloodPoolUseEpMarkDefaultX; // 0xF8
	private bool m_ShowSP; // 0xFC
	private List<UIHudPlayerSPItem> m_CachedItemList; // 0x100
	private Vector3 m_SPPos; // 0x108
	private int m_CurActiveItemCnt; // 0x114
	private int m_HPBarWidth; // 0x118
	private float m_MaxItemWidth; // 0x11C
	private const int INTERVAL_PER_ITEM = 2;
	private UIHudPlayerSPItem.ESPEffectType m_SPEffectType; // 0x120
	private float m_SPEffectTime; // 0x124
	private uint m_SPDelta; // 0x128
	private const float SP_UP_EFFECT_TIME = 2;
	private const float SP_DOWN_EFFECT_TIME = 0.4;
	private const uint SP_LABEL_PERM_COLOR = 285198398;
	private const uint SP_LABEL_TEMP_COLOR = 285207918;
	private UIHudPlayerStatsController m_ParentCtrl; // 0x130
	private UIHudPlayerSPItem.ESPVisualType m_SPVisualType; // 0x138
	private VisualInstanceHolder m_EPBarInfiniteHealerEpVfx; // 0x140
	private VisualInstanceHolder m_StatsSPEPVfx; // 0x148

	// Methods

	// RVA: 0x37E6778 Offset: 0x37E6778 VA: 0x37E6778
	public static ResourceID GetResourceID() { }

	// RVA: 0x37E682C Offset: 0x37E682C VA: 0x37E682C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37E7078 Offset: 0x37E7078 VA: 0x37E7078 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37E7278 Offset: 0x37E7278 VA: 0x37E7278 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x37E72E4 Offset: 0x37E72E4 VA: 0x37E72E4 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x37E7418 Offset: 0x37E7418 VA: 0x37E7418
	public void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x37E7648 Offset: 0x37E7648 VA: 0x37E7648
	private void OnPlayerDead(Player ctx) { }

	// RVA: 0x37E7848 Offset: 0x37E7848 VA: 0x37E7848
	private void OnObserveTarget(StartObserveTargetContext ctx) { }

	// RVA: 0x37E7924 Offset: 0x37E7924 VA: 0x37E7924
	private void Update() { }

	// RVA: 0x37E798C Offset: 0x37E798C VA: 0x37E798C
	private void UpdateSPVisualType() { }

	// RVA: 0x37E7138 Offset: 0x37E7138 VA: 0x37E7138
	public void CancelDelayCall() { }

	// RVA: 0x37E7F08 Offset: 0x37E7F08 VA: 0x37E7F08
	private void OnMushRoomDataChange(int value) { }

	// RVA: 0x37E7F70 Offset: 0x37E7F70 VA: 0x37E7F70
	private void OnMushRoomEpChange(bool data) { }

	// RVA: 0x37E89B0 Offset: 0x37E89B0 VA: 0x37E89B0
	private void OnPlayerPersonaEPStateChanged(uint playerID) { }

	// RVA: 0x37E910C Offset: 0x37E910C VA: 0x37E910C
	public GameObject GetEPNode() { }

	// RVA: 0x37E9174 Offset: 0x37E9174 VA: 0x37E9174
	public void HideEPByUGC(UGC_CommonHudSwitchController.ESwitchValue switchValue) { }

	// RVA: 0x37E6E60 Offset: 0x37E6E60 VA: 0x37E6E60
	public void ShowHideEPNode(bool flag, bool directSet = false) { }

	// RVA: 0x37E9830 Offset: 0x37E9830 VA: 0x37E9830
	private void RefreshNodeHeightBySPEP(bool currentShow) { }

	// RVA: 0x37E9218 Offset: 0x37E9218 VA: 0x37E9218
	private void RefreshMushroomEp() { }

	// RVA: 0x37E7FE0 Offset: 0x37E7FE0 VA: 0x37E7FE0
	public void RefreshEP(bool directSet = false) { }

	// RVA: 0x37E9928 Offset: 0x37E9928 VA: 0x37E9928
	private void RefreshBloodPoolEPMark() { }

	// RVA: 0x37E8B28 Offset: 0x37E8B28 VA: 0x37E8B28
	private void RefreshPersonaEPEffect() { }

	// RVA: 0x37E9CCC Offset: 0x37E9CCC VA: 0x37E9CCC
	private void OnShowMushroomEpTutorial() { }

	// RVA: 0x37E9DB8 Offset: 0x37E9DB8 VA: 0x37E9DB8
	private void OnShowEPChangeTutorial() { }

	// RVA: 0x37E9EF0 Offset: 0x37E9EF0 VA: 0x37E9EF0
	public void ShowEighth_GP_InfiniteHealerEpVfx(bool show) { }

	// RVA: 0x37EA088 Offset: 0x37EA088 VA: 0x37EA088
	private void OnShowStatsSPEPVFX(GEvent gEvent) { }

	// RVA: 0x37E71F4 Offset: 0x37E71F4 VA: 0x37E71F4
	private void ReleaseStatsSPEPVFX() { }

	// RVA: 0x37EA294 Offset: 0x37EA294 VA: 0x37EA294
	private void OnShieldRecoverSpChanged(UiPlayerstatsChangeShieldrecoverSpContext ctx) { }

	// RVA: 0x37EA38C Offset: 0x37EA38C VA: 0x37EA38C
	private void OnPersonaBreakSP(GEvent evt) { }

	// RVA: 0x37EA8E8 Offset: 0x37EA8E8 VA: 0x37EA8E8
	public void InitHPBarWidth(int width, float x) { }

	// RVA: 0x37EAA54 Offset: 0x37EAA54 VA: 0x37EAA54
	public void RefreshSP(uint type = 0, uint newValue = 0, uint oldValue = 0) { }

	// RVA: 0x37EA5A0 Offset: 0x37EA5A0 VA: 0x37EA5A0
	private Vector3 GetSPNodeCenterPos() { }

	// RVA: 0x37E7B34 Offset: 0x37E7B34 VA: 0x37E7B34
	private void UpdateSpEffect() { }

	// RVA: 0x37E7CD0 Offset: 0x37E7CD0 VA: 0x37E7CD0
	public Color GetTempLabelColor() { }

	// RVA: 0x37E7DEC Offset: 0x37E7DEC VA: 0x37E7DEC
	public Color GetPermLabelColor() { }

	// RVA: 0x37EB37C Offset: 0x37EB37C VA: 0x37EB37C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x37EB414 Offset: 0x37EB414 VA: 0x37EB414
	private void <ShowHideEPNode>b__44_0() { }

	// RVA: 0x37EB498 Offset: 0x37EB498 VA: 0x37EB498
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37EB4A0 Offset: 0x37EB4A0 VA: 0x37EB4A0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x37EB4A8 Offset: 0x37EB4A8 VA: 0x37EB4A8
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x37EB4B0 Offset: 0x37EB4B0 VA: 0x37EB4B0
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 21819
{

	// Fields
	public bool fromHideToShow; // 0x10

	// Methods

	// RVA: 0x37EB374 Offset: 0x37EB374 VA: 0x37EB374
	public void .ctor() { }

	// RVA: 0x37EB4B8 Offset: 0x37EB4B8 VA: 0x37EB4B8
	internal void <RefreshSP>b__0(bool changed) { }
}
