// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[ExecuteInEditMode]
public abstract class UIEventBind : UIVariableBind // TypeDefIndex: 2480
{

	// Fields
	[Tooltip("The event table for this bind.")]
	[SerializeField]
	private UIEventTable eventTable; // 0x40
	[VariableName]
	[SerializeField]
	private string paramEventID; // 0x48
	private UIVariable m_eventIDVariable; // 0x50
	private Dictionary<string, LinkedListNode<Component>> m_name2Node; // 0x58
	[CompilerGenerated]
	private UIEventTable <EventTable>k__BackingField; // 0x60

	// Properties
	public UIEventTable EventTable { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2317BDC Offset: 0x2317BDC VA: 0x2317BDC
	public UIEventTable get_EventTable() { }

	[CompilerGenerated]
	// RVA: 0x2317BE4 Offset: 0x2317BE4 VA: 0x2317BE4
	private void set_EventTable(UIEventTable value) { }

	// RVA: 0x2317BEC Offset: 0x2317BEC VA: 0x2317BEC
	internal SignalDelegateList Add(string name) { }

	// RVA: 0x231808C Offset: 0x231808C VA: 0x231808C Slot: 9
	protected override void OnValidate() { }

	// RVA: 0x23184DC Offset: 0x23184DC VA: 0x23184DC Slot: 5
	protected override void OnDestroy() { }

	//  Slot: 10
	protected abstract void RefreshBind();

	// RVA: 0x2318550 Offset: 0x2318550 VA: 0x2318550 Slot: 8
	protected override void Awake() { }

	// RVA: 0x23185C8 Offset: 0x23185C8 VA: 0x23185C8 Slot: 4
	internal override void Init() { }

	// RVA: 0x2318270 Offset: 0x2318270 VA: 0x2318270
	private void Clear() { }

	// RVA: 0x2318774 Offset: 0x2318774 VA: 0x2318774
	public UIVariable GetEventIDVar() { }

	// RVA: 0x23189C0 Offset: 0x23189C0 VA: 0x23189C0
	protected void .ctor() { }
}
