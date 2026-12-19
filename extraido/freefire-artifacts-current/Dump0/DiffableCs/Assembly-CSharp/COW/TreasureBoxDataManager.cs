// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class TreasureBoxDataManager : SingletonModule<TreasureBoxDataManager> // TypeDefIndex: 25069
{

	// Fields
	private UIModelStoreBox m_modelStoreBox; // 0x18
	private IntervalTree m_TreasureBoxTree; // 0x20
	private ushort[] m_BoxItemIndexArray; // 0x28
	private uint[] m_BoxIdRangeArray; // 0x30
	private byte[] m_TreasureBoxItemData; // 0x38
	private int m_TreasureBoxItemDataByteSize; // 0x40
	private List<ResourceID> m_resourceIDList; // 0x48

	// Methods

	// RVA: 0x45974B4 Offset: 0x45974B4 VA: 0x45974B4
	public void MultiThreadInit() { }

	// RVA: 0x45976B0 Offset: 0x45976B0 VA: 0x45976B0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x459756C Offset: 0x459756C VA: 0x459756C
	private void LoadCSVData() { }

	// RVA: 0x459770C Offset: 0x459770C VA: 0x459770C
	private bool LoadOptimizedTreasureBoxData() { }

	// RVA: 0x4597F44 Offset: 0x4597F44 VA: 0x4597F44
	private void LoadAndBuildIntervalTree(MemoryStream indexStream) { }

	// RVA: 0x4598850 Offset: 0x4598850 VA: 0x4598850
	private IntervalTree BuildIntervalTreeFromRanges(List<IntervalNode> ranges) { }

	// RVA: 0x4597DE0 Offset: 0x4597DE0 VA: 0x4597DE0
	private void LoadTreasureBoxDataFromCSV() { }

	// RVA: 0x4598A14 Offset: 0x4598A14 VA: 0x4598A14
	public List<TreasureBoxShowData> GetTreasureBoxDataById(uint id) { }

	// RVA: 0x4598D14 Offset: 0x4598D14 VA: 0x4598D14
	public bool HasTreasureBoxData(uint id) { }

	// RVA: 0x4598C40 Offset: 0x4598C40 VA: 0x4598C40
	private void GetTreasureBoxIndexRange(uint id, out ushort beginIdx, out ushort endIdx) { }

	// RVA: 0x4598DC0 Offset: 0x4598DC0 VA: 0x4598DC0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4598E1C Offset: 0x4598E1C VA: 0x4598E1C
	public void .ctor() { }
}
