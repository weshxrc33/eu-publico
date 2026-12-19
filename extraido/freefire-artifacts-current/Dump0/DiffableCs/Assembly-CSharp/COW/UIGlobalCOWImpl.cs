// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIGlobalCOWImpl : UIGlobalFacadeInterface // TypeDefIndex: 24597
{

	// Fields
	private const string LOADING_SPRITENAME = "";

	// Methods

	// RVA: 0x44633D0 Offset: 0x44633D0 VA: 0x44633D0 Slot: 8
	public void CancelGameDelayCall(uint id) { }

	// RVA: 0x4463490 Offset: 0x4463490 VA: 0x4463490 Slot: 5
	public bool CheckIsInSpectatorSoundRange(Vector3 pos, uint resouceId) { }

	// RVA: 0x4463528 Offset: 0x4463528 VA: 0x4463528 Slot: 7
	public uint GameDelayCall(float delayTime, Action action, bool isRepeated = false) { }

	// RVA: 0x4463614 Offset: 0x4463614 VA: 0x4463614 Slot: 10
	public float GetInternalAudioVolume(float volume) { }

	// RVA: 0x4463898 Offset: 0x4463898 VA: 0x4463898 Slot: 4
	public void PlayButtonClickSound(string soundID, string delaySoundId, float delayTime, bool isCustom, EUIAudioSubBusType busType) { }

	// RVA: 0x4463CC4 Offset: 0x4463CC4 VA: 0x4463CC4 Slot: 9
	public void RegisterKeyAction(string name, UIButton btn) { }

	// RVA: 0x4463D3C Offset: 0x4463D3C VA: 0x4463D3C Slot: 6
	public void SetNetworkTextureLoadingSprite(UISprite loadingSprite) { }

	// RVA: 0x4463E9C Offset: 0x4463E9C VA: 0x4463E9C Slot: 11
	public Renderer FindRenderInUMA(GameObject go) { }

	// RVA: 0x4464538 Offset: 0x4464538 VA: 0x4464538 Slot: 12
	public bool GetEnableUICameraSkipCulling() { }

	// RVA: 0x44645F4 Offset: 0x44645F4 VA: 0x44645F4 Slot: 13
	public bool GetEnableCollectOnWillRenderObject() { }

	// RVA: 0x44646B0 Offset: 0x44646B0 VA: 0x44646B0 Slot: 14
	public int GetCustomUIAtlasReleaserPendingCount() { }

	// RVA: 0x4464764 Offset: 0x4464764 VA: 0x4464764 Slot: 15
	public int GetCustomUIAtlasReleaserContinuousFrameNum() { }

	// RVA: 0x4464818 Offset: 0x4464818 VA: 0x4464818 Slot: 16
	public int GetCustomUIAtlasReleaserAtlasNum() { }

	// RVA: 0x44648CC Offset: 0x44648CC VA: 0x44648CC Slot: 17
	public bool GetEnableNGUIRaycastNonAlloc() { }

	// RVA: 0x4464988 Offset: 0x4464988 VA: 0x4464988 Slot: 18
	public void ReportUIException(string msg, bool rethrow, bool showWindow) { }

	// RVA: 0x4464AA0 Offset: 0x4464AA0 VA: 0x4464AA0 Slot: 19
	public bool GetEnableNGUIWidgetUpdateOpt() { }

	// RVA: 0x4464BE0 Offset: 0x4464BE0 VA: 0x4464BE0 Slot: 20
	public bool GetEnableNGUIActiveByScale() { }

	// RVA: 0x4464C9C Offset: 0x4464C9C VA: 0x4464C9C Slot: 21
	public bool GetEnableNGUIWidgetHasChangedReadOnce() { }

	// RVA: 0x4464D58 Offset: 0x4464D58 VA: 0x4464D58 Slot: 22
	public bool GetEnableUIMeshValidation() { }

	// RVA: 0x4464E14 Offset: 0x4464E14 VA: 0x4464E14 Slot: 24
	public bool GetUITable2UseFrameCreate() { }

	// RVA: 0x4464ED0 Offset: 0x4464ED0 VA: 0x4464ED0 Slot: 32
	public bool GetEnableUIGeometryPool() { }

	// RVA: 0x4464F8C Offset: 0x4464F8C VA: 0x4464F8C Slot: 33
	public bool GetEnableUITableRepositionOptimize() { }

	// RVA: 0x4465048 Offset: 0x4465048 VA: 0x4465048 Slot: 23
	public bool GetUIAnimatedAlphaOpt() { }

	// RVA: 0x4465104 Offset: 0x4465104 VA: 0x4465104 Slot: 25
	public void OnPlayerPrefsUtilSave() { }

	// RVA: 0x446520C Offset: 0x446520C VA: 0x446520C Slot: 26
	public void DebuggerLog(string log) { }

	// RVA: 0x44652D4 Offset: 0x44652D4 VA: 0x44652D4 Slot: 27
	public bool NGUICallCreatePanelOptimization() { }

	// RVA: 0x4465390 Offset: 0x4465390 VA: 0x4465390 Slot: 28
	public bool NGUIGridListOptimization() { }

	// RVA: 0x446544C Offset: 0x446544C VA: 0x446544C Slot: 29
	public bool GetEnableLegacyOnWillRenderObjectRegister() { }

	// RVA: 0x4465508 Offset: 0x4465508 VA: 0x4465508 Slot: 30
	public bool GetEnableUISpriteOptimizationOnLowMemory() { }

	// RVA: 0x4465600 Offset: 0x4465600 VA: 0x4465600 Slot: 31
	public bool GetEnableScreenResizeListOpt() { }

	// RVA: 0x44656BC Offset: 0x44656BC VA: 0x44656BC Slot: 34
	public bool GetEnableUIInputEnsureGeometry() { }

	// RVA: 0x4465778 Offset: 0x4465778 VA: 0x4465778 Slot: 35
	public bool GetInspectMobileInput() { }

	// RVA: 0x44657D4 Offset: 0x44657D4 VA: 0x44657D4 Slot: 36
	public bool GetFixUIInput_iPad26NumPad() { }

	// RVA: 0x44658D8 Offset: 0x44658D8 VA: 0x44658D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 24596
{

	// Fields
	public ResourceID delay_sound_resID; // 0x10
	public int realBusType; // 0x14

	// Methods

	// RVA: 0x4463CBC Offset: 0x4463CBC VA: 0x4463CBC
	public void .ctor() { }

	// RVA: 0x44658E0 Offset: 0x44658E0 VA: 0x44658E0
	internal void <PlayButtonClickSound>b__0() { }
}
