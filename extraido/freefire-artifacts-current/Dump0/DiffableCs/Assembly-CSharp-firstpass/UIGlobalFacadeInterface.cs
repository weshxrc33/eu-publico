// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public interface UIGlobalFacadeInterface // TypeDefIndex: 41512
{

	// Methods

	//  Slot: 0
	public abstract void PlayButtonClickSound(string soundID, string delaySoundId, float delayTime, bool isCustom, EUIAudioSubBusType busType);

	//  Slot: 1
	public abstract bool CheckIsInSpectatorSoundRange(Vector3 pos, uint resourceIDs);

	//  Slot: 2
	public abstract void SetNetworkTextureLoadingSprite(UISprite loadingSprite);

	//  Slot: 3
	public abstract uint GameDelayCall(float delayTime, Action action, bool isRepeated = false);

	//  Slot: 4
	public abstract void CancelGameDelayCall(uint id);

	//  Slot: 5
	public abstract void RegisterKeyAction(string name, UIButton btn);

	//  Slot: 6
	public abstract float GetInternalAudioVolume(float volume);

	//  Slot: 7
	public abstract Renderer FindRenderInUMA(GameObject go);

	//  Slot: 8
	public abstract bool GetEnableUICameraSkipCulling();

	//  Slot: 9
	public abstract bool GetEnableCollectOnWillRenderObject();

	//  Slot: 10
	public abstract int GetCustomUIAtlasReleaserPendingCount();

	//  Slot: 11
	public abstract int GetCustomUIAtlasReleaserContinuousFrameNum();

	//  Slot: 12
	public abstract int GetCustomUIAtlasReleaserAtlasNum();

	//  Slot: 13
	public abstract bool GetEnableNGUIRaycastNonAlloc();

	//  Slot: 14
	public abstract void ReportUIException(string msg, bool rethrow, bool showWindow);

	//  Slot: 15
	public abstract bool GetEnableNGUIWidgetUpdateOpt();

	//  Slot: 16
	public abstract bool GetEnableNGUIActiveByScale();

	//  Slot: 17
	public abstract bool GetEnableNGUIWidgetHasChangedReadOnce();

	//  Slot: 18
	public abstract bool GetEnableUIMeshValidation();

	//  Slot: 19
	public abstract bool GetUIAnimatedAlphaOpt();

	//  Slot: 20
	public abstract bool GetUITable2UseFrameCreate();

	//  Slot: 21
	public abstract void OnPlayerPrefsUtilSave();

	//  Slot: 22
	public abstract void DebuggerLog(string log);

	//  Slot: 23
	public abstract bool NGUICallCreatePanelOptimization();

	//  Slot: 24
	public abstract bool NGUIGridListOptimization();

	//  Slot: 25
	public abstract bool GetEnableLegacyOnWillRenderObjectRegister();

	//  Slot: 26
	public abstract bool GetEnableUISpriteOptimizationOnLowMemory();

	//  Slot: 27
	public abstract bool GetEnableScreenResizeListOpt();

	//  Slot: 28
	public abstract bool GetEnableUIGeometryPool();

	//  Slot: 29
	public abstract bool GetEnableUITableRepositionOptimize();

	//  Slot: 30
	public abstract bool GetEnableUIInputEnsureGeometry();

	//  Slot: 31
	public abstract bool GetInspectMobileInput();

	//  Slot: 32
	public abstract bool GetFixUIInput_iPad26NumPad();
}
