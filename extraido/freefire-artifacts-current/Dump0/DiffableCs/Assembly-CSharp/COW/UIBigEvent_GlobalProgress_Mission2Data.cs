// Dll : Assembly-CSharp.dll
// Namespace: COW
[DefaultMember("Item")]
public class UIBigEvent_GlobalProgress_Mission2Data : IComparable<UIBigEvent_GlobalProgress_Mission2Data> // TypeDefIndex: 14798
{

	// Fields
	private List<ClientActivityDesc> activitys; // 0x10

	// Properties
	public int Count { get; }
	public bool isEmpty { get; }
	public bool isFinish { get; }
	public ClientActivityDesc Item { get; }

	// Methods

	// RVA: 0x172B824 Offset: 0x172B824 VA: 0x172B824
	public int get_Count() { }

	// RVA: 0x1731308 Offset: 0x1731308 VA: 0x1731308
	public bool get_isEmpty() { }

	// RVA: 0x1731390 Offset: 0x1731390 VA: 0x1731390
	public bool get_isFinish() { }

	// RVA: 0x172B8A4 Offset: 0x172B8A4 VA: 0x172B8A4
	public ClientActivityDesc get_Item(int index) { }

	// RVA: 0x17310E0 Offset: 0x17310E0 VA: 0x17310E0
	public void AddClientDesc(ClientActivityDesc desc) { }

	// RVA: 0x1739FEC Offset: 0x1739FEC VA: 0x1739FEC
	public int CompareActivityDesc(ClientActivityDesc a, ClientActivityDesc b) { }

	// RVA: 0x173A070 Offset: 0x173A070 VA: 0x173A070
	public int GetMissionState() { }

	// RVA: 0x173A290 Offset: 0x173A290 VA: 0x173A290
	public uint GetMissionSortID() { }

	// RVA: 0x17316B0 Offset: 0x17316B0 VA: 0x17316B0 Slot: 4
	public int CompareTo(UIBigEvent_GlobalProgress_Mission2Data other) { }

	// RVA: 0x1731278 Offset: 0x1731278 VA: 0x1731278
	public void .ctor() { }
}
