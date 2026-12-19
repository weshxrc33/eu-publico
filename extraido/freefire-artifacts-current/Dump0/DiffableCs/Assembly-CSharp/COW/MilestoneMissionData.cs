// Dll : Assembly-CSharp.dll
// Namespace: COW
[DefaultMember("Item")]
public class MilestoneMissionData : IComparable<MilestoneMissionData> // TypeDefIndex: 14953
{

	// Fields
	private ClientActivityDesc[] activitys; // 0x10
	private int length; // 0x18

	// Properties
	public uint type { get; }
	public int Count { get; }
	public bool isEmpty { get; }
	public bool isFinish { get; }
	public ClientActivityDesc Item { get; }

	// Methods

	// RVA: 0x17E07EC Offset: 0x17E07EC VA: 0x17E07EC
	public uint get_type() { }

	// RVA: 0x17E0858 Offset: 0x17E0858 VA: 0x17E0858
	public int get_Count() { }

	// RVA: 0x17E08B0 Offset: 0x17E08B0 VA: 0x17E08B0
	public bool get_isEmpty() { }

	// RVA: 0x17E0910 Offset: 0x17E0910 VA: 0x17E0910
	public bool get_isFinish() { }

	// RVA: 0x17E0B74 Offset: 0x17E0B74 VA: 0x17E0B74
	public ClientActivityDesc get_Item(int index) { }

	// RVA: 0x17E0DD0 Offset: 0x17E0DD0 VA: 0x17E0DD0
	public void AddClientDesc(ClientActivityDesc desc) { }

	// RVA: 0x17E0EA8 Offset: 0x17E0EA8 VA: 0x17E0EA8
	public void Clear() { }

	// RVA: 0x17E0F48 Offset: 0x17E0F48 VA: 0x17E0F48 Slot: 4
	public int CompareTo(MilestoneMissionData other) { }

	// RVA: 0x17E13B8 Offset: 0x17E13B8 VA: 0x17E13B8
	public void .ctor() { }
}
