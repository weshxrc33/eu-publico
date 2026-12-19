// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class BundleDataManager : SingletonModule<BundleDataManager> // TypeDefIndex: 24758
{

	// Fields
	private List<ResourceID> m_resourceIDList; // 0x18
	private IntervalTree m_bundleTree; // 0x20
	private uint[] m_packedOffsetAndCounts; // 0x28
	private uint[] m_bundleData; // 0x30
	private byte[] m_bundleDataBytes; // 0x38
	private int m_bundleStringDataOffset; // 0x40

	// Methods

	// RVA: 0x44D9514 Offset: 0x44D9514 VA: 0x44D9514
	public void MultiThreadInit() { }

	// RVA: 0x44D9694 Offset: 0x44D9694 VA: 0x44D9694 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44D95BC Offset: 0x44D95BC VA: 0x44D95BC
	private void LoadCSVData() { }

	// RVA: 0x44D9F8C Offset: 0x44D9F8C VA: 0x44D9F8C
	public void LoadLocalBundleData() { }

	// RVA: 0x44D96F0 Offset: 0x44D96F0 VA: 0x44D96F0
	private bool LoadOptimizedBundleData() { }

	// RVA: 0x44DA580 Offset: 0x44DA580 VA: 0x44DA580
	private void GetBundleDataOffsetAndCnt(uint bundleID, out int offset, out byte count) { }

	// RVA: 0x44DA644 Offset: 0x44DA644 VA: 0x44DA644
	public bool ContainsBundleData(uint bundleID) { }

	// RVA: 0x44DA6D4 Offset: 0x44DA6D4 VA: 0x44DA6D4
	public List<BundleShowData> GetBundleDataByID(uint bundleID) { }

	// RVA: 0x44DA114 Offset: 0x44DA114 VA: 0x44DA114
	private void LoadAndBuildIntervalTree(MemoryStream indexStream) { }

	// RVA: 0x44DAAC0 Offset: 0x44DAAC0 VA: 0x44DAAC0
	private IntervalTree BuildIntervalTreeFromRanges(List<IntervalNode> ranges) { }

	// RVA: 0x44DAC84 Offset: 0x44DAC84 VA: 0x44DAC84 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44DAD24 Offset: 0x44DAD24 VA: 0x44DAD24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct BytesToInt // TypeDefIndex: 24757
{

	// Fields
	public byte[] bytes; // 0x0
	public uint[] datas; // 0x0
}
