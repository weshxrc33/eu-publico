// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditResNodeItemController : UIEasyListItemController // TypeDefIndex: 18807
{

	// Fields
	private UIHudSceneEditResItemView m_View; // 0xC8
	private Action<UIHudSceneEditResNodeItemController> m_ItemSelectedCallback; // 0xD0
	private Action<UIHudSceneEditResNodeItemController> m_ExpandCallback; // 0xD8
	private Action m_VisibleChangedCallback; // 0xE0
	private const float m_OffsetX = 30;
	public const float ITEM_HEIGHT = 50;
	public const float HALF_ITEM_HEIGHT = 25;
	private UIHudSceneEditResRowData m_RowData; // 0xE8
	private SceneEditObjectBase m_SceneEditObj; // 0xF0
	private int m_Hierarchy; // 0xF8
	private float m_InitPosX; // 0xFC
	private float m_FrameInitPosX; // 0x100
	private float m_HighlightInitPosX; // 0x104
	private int m_FrameInitWidth; // 0x108
	private int m_HighlightInitWidth; // 0x10C
	private SceneEditAgent m_Agent; // 0x110

	// Properties
	public SceneEditObjectBase SceneEditObj { get; }
	public SceneEditAgent Agent { get; }

	// Methods

	// RVA: 0x28EA884 Offset: 0x28EA884 VA: 0x28EA884
	public SceneEditObjectBase get_SceneEditObj() { }

	// RVA: 0x28F18BC Offset: 0x28F18BC VA: 0x28F18BC
	public SceneEditAgent get_Agent() { }

	// RVA: 0x28F19CC Offset: 0x28F19CC VA: 0x28F19CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x28F1A78 Offset: 0x28F1A78 VA: 0x28F1A78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28F1E3C Offset: 0x28F1E3C VA: 0x28F1E3C Slot: 3
	public override string ToString() { }

	// RVA: 0x28EA448 Offset: 0x28EA448 VA: 0x28EA448
	public void SetCallback(Action<UIHudSceneEditResNodeItemController> selectedCallback, Action<UIHudSceneEditResNodeItemController> expandCallback, Action visibleChangedCallback) { }

	// RVA: 0x28F1EAC Offset: 0x28F1EAC VA: 0x28F1EAC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x28EA8E4 Offset: 0x28EA8E4 VA: 0x28EA8E4
	public void SetItemName(string customizedName) { }

	// RVA: 0x28F2424 Offset: 0x28F2424 VA: 0x28F2424
	private void SetRetract() { }

	// RVA: 0x28F2648 Offset: 0x28F2648 VA: 0x28F2648
	private void OnBackgroundClick() { }

	// RVA: 0x28F26C8 Offset: 0x28F26C8 VA: 0x28F26C8
	private void OnArrowClick() { }

	// RVA: 0x28F275C Offset: 0x28F275C VA: 0x28F275C
	private void OnVisibleBtnClick() { }

	// RVA: 0x28F286C Offset: 0x28F286C VA: 0x28F286C
	private void SetSceneObjectVisible(SceneEditObjectBase obj, bool visible) { }

	// RVA: 0x28F2A8C Offset: 0x28F2A8C VA: 0x28F2A8C
	private void SetMultiSelectToggle(bool selected) { }

	// RVA: 0x28F2B20 Offset: 0x28F2B20 VA: 0x28F2B20
	private void RefreshVisibleToggle() { }

	// RVA: 0x28F2BE0 Offset: 0x28F2BE0 VA: 0x28F2BE0
	private void RefreshHighLight(bool selected, bool parentSelected) { }

	// RVA: 0x28F2C8C Offset: 0x28F2C8C VA: 0x28F2C8C
	private void RefreshArrowColor(bool selected, bool parentSelected) { }

	// RVA: 0x28F2D88 Offset: 0x28F2D88 VA: 0x28F2D88
	private void RefreshVisibleToggleColor(bool selected, bool parentSelected) { }

	// RVA: 0x28F2EBC Offset: 0x28F2EBC VA: 0x28F2EBC
	private void RefreshLabelColor(bool selected, bool parentSelected) { }

	// RVA: 0x28F3038 Offset: 0x28F3038 VA: 0x28F3038
	private void SetViewState(UIHudSceneEditResNodeItemController.EViewState state) { }

	// RVA: 0x28F0E28 Offset: 0x28F0E28 VA: 0x28F0E28
	public void RefreshItem() { }

	// RVA: 0x28F3288 Offset: 0x28F3288 VA: 0x28F3288
	public void .ctor() { }

	// RVA: 0x28F3290 Offset: 0x28F3290 VA: 0x28F3290
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x28F3298 Offset: 0x28F3298 VA: 0x28F3298
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EViewState // TypeDefIndex: 18805
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditResNodeItemController.EViewState Normal = 0;
	public const UIHudSceneEditResNodeItemController.EViewState MultiSelect = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18806
{

	// Fields
	public static readonly UIHudSceneEditResNodeItemController.<>c <>9; // 0x0
	public static MatchEvaluator <>9__25_0; // 0x8

	// Methods

	// RVA: 0x28F32A0 Offset: 0x28F32A0 VA: 0x28F32A0
	private static void .cctor() { }

	// RVA: 0x28F3304 Offset: 0x28F3304 VA: 0x28F3304
	public void .ctor() { }

	// RVA: 0x28F330C Offset: 0x28F330C VA: 0x28F330C
	internal string <SetViewData>b__25_0(Match m) { }
}
