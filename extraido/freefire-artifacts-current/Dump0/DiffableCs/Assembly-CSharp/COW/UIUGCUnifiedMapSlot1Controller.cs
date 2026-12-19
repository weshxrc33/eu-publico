// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCUnifiedMapSlot1Controller : UIUGCUnifiedMapSlotBaseController, UITable2.IUITable2Item, IUIModelDataChangeObserver // TypeDefIndex: 18939
{

	// Fields
	private UIUGCUnifiedMapSlot1View m_View; // 0x100
	private int m_GameModeLabelMaxWidth; // 0x108
	private int m_GameModePadding; // 0x10C
	private WaterfallValidData m_ValidData; // 0x110
	private UISceneEditTemplateMapInfo m_TemplateMapInfo; // 0x118
	private uint m_PoolType; // 0x120
	private int m_RankIndex; // 0x124
	private static readonly Dictionary<int, string> TopSpriteMap; // 0x0
	private UIPopupWindowController m_ExposureAllowedPopup; // 0x128

	// Methods

	// RVA: 0x296706C Offset: 0x296706C VA: 0x296706C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2967120 Offset: 0x2967120 VA: 0x2967120 Slot: 56
	protected override void OnSlotInit() { }

	// RVA: 0x2967F48 Offset: 0x2967F48 VA: 0x2967F48 Slot: 62
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2968034 Offset: 0x2968034 VA: 0x2968034
	private void TryFillSlotInfoFromCache() { }

	// RVA: 0x2968278 Offset: 0x2968278 VA: 0x2968278 Slot: 63
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2968308 Offset: 0x2968308 VA: 0x2968308
	public void SetValidData(WaterfallValidData data) { }

	// RVA: 0x2968400 Offset: 0x2968400 VA: 0x2968400
	public void SetMapContainerSize(int width, int height) { }

	// RVA: 0x2968160 Offset: 0x2968160 VA: 0x2968160
	private void ShowLoadingState(bool show) { }

	// RVA: 0x2968630 Offset: 0x2968630 VA: 0x2968630
	private void UpdateMapContainerAnchors() { }

	// RVA: 0x2968788 Offset: 0x2968788 VA: 0x2968788
	private bool TopNeedShow() { }

	// RVA: 0x29688FC Offset: 0x29688FC VA: 0x29688FC
	private void ShowTop() { }

	// RVA: 0x2968894 Offset: 0x2968894 VA: 0x2968894
	private static bool IsLeaderboardPool(uint poolType) { }

	// RVA: 0x2968A4C Offset: 0x2968A4C VA: 0x2968A4C Slot: 59
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x2968E10 Offset: 0x2968E10 VA: 0x2968E10 Slot: 60
	public void SetPosition(Vector2 position) { }

	// RVA: 0x2968EA8 Offset: 0x2968EA8 VA: 0x2968EA8 Slot: 61
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x2968F18 Offset: 0x2968F18 VA: 0x2968F18
	public void ShowHighlightState() { }

	// RVA: 0x2969000 Offset: 0x2969000 VA: 0x2969000
	public void SetExposureAllowedPopup(UIPopupWindowController popup) { }

	// RVA: 0x2969110 Offset: 0x2969110 VA: 0x2969110 Slot: 58
	public override void SetFromInfo(UINavigationUtil.UINavigationFrom from, string fromInfo, EUGCScene scene) { }

	// RVA: 0x29692AC Offset: 0x29692AC VA: 0x29692AC Slot: 57
	public override void SetSlotInfo(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x2969078 Offset: 0x2969078 VA: 0x2969078
	private void RefreshExposureContext() { }

	// RVA: 0x29694EC Offset: 0x29694EC VA: 0x29694EC
	public void .ctor() { }

	// RVA: 0x29695BC Offset: 0x29695BC VA: 0x29695BC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x29696EC Offset: 0x29696EC VA: 0x29696EC
	private void <OnSlotInit>b__9_0() { }

	[CompilerGenerated]
	// RVA: 0x2969CB0 Offset: 0x2969CB0 VA: 0x2969CB0
	private void <OnSlotInit>b__9_1() { }

	[CompilerGenerated]
	// RVA: 0x2969ED8 Offset: 0x2969ED8 VA: 0x2969ED8
	private void <OnSlotInit>b__9_2() { }

	[CompilerGenerated]
	// RVA: 0x2969F4C Offset: 0x2969F4C VA: 0x2969F4C
	private void <OnSlotInit>b__9_3() { }

	[CompilerGenerated]
	// RVA: 0x296A08C Offset: 0x296A08C VA: 0x296A08C
	private void <OnSlotInit>b__9_4() { }

	[CompilerGenerated]
	// RVA: 0x296A174 Offset: 0x296A174 VA: 0x296A174
	private void <OnSlotInit>b__9_5() { }

	[CompilerGenerated]
	// RVA: 0x296A5D4 Offset: 0x296A5D4 VA: 0x296A5D4
	private void <OnSlotInit>b__9_6() { }

	[CompilerGenerated]
	// RVA: 0x296A848 Offset: 0x296A848 VA: 0x296A848
	private void <OnSlotInit>b__9_7() { }

	[CompilerGenerated]
	// RVA: 0x296A86C Offset: 0x296A86C VA: 0x296A86C
	private bool <OnSlotInit>b__9_8() { }

	[CompilerGenerated]
	// RVA: 0x296A888 Offset: 0x296A888 VA: 0x296A888
	private void <OnSlotInit>b__9_9() { }

	[CompilerGenerated]
	// RVA: 0x296A8FC Offset: 0x296A8FC VA: 0x296A8FC
	private void <OnSlotInit>b__9_10() { }

	[CompilerGenerated]
	// RVA: 0x296A970 Offset: 0x296A970 VA: 0x296A970
	private bool <OnSlotInit>b__9_11() { }

	[CompilerGenerated]
	// RVA: 0x296AA40 Offset: 0x296AA40 VA: 0x296AA40
	private void <OnSlotInit>b__9_12() { }

	[CompilerGenerated]
	// RVA: 0x296AC18 Offset: 0x296AC18 VA: 0x296AC18
	private void <OnSlotInit>b__9_13() { }

	[CompilerGenerated]
	// RVA: 0x296AC38 Offset: 0x296AC38 VA: 0x296AC38
	private bool <OnSlotInit>b__9_14() { }

	[CompilerGenerated]
	// RVA: 0x296AC3C Offset: 0x296AC3C VA: 0x296AC3C
	private void <OnSlotInit>b__9_15() { }

	[CompilerGenerated]
	// RVA: 0x296AC40 Offset: 0x296AC40 VA: 0x296AC40
	private void <OnSlotInit>b__9_16() { }

	// RVA: 0x296ACE0 Offset: 0x296ACE0 VA: 0x296ACE0
	public void <>iFixBaseProxy_OnSlotInit() { }

	// RVA: 0x296AD98 Offset: 0x296AD98 VA: 0x296AD98
	public void <>iFixBaseProxy_SetFromInfo(UINavigationUtil.UINavigationFrom P0, string P1, EUGCScene P2) { }

	// RVA: 0x296AE30 Offset: 0x296AE30 VA: 0x296AE30
	public void <>iFixBaseProxy_SetSlotInfo(SceneEditSlotInfo P0) { }
}
