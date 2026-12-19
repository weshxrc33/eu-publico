// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGameModeNewPlayerUnlockFeatureController : UIBaseController // TypeDefIndex: 20994
{

	// Fields
	private UIGameModeNewPlayerUnlockFeatureView m_View; // 0xB0
	private JAOINJHFCPM m_MatchMode; // 0xB8
	private NDBAPALGBFN m_GameMode; // 0xBC
	private uint m_UnlockEventID; // 0xC0
	private uint m_ActivityID; // 0xC4
	private bool m_HasInitDetailItem; // 0xC8
	private UIModelNewPlayerUnlockFeature m_ModelUnlockFeature; // 0xD0
	private GameplayAffixEventData m_ActivityEventData; // 0xD8
	private UIGameModeNewPlayerUnlockFeaturePreviewController m_GameModePreviewCtrl; // 0xE0
	public Vector2 NewPlayerTitleSize; // 0xE8
	public Vector2 FeatureTitleSize; // 0xF0
	public Vector2 FeatureItemSize; // 0xF8
	public Vector2 AffixDetailSize; // 0x100
	public UITable2.Margin NewPlayerTitleMargin; // 0x108
	public UITable2.Margin FeatureTitleMargin; // 0x110
	public UITable2.Margin FeatureItemMargin; // 0x118
	public UITable2.Margin AffixDetailMargin; // 0x120

	// Methods

	// RVA: 0x33646E0 Offset: 0x33646E0 VA: 0x33646E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x336478C Offset: 0x336478C VA: 0x336478C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3364C10 Offset: 0x3364C10 VA: 0x3364C10 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3364C74 Offset: 0x3364C74 VA: 0x3364C74
	public void AdjustPanelDepthWithBase(int dropdownBaseDepth) { }

	// RVA: 0x3364DB0 Offset: 0x3364DB0 VA: 0x3364DB0
	public void SetViewData(JAOINJHFCPM matchMode, NDBAPALGBFN gameMode) { }

	// RVA: 0x33656AC Offset: 0x33656AC VA: 0x33656AC
	public void OnNewPlayerUnlockFeaturePreviewEnd() { }

	// RVA: 0x3364B34 Offset: 0x3364B34 VA: 0x3364B34
	public void RefreshDetailVisible(bool showDetail) { }

	// RVA: 0x336536C Offset: 0x336536C VA: 0x336536C
	private void PlayNewPlayerUnlockFeatureSequence() { }

	// RVA: 0x3364A84 Offset: 0x3364A84 VA: 0x3364A84
	private void ShowPreviewOrMain(bool showPreview) { }

	// RVA: 0x3365710 Offset: 0x3365710 VA: 0x3365710
	private void OnDetailBtnClick() { }

	// RVA: 0x3365C44 Offset: 0x3365C44 VA: 0x3365C44
	private void OnCloseBtnClick() { }

	// RVA: 0x33651E4 Offset: 0x33651E4 VA: 0x33651E4
	private void InitTable2Template() { }

	// RVA: 0x33657B0 Offset: 0x33657B0 VA: 0x33657B0
	private void InitDetailItem() { }

	// RVA: 0x3365CB8 Offset: 0x3365CB8 VA: 0x3365CB8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3365E38 Offset: 0x3365E38 VA: 0x3365E38
	private UITable2.IUITable2Item <InitTable2Template>b__28_0() { }

	[CompilerGenerated]
	// RVA: 0x3365F94 Offset: 0x3365F94 VA: 0x3365F94
	private UITable2.IUITable2Item <InitTable2Template>b__28_1() { }

	[CompilerGenerated]
	// RVA: 0x33660F0 Offset: 0x33660F0 VA: 0x33660F0
	private UITable2.IUITable2Item <InitTable2Template>b__28_2() { }

	// RVA: 0x336624C Offset: 0x336624C VA: 0x336624C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3366254 Offset: 0x3366254 VA: 0x3366254
	public void <>iFixBaseProxy_OnUIDestory() { }
}
