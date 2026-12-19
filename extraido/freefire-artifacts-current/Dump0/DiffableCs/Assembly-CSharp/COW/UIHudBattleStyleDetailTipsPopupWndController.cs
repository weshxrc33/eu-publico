// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudBattleStyleDetailTipsPopupWndController : UIPopupWindowController // TypeDefIndex: 15992
{

	// Fields
	private MOFLNNOHBOF m_BindPlayerModule; // 0xF0
	private int m_OwnedAbilityCount; // 0xF8
	private int m_OpenAbilityCount; // 0xFC
	private UIHudBattleStyleDetailTipsPopupView m_View; // 0x100
	private Rect m_BgWorldCornerRect; // 0x108
	private TweenAlpha m_TweenAlphaComp; // 0x118
	private TweenScale m_TweenScaleComp; // 0x120
	private UIModelLoadout m_ModelLoadout; // 0x128
	private bool m_ScrollViewSet; // 0x130
	private UIClickMask m_PopupClickMask; // 0x138
	private Action m_HideAction; // 0x140
	private readonly List<UIHudBattleStyleDetailedAbilityController> m_OpenedAbilityCtrlList; // 0x148

	// Methods

	// RVA: 0x1BA1A18 Offset: 0x1BA1A18 VA: 0x1BA1A18
	public static ResourceID GetResourceID() { }

	// RVA: 0x1BA1ABC Offset: 0x1BA1ABC VA: 0x1BA1ABC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1BA1EA4 Offset: 0x1BA1EA4 VA: 0x1BA1EA4 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1BA1EFC Offset: 0x1BA1EFC VA: 0x1BA1EFC
	private void SaveBgWorldCornerRect() { }

	// RVA: 0x1BA1DA4 Offset: 0x1BA1DA4 VA: 0x1BA1DA4
	private void SetupDefaultState() { }

	// RVA: 0x1BA1FFC Offset: 0x1BA1FFC VA: 0x1BA1FFC
	private void RefreshDetailedAbilities(MOFLNNOHBOF playerModule, IngameBattleStyleLoadoutData battleLevelBuildConfigData) { }

	// RVA: 0x1BA2500 Offset: 0x1BA2500 VA: 0x1BA2500
	private void RefreshContent(MOFLNNOHBOF playerModule) { }

	// RVA: 0x1BA2590 Offset: 0x1BA2590 VA: 0x1BA2590
	private void RebuildLayout() { }

	// RVA: 0x1BA2B54 Offset: 0x1BA2B54 VA: 0x1BA2B54
	private void SetArrowPanel(bool isShow) { }

	// RVA: 0x1BA2C34 Offset: 0x1BA2C34 VA: 0x1BA2C34
	private float GetExpProcess() { }

	// RVA: 0x1BA2D80 Offset: 0x1BA2D80 VA: 0x1BA2D80
	private void OnPlayerLevelChange(uint playerID) { }

	// RVA: 0x1BA2F58 Offset: 0x1BA2F58 VA: 0x1BA2F58
	private void OnPlayerExpChange(uint playerID) { }

	// RVA: 0x1BA2900 Offset: 0x1BA2900 VA: 0x1BA2900
	private void SetProcess(bool shadowSet) { }

	// RVA: 0x1BA3128 Offset: 0x1BA3128 VA: 0x1BA3128
	private void ResetPosition(Vector3 targetWorldPosition) { }

	// RVA: 0x1BA329C Offset: 0x1BA329C VA: 0x1BA329C
	private void PlayTween() { }

	// RVA: 0x1BA33E0 Offset: 0x1BA33E0 VA: 0x1BA33E0
	private void SetTweenToEnd() { }

	// RVA: 0x1BA351C Offset: 0x1BA351C VA: 0x1BA351C
	public void SetViewData(HMGPJFPFGNN playerID, bool showBuildDesc, bool enableClickMask, Vector3 targetWorldPosition, UIWidget guideTargetWidget) { }

	// RVA: 0x1BA3820 Offset: 0x1BA3820 VA: 0x1BA3820
	public Rect GetBgWorldCornerRect() { }

	// RVA: 0x1BA3888 Offset: 0x1BA3888 VA: 0x1BA3888 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1BA39A0 Offset: 0x1BA39A0 VA: 0x1BA39A0
	public void AddVisibility(Action onClickMaskTriggered) { }

	// RVA: 0x1BA3A08 Offset: 0x1BA3A08 VA: 0x1BA3A08
	public void .ctor() { }

	// RVA: 0x1BA3A94 Offset: 0x1BA3A94 VA: 0x1BA3A94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1BA3A9C Offset: 0x1BA3A9C VA: 0x1BA3A9C
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1BA3AA4 Offset: 0x1BA3AA4 VA: 0x1BA3AA4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
