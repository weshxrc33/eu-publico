// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TutorialManager : SingletonModule<TutorialManager> // TypeDefIndex: 19341
{

	// Fields
	private const string TutorialKey = "TutorialStep";
	private List<ulong> m_TutorialStepFlag; // 0x18
	private List<ulong> m_TutorialStepFlag_ThisLauncher; // 0x20
	private Dictionary<uint, List<TutorialSetting>> m_TutSettingsByBotAgentPromot; // 0x28
	private int stepFlagCount; // 0x30
	private CSVAsyncDataMap<uint, NewPlayerInGameGuideData> m_CSVDic; // 0x38
	private Dictionary<int, TutorialSetting> m_TutSettings; // 0x40
	private UITutorialIndicatorController m_TutController; // 0x48
	public TutorialVariant variant; // 0x50
	private static bool isNewbiePlayer; // 0x0
	private TutorialEventEnum m_CurTutorial; // 0x58
	private uint delayCallId; // 0x5C
	private uint delayCallIdScale; // 0x60
	private Action m_OnStop; // 0x68
	private Queue<UITutorialIndicatorController> m_ParallelControllerPool; // 0x70
	private Dictionary<uint, UITutorialIndicatorController> m_ParallelActiveControllers; // 0x78
	private HashSet<uint> m_ParallelActiveTutorials; // 0x80
	private Dictionary<uint, uint> m_ParallelDelayCallIds; // 0x88
	private Dictionary<uint, uint> m_ParallelDelayCallScaleIds; // 0x90
	private Dictionary<uint, Action> m_ParallelOnStopCallbacks; // 0x98

	// Properties
	private Dictionary<uint, List<TutorialSetting>> TutSettingsByBotAgentPromot { get; }
	private Dictionary<int, TutorialSetting> TutSettings { get; }

	// Methods

	// RVA: 0x2B5911C Offset: 0x2B5911C VA: 0x2B5911C
	private Dictionary<uint, List<TutorialSetting>> get_TutSettingsByBotAgentPromot() { }

	// RVA: 0x2B59774 Offset: 0x2B59774 VA: 0x2B59774
	private Dictionary<int, TutorialSetting> get_TutSettings() { }

	// RVA: 0x2B597E8 Offset: 0x2B597E8 VA: 0x2B597E8
	public TutorialEventEnum CurrentTutorialType() { }

	// RVA: 0x2B59840 Offset: 0x2B59840 VA: 0x2B59840
	public void ClearTutorialType() { }

	// RVA: 0x2B598A0 Offset: 0x2B598A0 VA: 0x2B598A0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x2B59DD8 Offset: 0x2B59DD8 VA: 0x2B59DD8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x2B59BEC Offset: 0x2B59BEC VA: 0x2B59BEC
	private void LoadCSV() { }

	// RVA: 0x2B59190 Offset: 0x2B59190 VA: 0x2B59190
	private void InitTutorialSettings() { }

	// RVA: 0x2B5A270 Offset: 0x2B5A270 VA: 0x2B5A270
	private bool GetBackendFlag(uint eventTypeId) { }

	// RVA: 0x2B5A338 Offset: 0x2B5A338 VA: 0x2B5A338
	public void Stop(TutorialEventEnum type = 360, bool noNeedCheckNextTuto = false, TutorialCloseType closeType = 0) { }

	// RVA: 0x2B5C65C Offset: 0x2B5C65C VA: 0x2B5C65C
	private void StopLast() { }

	// RVA: 0x2B5C73C Offset: 0x2B5C73C VA: 0x2B5C73C
	private void PlayTwoLineRepeatedShrink(float interval) { }

	// RVA: 0x2B5A774 Offset: 0x2B5A774 VA: 0x2B5A774
	private bool CheckAndShowNextTuto(TutorialEventEnum type) { }

	// RVA: 0x2B5D560 Offset: 0x2B5D560 VA: 0x2B5D560
	public static void SetReinstallEffective() { }

	// RVA: 0x2B5D64C Offset: 0x2B5D64C VA: 0x2B5D64C
	public bool IsFinished(TutorialEventEnum eventType) { }

	// RVA: 0x2B5D8B0 Offset: 0x2B5D8B0 VA: 0x2B5D8B0
	public bool IsNew(TutorialEventEnum eventType) { }

	// RVA: 0x2B5D9E4 Offset: 0x2B5D9E4 VA: 0x2B5D9E4
	public void SetTutorialFinish(TutorialEventEnum eventType) { }

	// RVA: 0x2B5DD00 Offset: 0x2B5DD00 VA: 0x2B5DD00
	public void SetTutorialNotFinish(TutorialEventEnum eventType) { }

	// RVA: 0x2B5DF84 Offset: 0x2B5DF84 VA: 0x2B5DF84
	public void ResetAllTutorial() { }

	// RVA: 0x2B5C9DC Offset: 0x2B5C9DC VA: 0x2B5C9DC
	public bool ShowTutorial(TutorialEventEnum eventType, UIButton bindBtn, UIWidget bindWidget, bool alwaysShow = false, bool isForceClickComplete = false, bool isMaskAll = false, TutorialWidgetVariable widgetVariable, AdjacentEdge targetEdge = 0, Vector3 hintOffsetPos, bool stopOnPressWithUIEventTrigger = true, bool hideCharacterWithNoBindWidget = true, ArrowCustomSettings arrowCustomSettings, Action OnStop, bool forceFinished = true) { }

	// RVA: 0x2B5FF7C Offset: 0x2B5FF7C VA: 0x2B5FF7C
	public void SetTutorialParams(TutorialEventEnum eventType, string param) { }

	// RVA: 0x2B600A0 Offset: 0x2B600A0 VA: 0x2B600A0
	public void RefreshTutorialPosition(Transform showTrans) { }

	// RVA: 0x2B604D0 Offset: 0x2B604D0 VA: 0x2B604D0
	public void RefreshTutorialWholePosition(Transform showTrans) { }

	// RVA: 0x2B6085C Offset: 0x2B6085C VA: 0x2B6085C
	public void SetCurrentTutorialPanelDepth(int depth) { }

	// RVA: 0x2B5D0AC Offset: 0x2B5D0AC VA: 0x2B5D0AC
	public bool CanShowTutorial(TutorialEventEnum eventType) { }

	// RVA: 0x2B60A40 Offset: 0x2B60A40 VA: 0x2B60A40
	public void StopClimb() { }

	// RVA: 0x2B60AA4 Offset: 0x2B60AA4 VA: 0x2B60AA4
	public float GetDuration(TutorialEventEnum eventType) { }

	// RVA: 0x2B60BF0 Offset: 0x2B60BF0 VA: 0x2B60BF0
	public void SetTutorialHandLocalTrans(Vector3 pos, Vector3 scale) { }

	// RVA: 0x2B60EB4 Offset: 0x2B60EB4 VA: 0x2B60EB4
	public string GetHintText(TutorialEventEnum eventType) { }

	// RVA: 0x2B60FF0 Offset: 0x2B60FF0 VA: 0x2B60FF0
	public void RefreshNewBieInGameGuideFinishedByBotAgentPromot(uint botAgentPromotECAId) { }

	// RVA: 0x2B61298 Offset: 0x2B61298 VA: 0x2B61298
	public bool ShowParallelTutorial(TutorialEventEnum eventType, UIButton bindBtn, UIWidget bindWidget, bool alwaysShow = false, bool isForceClickComplete = false, bool isMaskAll = false, TutorialWidgetVariable widgetVariable, AdjacentEdge targetEdge = 0, Vector3 hintOffsetPos, bool stopOnPressWithUIEventTrigger = true, bool hideCharacterWithNoBindWidget = true, ArrowCustomSettings arrowCustomSettings, Action OnStop, bool forceFinished = true) { }

	[IDTag(0)]
	// RVA: 0x2B618B4 Offset: 0x2B618B4 VA: 0x2B618B4
	private void StopParallelTutorial(uint eventType) { }

	[IDTag(1)]
	// RVA: 0x2B62218 Offset: 0x2B62218 VA: 0x2B62218
	public void StopParallelTutorial(TutorialEventEnum eventType) { }

	// RVA: 0x2B59EF8 Offset: 0x2B59EF8 VA: 0x2B59EF8
	public void StopAllParallelTutorials() { }

	// RVA: 0x2B61C38 Offset: 0x2B61C38 VA: 0x2B61C38
	private UITutorialIndicatorController GetParallelControllerFromPool() { }

	// RVA: 0x2B620CC Offset: 0x2B620CC VA: 0x2B620CC
	private void ReturnParallelControllerToPool(UITutorialIndicatorController controller) { }

	// RVA: 0x2B61E44 Offset: 0x2B61E44 VA: 0x2B61E44
	private void PlayParallelTwoLineRepeatedShrink(TutorialEventEnum eventType, float interval) { }

	// RVA: 0x2B5A0B8 Offset: 0x2B5A0B8 VA: 0x2B5A0B8
	private void ClearParallelControllerPool() { }

	// RVA: 0x2B6228C Offset: 0x2B6228C VA: 0x2B6228C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19336
{

	// Fields
	public static readonly TutorialManager.<>c <>9; // 0x0
	public static Func<NewPlayerInGameGuideData, uint> <>9__22_0; // 0x8

	// Methods

	// RVA: 0x2B62498 Offset: 0x2B62498 VA: 0x2B62498
	private static void .cctor() { }

	// RVA: 0x2B624FC Offset: 0x2B624FC VA: 0x2B624FC
	public void .ctor() { }

	// RVA: 0x2B62504 Offset: 0x2B62504 VA: 0x2B62504
	internal uint <LoadCSV>b__22_0(NewPlayerInGameGuideData value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 19337
{

	// Fields
	public TutorialManager <>4__this; // 0x10
	public float interval; // 0x18

	// Methods

	// RVA: 0x2B5C914 Offset: 0x2B5C914 VA: 0x2B5C914
	public void .ctor() { }

	// RVA: 0x2B62520 Offset: 0x2B62520 VA: 0x2B62520
	internal void <PlayTwoLineRepeatedShrink>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 19338
{

	// Fields
	public TutorialManager <>4__this; // 0x10
	public Action OnStop; // 0x18

	// Methods

	// RVA: 0x2B5E144 Offset: 0x2B5E144 VA: 0x2B5E144
	public void .ctor() { }

	// RVA: 0x2B62540 Offset: 0x2B62540 VA: 0x2B62540
	internal void <ShowTutorial>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0 // TypeDefIndex: 19339
{

	// Fields
	public TutorialManager <>4__this; // 0x10
	public uint eventTypeId; // 0x18

	// Methods

	// RVA: 0x2B618AC Offset: 0x2B618AC VA: 0x2B618AC
	public void .ctor() { }

	// RVA: 0x2B62588 Offset: 0x2B62588 VA: 0x2B62588
	internal void <ShowParallelTutorial>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_0 // TypeDefIndex: 19340
{

	// Fields
	public TutorialManager <>4__this; // 0x10
	public TutorialEventEnum eventType; // 0x18
	public float interval; // 0x1C

	// Methods

	// RVA: 0x2B62284 Offset: 0x2B62284 VA: 0x2B62284
	public void .ctor() { }

	// RVA: 0x2B625A8 Offset: 0x2B625A8 VA: 0x2B625A8
	internal void <PlayParallelTwoLineRepeatedShrink>b__0() { }
}
