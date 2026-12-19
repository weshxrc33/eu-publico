// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GuideQueue // TypeDefIndex: 16846
{

	// Fields
	private const float DELAY_INTERVAL = 0.1;
	private uint m_GuideQueueID; // 0x10
	private uint m_DelayExecuteGuidePeek; // 0x14
	private bool m_IsRunning; // 0x18
	private UICommonGuideController m_CurrentOpenedGuideController; // 0x20
	private readonly int m_GuideControllerDepth; // 0x28
	private readonly bool m_IsSavedOnFinish; // 0x2C
	private readonly bool m_IsDebugLogOpen; // 0x2D
	private readonly IGuideQueueContainer m_Container; // 0x30
	private readonly LinkedList<UICommonGuideData> m_GuideDataSteps; // 0x38
	private readonly Queue<UICommonGuideData> m_GuideDataQueue; // 0x40

	// Methods

	// RVA: 0x1F64DDC Offset: 0x1F64DDC VA: 0x1F64DDC
	public static GuideQueue New(IGuideQueueContainer container, int depth, bool isSavedOnFinish = false, bool isDebugLogOpen = false) { }

	// RVA: 0x1F64EAC Offset: 0x1F64EAC VA: 0x1F64EAC
	private void .ctor(IGuideQueueContainer container, int guideCtrlDepth, bool isSavedOnFinish, bool isDebugLogOpen) { }

	// RVA: 0x1F64FC8 Offset: 0x1F64FC8 VA: 0x1F64FC8
	private void Log(string message, LogColor logColor) { }

	// RVA: 0x1F650A0 Offset: 0x1F650A0 VA: 0x1F650A0
	private void LogGuideStep(string stepKey, bool stepAvailable, UIWidget targetWidget, UIButton finishButton) { }

	// RVA: 0x1F65380 Offset: 0x1F65380 VA: 0x1F65380
	private void UpdateGuideQueueID() { }

	// RVA: 0x1F653E0 Offset: 0x1F653E0 VA: 0x1F653E0
	private void StopInternal() { }

	// RVA: 0x1F65590 Offset: 0x1F65590 VA: 0x1F65590
	private void ClearStepsInternal() { }

	// RVA: 0x1F65620 Offset: 0x1F65620 VA: 0x1F65620
	private void SetGuideMaskActive(bool active) { }

	// RVA: 0x1F65790 Offset: 0x1F65790 VA: 0x1F65790
	private void DelayExecuteGuidePeek() { }

	// RVA: 0x1F65CEC Offset: 0x1F65CEC VA: 0x1F65CEC
	private void SkipStepAndExecuteNext() { }

	// RVA: 0x1F65FC4 Offset: 0x1F65FC4 VA: 0x1F65FC4
	private void FinishStepAndExecuteNext(uint guideQueueID) { }

	// RVA: 0x1F65E6C Offset: 0x1F65E6C VA: 0x1F65E6C
	private void StartDelayExecuteGuidePeek() { }

	// RVA: 0x1F66228 Offset: 0x1F66228 VA: 0x1F66228
	private void Prepare() { }

	// RVA: 0x1F65BF0 Offset: 0x1F65BF0 VA: 0x1F65BF0
	private void Exit() { }

	// RVA: 0x1F66520 Offset: 0x1F66520 VA: 0x1F66520
	public void ClearSteps() { }

	// RVA: 0x1F66580 Offset: 0x1F66580 VA: 0x1F66580
	public bool IsRunning() { }

	// RVA: 0x1F665D8 Offset: 0x1F665D8 VA: 0x1F665D8
	public void AddStep(UICommonGuideData guideData) { }

	// RVA: 0x1F66678 Offset: 0x1F66678 VA: 0x1F66678
	public bool Run() { }

	// RVA: 0x1F66770 Offset: 0x1F66770 VA: 0x1F66770
	public void Stop() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 16845
{

	// Fields
	public GuideQueue <>4__this; // 0x10
	public uint currentGuideQueueID; // 0x18

	// Methods

	// RVA: 0x1F65BE8 Offset: 0x1F65BE8 VA: 0x1F65BE8
	public void .ctor() { }

	// RVA: 0x1F66858 Offset: 0x1F66858 VA: 0x1F66858
	internal void <DelayExecuteGuidePeek>b__0() { }
}
