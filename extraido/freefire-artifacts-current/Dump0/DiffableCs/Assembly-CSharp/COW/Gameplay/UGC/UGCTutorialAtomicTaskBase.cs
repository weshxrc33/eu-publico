// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public abstract class UGCTutorialAtomicTaskBase // TypeDefIndex: 33169
{

	// Fields
	protected UGCTutorialAtomicTaskData m_Data; // 0x10
	protected Action m_OnComplete; // 0x18
	protected bool m_IsStarted; // 0x20
	protected bool m_IsCompleted; // 0x21
	private UGCTutorialContextData m_InputContext; // 0x28
	private UGCTutorialContextData m_OutputContext; // 0x30

	// Properties
	public string AtomicTaskId { get; }
	public bool IsStarted { get; }
	public bool IsCompleted { get; }
	public UGCTutorialContextData OutputContext { get; }

	// Methods

	// RVA: 0x58A8824 Offset: 0x58A8824 VA: 0x58A8824
	public string get_AtomicTaskId() { }

	// RVA: 0x58A88C4 Offset: 0x58A88C4 VA: 0x58A88C4
	public bool get_IsStarted() { }

	// RVA: 0x58A8924 Offset: 0x58A8924 VA: 0x58A8924
	public bool get_IsCompleted() { }

	// RVA: 0x58A8984 Offset: 0x58A8984 VA: 0x58A8984
	public UGCTutorialContextData get_OutputContext() { }

	// RVA: 0x58A89E4 Offset: 0x58A89E4 VA: 0x58A89E4
	public void Init(UGCTutorialAtomicTaskData data, Action onComplete) { }

	// RVA: 0x58A8A9C Offset: 0x58A8A9C VA: 0x58A8A9C
	public void SetInputContext(UGCTutorialContextData context) { }

	// RVA: -1 Offset: -1
	protected T GetInputContextContent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CC380 Offset: 0x79CC380 VA: 0x79CC380
	|-UGCTutorialAtomicTaskBase.GetInputContextContent<object>
	*/

	// RVA: 0x58A8B0C Offset: 0x58A8B0C VA: 0x58A8B0C
	protected void SetOutputContext(string contextType, object content) { }

	// RVA: 0x58A8D28 Offset: 0x58A8D28 VA: 0x58A8D28
	public void Start() { }

	// RVA: 0x58A92A8 Offset: 0x58A92A8 VA: 0x58A92A8
	public void Dispose() { }

	//  Slot: 4
	public abstract bool CheckCompletion();

	//  Slot: 5
	protected abstract void OnStart();

	//  Slot: 6
	protected abstract void OnDispose();

	// RVA: 0x58A9484 Offset: 0x58A9484 VA: 0x58A9484 Slot: 7
	protected virtual void AutoComplete() { }

	// RVA: 0x58A90C0 Offset: 0x58A90C0 VA: 0x58A90C0
	protected void Complete() { }

	// RVA: 0x58A94E4 Offset: 0x58A94E4 VA: 0x58A94E4
	protected EventDispatcher GetGameEventDispatcher() { }

	// RVA: 0x58A9690 Offset: 0x58A9690 VA: 0x58A9690
	protected void RefreshActiveGuides() { }

	// RVA: 0x58A9C88 Offset: 0x58A9C88 VA: 0x58A9C88
	protected void .ctor() { }
}
