// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FrontEndMemoryManager : SingletonModule<FrontEndMemoryManager> // TypeDefIndex: 24865
{

	// Fields
	private int loadedCGCount; // 0x14
	private int loadedUMACount; // 0x18
	private HashSet<ResourceID> loadedPreview3dModelIds; // 0x20
	private const int lowMemoryThreshold = 150;

	// Methods

	// RVA: 0x453B1B4 Offset: 0x453B1B4 VA: 0x453B1B4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x453B248 Offset: 0x453B248 VA: 0x453B248 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x453B2A4 Offset: 0x453B2A4 VA: 0x453B2A4
	public void OnLoadCGCount(int count) { }

	// RVA: 0x453B4E4 Offset: 0x453B4E4 VA: 0x453B4E4
	public void OnLoadUMACount(int count) { }

	// RVA: 0x453B5C8 Offset: 0x453B5C8 VA: 0x453B5C8
	public void OnLoadPreview3dModel(ResourceID modelId) { }

	// RVA: 0x453B388 Offset: 0x453B388 VA: 0x453B388
	public void TryClearMemory() { }

	// RVA: 0x453B934 Offset: 0x453B934 VA: 0x453B934
	public bool WouldUnloadUma() { }

	// RVA: 0x453B6E0 Offset: 0x453B6E0 VA: 0x453B6E0
	public void ClearUnusedAssets(bool uma = true, bool bTryCleanupFor32bitAndroid = false, bool bForceCleanup = false) { }

	// RVA: 0x453BA30 Offset: 0x453BA30 VA: 0x453BA30
	public bool SkipGachaFullCG() { }

	// RVA: 0x453BB2C Offset: 0x453BB2C VA: 0x453BB2C
	public void .ctor() { }
}
