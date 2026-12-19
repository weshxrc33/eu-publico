// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCHudEditorController : UIPopupWindowController // TypeDefIndex: 19471
{

	// Fields
	private UIUGCHudEditorView m_View; // 0xF0
	private UGCEditPanel m_EditPanel; // 0xF8
	private UIUGCHudWidgetSelectorController m_WidgetSelector; // 0x100
	private UIUGCHudWidgetInspectorController m_Inspector; // 0x108
	private UIUGCHudWidgetHierarchyController m_Hierarchy; // 0x110
	private UIModelUGCHudEdit m_Model; // 0x118
	private UIModelSceneEdit m_ModelScene; // 0x120
	private List<UGCHudWidget> m_HudWidgetList; // 0x128
	private UGCHudPrefabRoot m_PrefabRoot; // 0x130
	private UGCHudWidget m_CurrentWidget; // 0x138
	private Action m_CloseAction; // 0x140
	private float PANEL_MIN_ZOOM_RATIO; // 0x148
	private float PANEL_MAX_ZOOM_RATIO; // 0x14C
	private Color m_TransformDefaultColor; // 0x150
	private Color m_TransformChangeColor; // 0x160
	private uint m_DelayHideTransformInfoId; // 0x170
	public static uint MaxHierarchy; // 0x0
	private bool m_ShowHudBg; // 0x174
	private bool m_IsDirty; // 0x175
	private Vector2 m_MouseCurrentPos; // 0x178
	private Color m_FrameDefaultColor; // 0x180
	private Color m_FrameChangeColor; // 0x190

	// Properties
	public bool IsDirty { get; }

	// Methods

	// RVA: 0x2BE63B4 Offset: 0x2BE63B4 VA: 0x2BE63B4
	public bool get_IsDirty() { }

	// RVA: 0x2BE78C8 Offset: 0x2BE78C8 VA: 0x2BE78C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BE7974 Offset: 0x2BE7974 VA: 0x2BE7974 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BE8B98 Offset: 0x2BE8B98 VA: 0x2BE8B98 Slot: 40
	public override void Hide() { }

	// RVA: 0x2BE8D44 Offset: 0x2BE8D44 VA: 0x2BE8D44 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2BE4004 Offset: 0x2BE4004 VA: 0x2BE4004
	public void SetData(LEJFMDDMNOH prefabData) { }

	// RVA: 0x2BE8C04 Offset: 0x2BE8C04 VA: 0x2BE8C04
	private void StopAllTutorial() { }

	// RVA: 0x2BE9588 Offset: 0x2BE9588 VA: 0x2BE9588
	private void OnDragGroundGuide(int value) { }

	// RVA: 0x2BE9688 Offset: 0x2BE9688 VA: 0x2BE9688
	private void OnZoomGroundGuide(int value) { }

	// RVA: 0x2BE9780 Offset: 0x2BE9780 VA: 0x2BE9780
	private void OnUnShelectGuide(int value) { }

	// RVA: 0x2BE9880 Offset: 0x2BE9880 VA: 0x2BE9880
	private void OnCreateButtonGuide(int value) { }

	// RVA: 0x2BE99D8 Offset: 0x2BE99D8 VA: 0x2BE99D8
	private void OnCategoryGuide(int value) { }

	// RVA: 0x2BE4360 Offset: 0x2BE4360 VA: 0x2BE4360
	public void SetCloseCallback(Action close) { }

	// RVA: 0x2BE9B54 Offset: 0x2BE9B54 VA: 0x2BE9B54
	private void OnCloseBtnClick() { }

	// RVA: 0x2BE9BB8 Offset: 0x2BE9BB8 VA: 0x2BE9BB8
	private void RefreshCommandBtn() { }

	// RVA: 0x2BE9CD8 Offset: 0x2BE9CD8 VA: 0x2BE9CD8
	private void OnUndoClick() { }

	// RVA: 0x2BE9D40 Offset: 0x2BE9D40 VA: 0x2BE9D40
	private void OnRedoClick() { }

	// RVA: 0x2BE9DA8 Offset: 0x2BE9DA8 VA: 0x2BE9DA8
	private void OnInputBtnClick() { }

	// RVA: 0x2BEA140 Offset: 0x2BEA140 VA: 0x2BEA140
	private void OnLabelBtnClick() { }

	// RVA: 0x2BEA1A4 Offset: 0x2BEA1A4 VA: 0x2BEA1A4
	private void OnImageBtnClick() { }

	// RVA: 0x2BEA208 Offset: 0x2BEA208 VA: 0x2BEA208
	private void OnButtonBtnClick() { }

	// RVA: 0x2BEA26C Offset: 0x2BEA26C VA: 0x2BEA26C
	private void OnEmptyBtnClick() { }

	// RVA: 0x2BEA2D0 Offset: 0x2BEA2D0 VA: 0x2BEA2D0
	private void OnHudBtnClick() { }

	// RVA: 0x2BE9E0C Offset: 0x2BE9E0C VA: 0x2BE9E0C
	private UGCHudWidget CreateHudItem(UGCHudWidgetType hudType) { }

	// RVA: 0x2BEA384 Offset: 0x2BEA384 VA: 0x2BEA384
	private void OnPressHudItem(GameObject target, bool pressed) { }

	// RVA: 0x2BEA7A0 Offset: 0x2BEA7A0 VA: 0x2BEA7A0
	private void OnClickPanel() { }

	// RVA: 0x2BEA92C Offset: 0x2BEA92C VA: 0x2BEA92C
	private void OnCurrentHudItemChanged(UGCHudWidget widget) { }

	// RVA: 0x2BEC4C0 Offset: 0x2BEC4C0 VA: 0x2BEC4C0
	private void OnAddHudWidget(UGCHudWidget widget) { }

	// RVA: 0x2BEC764 Offset: 0x2BEC764 VA: 0x2BEC764
	private void OnRemoveHudWidget(UGCHudWidget widget) { }

	// RVA: 0x2BEC9FC Offset: 0x2BEC9FC VA: 0x2BEC9FC
	private void OnCloneHudWidget(UGCHudWidget widget) { }

	// RVA: 0x2BECA88 Offset: 0x2BECA88 VA: 0x2BECA88
	private void OnPinchAndSpreadPanel(float start, float end) { }

	// RVA: 0x2BEB2D0 Offset: 0x2BEB2D0 VA: 0x2BEB2D0
	private void InitWidgetTransformShow() { }

	// RVA: 0x2BECE30 Offset: 0x2BECE30 VA: 0x2BECE30
	private void OnWidgetPositionChanged() { }

	// RVA: 0x2BED2B0 Offset: 0x2BED2B0 VA: 0x2BED2B0
	private void OnWidgetSizeChanged() { }

	// RVA: 0x2BED560 Offset: 0x2BED560 VA: 0x2BED560
	private void OnWidgetRotationChanged() { }

	// RVA: 0x2BED83C Offset: 0x2BED83C VA: 0x2BED83C
	private void OnWidgetNameChanged() { }

	// RVA: 0x2BED910 Offset: 0x2BED910 VA: 0x2BED910
	private void OnWidgetParentChanged(Transform parent) { }

	// RVA: 0x2BECC5C Offset: 0x2BECC5C VA: 0x2BECC5C
	private void SetTransformInfoColor(UIWidget widget, Color c) { }

	// RVA: 0x2BE91BC Offset: 0x2BE91BC VA: 0x2BE91BC
	private void CancelDelayHideTransformInfo() { }

	// RVA: 0x2BED9FC Offset: 0x2BED9FC VA: 0x2BED9FC
	public void .ctor() { }

	// RVA: 0x2BEDAE4 Offset: 0x2BEDAE4 VA: 0x2BEDAE4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x2BEDB34 Offset: 0x2BEDB34 VA: 0x2BEDB34
	private void <OnCurrentHudItemChanged>b__49_0() { }

	// RVA: 0x2BEDB60 Offset: 0x2BEDB60 VA: 0x2BEDB60
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2BEDB68 Offset: 0x2BEDB68 VA: 0x2BEDB68
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x2BEDB70 Offset: 0x2BEDB70 VA: 0x2BEDB70
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
