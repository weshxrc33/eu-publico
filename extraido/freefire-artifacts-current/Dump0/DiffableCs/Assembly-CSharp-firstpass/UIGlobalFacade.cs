// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public static class UIGlobalFacade // TypeDefIndex: 41514
{

	// Fields
	private static UIGlobalFacadeInterface m_Impl; // 0x0

	// Methods

	// RVA: 0x13D4EA8 Offset: 0x13D4EA8 VA: 0x13D4EA8
	public static void SetImpl(UIGlobalFacadeInterface impl) { }

	// RVA: 0x13D4F68 Offset: 0x13D4F68 VA: 0x13D4F68
	public static void PlayButtonClickSound(string soundID, string delaySoundId = "", float delayTime = 0, bool isCustom = false, EUIAudioSubBusType busType = 4) { }

	// RVA: 0x13D50D8 Offset: 0x13D50D8 VA: 0x13D50D8
	public static void RegisterKeyAction(string name, UIButton btn) { }

	// RVA: 0x13D525C Offset: 0x13D525C VA: 0x13D525C
	public static bool CheckIsInSpectatorSoundRange(Vector3 pos, uint resourceID) { }

	// RVA: 0x13D53C0 Offset: 0x13D53C0 VA: 0x13D53C0
	public static void SetNetworkTextureLoadingSprite(UISprite loadingSprite) { }

	// RVA: 0x13D5544 Offset: 0x13D5544 VA: 0x13D5544
	public static uint GameDelayCall(float delayTime, Action action, bool isRepeated = false) { }

	// RVA: 0x13D56A0 Offset: 0x13D56A0 VA: 0x13D56A0
	public static void CancelGameDelayCall(uint id) { }

	// RVA: 0x13D57D0 Offset: 0x13D57D0 VA: 0x13D57D0
	public static float GetInternalAudioVolume(float volume) { }

	// RVA: 0x13D5910 Offset: 0x13D5910 VA: 0x13D5910
	public static Renderer FindRenderInUMA(GameObject go) { }

	// RVA: 0x13D5A44 Offset: 0x13D5A44 VA: 0x13D5A44
	public static bool GetEnableUICameraSkipCulling() { }

	// RVA: 0x13D5B84 Offset: 0x13D5B84 VA: 0x13D5B84
	public static bool GetEnableCollectOnWillRenderObject() { }

	// RVA: 0x13D5CC4 Offset: 0x13D5CC4 VA: 0x13D5CC4
	public static int GetCustomUIAtlasReleaserPendingCount() { }

	// RVA: 0x13D5E04 Offset: 0x13D5E04 VA: 0x13D5E04
	public static int GetCustomUIAtlasReleaserAtlasNum() { }

	// RVA: 0x13D5F44 Offset: 0x13D5F44 VA: 0x13D5F44
	public static int GetCustomUIAtlasReleaserContinuousFrameNum() { }

	// RVA: 0x13D6084 Offset: 0x13D6084 VA: 0x13D6084
	public static bool GetEnableNGUIRaycastNonAlloc() { }

	// RVA: 0x13D61C4 Offset: 0x13D61C4 VA: 0x13D61C4
	public static void ReportUIException(string msg, bool rethrow, bool showWindow) { }

	// RVA: 0x13D6310 Offset: 0x13D6310 VA: 0x13D6310
	public static bool GetEnableNGUIWidgetUpdateOpt() { }

	// RVA: 0x13D6450 Offset: 0x13D6450 VA: 0x13D6450
	public static bool GetEnableNGUIActiveByScale() { }

	// RVA: 0x13D6590 Offset: 0x13D6590 VA: 0x13D6590
	public static bool GetEnableNGUIWidgetHasChangedReadOnce() { }

	// RVA: 0x13D66D0 Offset: 0x13D66D0 VA: 0x13D66D0
	public static bool GetUIAnimatedAlphaOpt() { }

	// RVA: 0x13D6810 Offset: 0x13D6810 VA: 0x13D6810
	public static bool GetEnableUIMeshValidation() { }

	// RVA: 0x13D6950 Offset: 0x13D6950 VA: 0x13D6950
	public static bool GetUITable2UseFrameCreate() { }

	// RVA: 0x13D6A90 Offset: 0x13D6A90 VA: 0x13D6A90
	public static void OnPlayerPrefsUtilSave() { }

	// RVA: 0x13D6BCC Offset: 0x13D6BCC VA: 0x13D6BCC
	public static void DebuggerLog(string log) { }

	// RVA: 0x13D6CFC Offset: 0x13D6CFC VA: 0x13D6CFC
	public static bool NGUICallCreatePanelOptimization() { }

	// RVA: 0x13D6E3C Offset: 0x13D6E3C VA: 0x13D6E3C
	public static bool NGUIGridListOptimization() { }

	// RVA: 0x13D6F7C Offset: 0x13D6F7C VA: 0x13D6F7C
	public static bool GetEnableLegacyOnWillRenderObjectRegister() { }

	// RVA: 0x13D70BC Offset: 0x13D70BC VA: 0x13D70BC
	public static bool GetEnableUISpriteOptimizationOnLowMemory() { }

	// RVA: 0x13D71FC Offset: 0x13D71FC VA: 0x13D71FC
	public static bool GetEnableScreenResizeListOpt() { }

	// RVA: 0x13D733C Offset: 0x13D733C VA: 0x13D733C
	public static bool GetEnableUIGeometryPool() { }

	// RVA: 0x13D747C Offset: 0x13D747C VA: 0x13D747C
	public static bool GetEnableUITableRepositionOptimize() { }

	// RVA: 0x13D75BC Offset: 0x13D75BC VA: 0x13D75BC
	public static bool GetEnableUIInputEnsureGeometry() { }

	// RVA: 0x13D76FC Offset: 0x13D76FC VA: 0x13D76FC
	public static bool GetInspectMobileInput() { }

	// RVA: 0x13D783C Offset: 0x13D783C VA: 0x13D783C
	public static bool GetFixUIInput_iPad26NumPad() { }

	// RVA: 0x13D797C Offset: 0x13D797C VA: 0x13D797C
	private static void .cctor() { }
}
