// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSShopRecommendSetManager : SingletonModule<CSShopRecommendSetManager> // TypeDefIndex: 11420
{

	// Fields
	private List<CSShopRecommendSetData> m_Data; // 0x18
	private Dictionary<uint, List<CSShopRecommendSetData>> m_DicData; // 0x20

	// Methods

	// RVA: 0x47615E0 Offset: 0x47615E0 VA: 0x47615E0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4761AEC Offset: 0x4761AEC VA: 0x4761AEC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4761B94 Offset: 0x4761B94 VA: 0x4761B94
	public List<CSShopRecommendSetData> GetDatasByItemID(uint itemID) { }

	// RVA: 0x4761C58 Offset: 0x4761C58 VA: 0x4761C58
	public void .ctor() { }
}
