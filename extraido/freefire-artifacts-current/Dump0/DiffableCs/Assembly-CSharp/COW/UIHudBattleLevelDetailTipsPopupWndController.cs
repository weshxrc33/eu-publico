// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudBattleLevelDetailTipsPopupWndController : UIPopupWindowController // TypeDefIndex: 16234
{

	// Fields
	private int m_OwnedAbilityCount; // 0xF0
	private UIHudBattleLevelDetailTipsPopupView m_View; // 0xF8
	private Rect m_BgWorldCornerRect; // 0x100
	private TweenAlpha m_TweenAlphaComp; // 0x110
	private TweenScale m_TweenScaleComp; // 0x118
	private BJEJIPHIAKJ m_BattleLevelModule; // 0x120
	private readonly List<UIHudBattleLevelSelectBuildDetailedAbilityController> m_OpenedAbilityCtrlList; // 0x128

	// Methods

	// RVA: 0x1C91E38 Offset: 0x1C91E38 VA: 0x1C91E38
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C91EDC Offset: 0x1C91EDC VA: 0x1C91EDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C92340 Offset: 0x1C92340 VA: 0x1C92340 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1C92398 Offset: 0x1C92398 VA: 0x1C92398
	private void SaveBgWorldCornerRect() { }

	// RVA: 0x1C921A4 Offset: 0x1C921A4 VA: 0x1C921A4
	private void SetupDefaultState() { }

	// RVA: 0x1C92498 Offset: 0x1C92498 VA: 0x1C92498
	private void RefreshDetailedAbilities(AHFMKMNHNCC playerModule, BattleLevelBuildConfigData battleLevelBuildConfigData) { }

	// RVA: 0x1C92C60 Offset: 0x1C92C60 VA: 0x1C92C60
	private void RefreshContent(AHFMKMNHNCC playerModule, bool showBuildDesc, bool enableClickMask) { }

	// RVA: 0x1C92EEC Offset: 0x1C92EEC VA: 0x1C92EEC
	private void RebuildLayout() { }

	// RVA: 0x1C933C0 Offset: 0x1C933C0 VA: 0x1C933C0
	private void ResetPosition(Vector3 targetWorldPosition) { }

	// RVA: 0x1C93534 Offset: 0x1C93534 VA: 0x1C93534
	private void BindGuideTarget(UIWidget guideTargetWidget) { }

	// RVA: 0x1C9374C Offset: 0x1C9374C VA: 0x1C9374C
	private void PlayTween() { }

	// RVA: 0x1C93890 Offset: 0x1C93890 VA: 0x1C93890
	private void SetTweenToEnd() { }

	// RVA: 0x1C90408 Offset: 0x1C90408 VA: 0x1C90408
	public void SetViewData(HMGPJFPFGNN playerID, bool showBuildDesc, bool enableClickMask, Vector3 targetWorldPosition, UIWidget guideTargetWidget) { }

	// RVA: 0x1C939CC Offset: 0x1C939CC VA: 0x1C939CC
	public Rect GetBgWorldCornerRect() { }

	// RVA: 0x1C93A34 Offset: 0x1C93A34 VA: 0x1C93A34
	public void .ctor() { }

	// RVA: 0x1C93AC0 Offset: 0x1C93AC0 VA: 0x1C93AC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C93AC8 Offset: 0x1C93AC8 VA: 0x1C93AC8
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}
