// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public static class UGCUITools // TypeDefIndex: 33555
{

	// Fields
	private static List<UIWidget> s_WidgetList; // 0x0
	private static readonly Regex INVALID_CHAR_REG; // 0x8

	// Methods

	// RVA: 0x59BF6BC Offset: 0x59BF6BC VA: 0x59BF6BC
	public static string RGBToHEX(Color32 c) { }

	// RVA: 0x59BF7D0 Offset: 0x59BF7D0 VA: 0x59BF7D0
	public static void ResizeWidget(UIWidget w, UIWidget.Pivot pivot, float x, float y, bool keepAspectRatio = false, int minWidth = 2, int minHeight = 2, int maxWidth = 100000, int maxHeight = 100000) { }

	// RVA: 0x59C0AC4 Offset: 0x59C0AC4 VA: 0x59C0AC4
	public static void AdjustDepthByHierarchy(GameObject go) { }

	// RVA: 0x59C0CF4 Offset: 0x59C0CF4 VA: 0x59C0CF4
	public static void UpdateWidgetHorizontalAlignment(UGCHudWidget widget, int parentWidth) { }

	// RVA: 0x59C0DE4 Offset: 0x59C0DE4 VA: 0x59C0DE4
	public static void UpdateWidgetVerticalAlignment(UGCHudWidget widget, int parentHeight) { }

	// RVA: 0x59BACA8 Offset: 0x59BACA8 VA: 0x59BACA8
	public static void UpdateWidgetAlignment(UGCHudWidget widget) { }

	// RVA: 0x59C0ED4 Offset: 0x59C0ED4 VA: 0x59C0ED4
	public static Transform GetHudPrefabRoot(GameObject go) { }

	// RVA: 0x59C1004 Offset: 0x59C1004 VA: 0x59C1004
	public static uint GetHudMaxUniqueID(GameObject go) { }

	// RVA: 0x59C11E8 Offset: 0x59C11E8 VA: 0x59C11E8
	public static GameObject CreateHudWidget(UGCHudWidgetType widgetType, Transform parent) { }

	// RVA: 0x59C17F4 Offset: 0x59C17F4 VA: 0x59C17F4
	public static string GetHudWidgetIcon(UGCHudWidgetType widgetType) { }

	// RVA: 0x59C196C Offset: 0x59C196C VA: 0x59C196C
	public static string GetHudWidgetName(UGCHudWidgetType widgetType, uint uniqueId) { }

	[IDTag(1)]
	// RVA: 0x59C1A7C Offset: 0x59C1A7C VA: 0x59C1A7C
	public static string GetHudID(uint hudId) { }

	[IDTag(0)]
	// RVA: 0x59C1B38 Offset: 0x59C1B38 VA: 0x59C1B38
	public static uint GetHudID(string hudId) { }

	[IDTag(0)]
	// RVA: 0x59C1C14 Offset: 0x59C1C14 VA: 0x59C1C14
	public static string GetHudWidgetID(uint hudId, uint widgetId) { }

	[IDTag(1)]
	// RVA: 0x59C1D04 Offset: 0x59C1D04 VA: 0x59C1D04
	public static string GetHudWidgetID(string hudID, uint widgetId) { }

	// RVA: 0x59C1DB8 Offset: 0x59C1DB8 VA: 0x59C1DB8
	public static string GetWidgetUGCTypeName(UGCHudWidgetType widgetType) { }

	// RVA: 0x59C1FFC Offset: 0x59C1FFC VA: 0x59C1FFC
	public static bool CheckNameValidation(string name) { }

	// RVA: 0x59C20A8 Offset: 0x59C20A8 VA: 0x59C20A8
	public static string RemoveEmoji(string text) { }

	// RVA: 0x59C248C Offset: 0x59C248C VA: 0x59C248C
	private static bool IsBmpEmoji(char c) { }

	// RVA: 0x59C2560 Offset: 0x59C2560 VA: 0x59C2560
	private static void .cctor() { }
}
