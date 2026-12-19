// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public static class UGCTutorialGuideWidgetHelper // TypeDefIndex: 33189
{

	// Fields
	private const int ITEM_PANEL_DRAG_GUIDE_INDEX = 22;
	private const int ITEM_PANEL_DRAG_GUIDE2_INDEX = 23;
	public const int GUIDE_DEPTH_OFFSET_ABOVE_POPUP = 2;
	public const string REGISTRY_KEY_ADJUST_ATTRIBUTE_BTN = "SceneEdit_Adjust_AttributeBtn";
	public const string REGISTRY_KEY_INSPECTOR_CLOSE_BTN = "SceneEdit_Inspector_CloseBtn";
	public const string REGISTRY_KEY_ITEM_FUNC_COLOR_BTN = "SceneEdit_ItemAttribute_ColorBtn";
	public const string REGISTRY_KEY_SCENE_EDIT_PLAY_BTN = "SceneEdit_Option_PlayBtn";
	public const string REGISTRY_KEY_SCENE_EDIT_EXIT_PREVIEW_BTN = "SceneEdit_Option_ExitPreviewBtn";
	public const string REGISTRY_KEY_SCENE_EDIT_BACK_BTN = "SceneEdit_LeftOption_BackBtn";
	public const string REGISTRY_KEY_EXIT_EDITOR_SAVE_AND_PUBLISH_BTN = "ExitEditor_SaveAndPublishBtn";
	public const string REGISTRY_KEY_PUBLISH_CHECK_PUBLISH_BTN = "PublishCheck_PublishBtn";
	public const string REGISTRY_KEY_PREFIX_COLOR_WHEEL_PRESET = "ColorWheel_Preset_";
	public const string REGISTRY_KEY_COLOR_WHEEL_POPUP_CONTENT = "ColorWheel_PopupContent";

	// Methods

	// RVA: 0x58B67AC Offset: 0x58B67AC VA: 0x58B67AC
	public static UIWidget FindItemPanelViewWidget(int viewVarIndex) { }

	// RVA: 0x58B6B1C Offset: 0x58B6B1C VA: 0x58B6B1C
	public static UIWidget FindItemPanelDragGuide() { }

	// RVA: 0x58B6B68 Offset: 0x58B6B68 VA: 0x58B6B68
	public static UIWidget FindItemPanelSubTypeTabWidget() { }

	// RVA: 0x58B6ECC Offset: 0x58B6ECC VA: 0x58B6ECC
	public static void RegisterItemPanelWidgets() { }

	// RVA: 0x58B7060 Offset: 0x58B7060 VA: 0x58B7060
	public static string GetMainTabRegistryKey(int tabIndex) { }

	// RVA: 0x58B7110 Offset: 0x58B7110 VA: 0x58B7110
	public static UIScrollView FindSliderScrollView() { }

	// RVA: 0x58B735C Offset: 0x58B735C VA: 0x58B735C
	public static UIWidget FindMainTabWidget(int tabIndex) { }

	// RVA: 0x58B7604 Offset: 0x58B7604 VA: 0x58B7604
	public static bool IsMainTabVisibleInScrollView(UIScrollView scrollView, UIWidget tabWidget) { }

	// RVA: 0x58B792C Offset: 0x58B792C VA: 0x58B792C
	public static void RegisterMainTabWidget(int tabIndex) { }

	// RVA: 0x58B7BE4 Offset: 0x58B7BE4 VA: 0x58B7BE4
	public static string GetItemCellRegistryKey(uint prefabId) { }

	// RVA: 0x58B3CE4 Offset: 0x58B3CE4 VA: 0x58B3CE4
	public static void RegisterItemCellWidget(uint prefabId) { }

	[IDTag(2)]
	// RVA: 0x58B7C94 Offset: 0x58B7C94 VA: 0x58B7C94
	public static bool TryGetPopupAdjustedGuideDepth(UIWidget targetWidget, out int targetDepth) { }

	[IDTag(3)]
	// RVA: 0x58B7DE8 Offset: 0x58B7DE8 VA: 0x58B7DE8
	public static bool TryGetPopupAdjustedGuideDepth(GameObject targetObject, out int targetDepth) { }

	[IDTag(4)]
	// RVA: 0x58B8158 Offset: 0x58B8158 VA: 0x58B8158
	public static bool TryGetPopupAdjustedGuideDepth(Transform targetTransform, out int targetDepth) { }

	[IDTag(1)]
	// RVA: 0x58B7D04 Offset: 0x58B7D04 VA: 0x58B7D04
	public static bool TryGetPopupAdjustedGuideDepth(UIWidget targetWidget, int offsetAbovePopup, out int targetDepth) { }

	[IDTag(0)]
	// RVA: 0x58B7EC4 Offset: 0x58B7EC4 VA: 0x58B7EC4
	public static bool TryGetPopupAdjustedGuideDepth(Transform targetTransform, int offsetAbovePopup, out int targetDepth) { }

	// RVA: 0x58B81C8 Offset: 0x58B81C8 VA: 0x58B81C8
	public static string GetColorWheelPresetHexKey(string hex) { }

	// RVA: 0x58B82D4 Offset: 0x58B82D4 VA: 0x58B82D4
	public static void RegisterItemAdjustAttributeButton() { }

	// RVA: 0x58B85D8 Offset: 0x58B85D8 VA: 0x58B85D8
	public static void RegisterInspectorCloseButton() { }

	// RVA: 0x58B88DC Offset: 0x58B88DC VA: 0x58B88DC
	public static void RegisterItemAttributeColorButtonIfPresent() { }

	// RVA: 0x58B8C5C Offset: 0x58B8C5C VA: 0x58B8C5C
	public static void RegisterSceneEditPlayButton() { }

	// RVA: 0x58B8F60 Offset: 0x58B8F60 VA: 0x58B8F60
	public static void RegisterSceneEditExitPreviewButton() { }

	// RVA: 0x58B9264 Offset: 0x58B9264 VA: 0x58B9264
	public static void RegisterSceneEditBackButton() { }

	// RVA: 0x58B9568 Offset: 0x58B9568 VA: 0x58B9568
	public static void RegisterExitEditorSaveAndPublishButton() { }

	// RVA: 0x58B986C Offset: 0x58B986C VA: 0x58B986C
	public static void RegisterColorWheelPresetItems() { }

	// RVA: 0x58B9C20 Offset: 0x58B9C20 VA: 0x58B9C20
	public static void RegisterColorWheelPopupContent() { }

	// RVA: 0x58B9F24 Offset: 0x58B9F24 VA: 0x58B9F24
	public static void RegisterPublishCheckPublishButton(UIUGCMyWorksPublishCheckController ctrl) { }
}
