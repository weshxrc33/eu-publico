// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal class SDKIAPTaskInstance // TypeDefIndex: 39676
{

	// Fields
	[CompilerGenerated]
	private SDKIAPTaskInfo <Info>k__BackingField; // 0x10
	private SDKIAPTaskState m_TaskState; // 0x18
	[CompilerGenerated]
	private SDKIAPTaskResult <Result>k__BackingField; // 0x20

	// Properties
	public SDKIAPTaskInfo Info { get; set; }
	public virtual SDKIAPTask Task { get; }
	public virtual SDKIAPTaskState TaskState { get; set; }
	public virtual SDKIAPTaskResult Result { get; set; }

	// Methods

	// RVA: 0x734DF54 Offset: 0x734DF54 VA: 0x734DF54
	public void .ctor(SDKIAPTaskInfo info) { }

	[CompilerGenerated]
	// RVA: 0x734DFEC Offset: 0x734DFEC VA: 0x734DFEC
	public SDKIAPTaskInfo get_Info() { }

	[CompilerGenerated]
	// RVA: 0x734DFF4 Offset: 0x734DFF4 VA: 0x734DFF4
	private void set_Info(SDKIAPTaskInfo value) { }

	// RVA: 0x734DFFC Offset: 0x734DFFC VA: 0x734DFFC Slot: 4
	public virtual SDKIAPTask get_Task() { }

	// RVA: 0x734E050 Offset: 0x734E050 VA: 0x734E050 Slot: 5
	public virtual SDKIAPTaskState get_TaskState() { }

	// RVA: 0x734E0A8 Offset: 0x734E0A8 VA: 0x734E0A8 Slot: 6
	internal virtual void set_TaskState(SDKIAPTaskState value) { }

	[CompilerGenerated]
	// RVA: 0x734E4C4 Offset: 0x734E4C4 VA: 0x734E4C4 Slot: 7
	public virtual SDKIAPTaskResult get_Result() { }

	[CompilerGenerated]
	// RVA: 0x734E4CC Offset: 0x734E4CC VA: 0x734E4CC Slot: 8
	protected virtual void set_Result(SDKIAPTaskResult value) { }

	// RVA: 0x734E4D4 Offset: 0x734E4D4 VA: 0x734E4D4 Slot: 9
	internal virtual string IdentifySelf() { }

	// RVA: 0x734E55C Offset: 0x734E55C VA: 0x734E55C Slot: 10
	public virtual bool IsGoodToGo() { }

	// RVA: 0x734E5B4 Offset: 0x734E5B4 VA: 0x734E5B4 Slot: 11
	public virtual bool IsDuplicateOf(SDKIAPTaskInstance peer) { }

	// RVA: 0x734E6DC Offset: 0x734E6DC VA: 0x734E6DC Slot: 12
	public virtual bool CanFinishWith(SDKIAPTaskInstance peer) { }

	// RVA: 0x734E114 Offset: 0x734E114 VA: 0x734E114
	private void StateChanged(SDKIAPTaskState prev, SDKIAPTaskState next) { }

	// RVA: 0x734E7DC Offset: 0x734E7DC VA: 0x734E7DC Slot: 13
	protected virtual void Start() { }

	// RVA: 0x734E830 Offset: 0x734E830 VA: 0x734E830 Slot: 14
	protected virtual void Succeed() { }

	// RVA: 0x734E884 Offset: 0x734E884 VA: 0x734E884 Slot: 15
	protected virtual void Fail() { }

	// RVA: 0x734E8D8 Offset: 0x734E8D8 VA: 0x734E8D8 Slot: 16
	protected virtual void Destroy() { }

	// RVA: 0x734E92C Offset: 0x734E92C VA: 0x734E92C Slot: 17
	protected virtual void Retry() { }
}
