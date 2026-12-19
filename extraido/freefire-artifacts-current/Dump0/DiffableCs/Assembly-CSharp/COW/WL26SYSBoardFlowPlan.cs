// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class WL26SYSBoardFlowPlan // TypeDefIndex: 15521
{

	// Fields
	private readonly Queue<IWL26SYSBoardFlowData> m_FlowQueue; // 0x10
	private IWL26SYSBoardFlowData m_CurrentFlow; // 0x18
	private UIModelWL26SYS.IWL26SYSContext m_Context; // 0x20
	private Action m_OnCompleted; // 0x28
	private bool m_IsCompleted; // 0x30

	// Properties
	public bool IsPlaying { get; }
	public bool IsCompleted { get; }

	// Methods

	// RVA: 0x19F4FA0 Offset: 0x19F4FA0 VA: 0x19F4FA0
	public bool get_IsPlaying() { }

	// RVA: 0x19F5000 Offset: 0x19F5000 VA: 0x19F5000
	public bool get_IsCompleted() { }

	// RVA: 0x19F5058 Offset: 0x19F5058 VA: 0x19F5058
	public WL26SYSBoardFlowPlan Add(IWL26SYSBoardFlowData flow) { }

	// RVA: 0x19F5104 Offset: 0x19F5104 VA: 0x19F5104
	public void Start(UIModelWL26SYS.IWL26SYSContext context, Action onCompleted) { }

	// RVA: 0x19F5310 Offset: 0x19F5310 VA: 0x19F5310
	public void Cancel() { }

	// RVA: 0x19F51B8 Offset: 0x19F51B8 VA: 0x19F51B8
	private void PlayNext() { }

	[IDTag(1)]
	// RVA: 0x19F54AC Offset: 0x19F54AC VA: 0x19F54AC
	public void Complete(IWL26SYSBoardFlowData flow, EWL26SYSBoardFlowFinishReason reason) { }

	[IDTag(0)]
	// RVA: 0x19F5408 Offset: 0x19F5408 VA: 0x19F5408
	private void Complete() { }

	// RVA: 0x19F5558 Offset: 0x19F5558 VA: 0x19F5558
	public void .ctor() { }
}
