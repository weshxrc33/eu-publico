// Dll : Assembly-CSharp.dll
// Namespace: COW
public class StarterTopupDataManager : SingletonModule<StarterTopupDataManager> // TypeDefIndex: 25058
{

	// Fields
	private CSVAsyncDataMap<uint, StarterTopup> m_Dict; // 0x18
	private List<CSVBaseData> m_List; // 0x20

	// Methods

	// RVA: 0x4591648 Offset: 0x4591648 VA: 0x4591648 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4591958 Offset: 0x4591958 VA: 0x4591958 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4591A2C Offset: 0x4591A2C VA: 0x4591A2C
	public List<CSVBaseData> GetStarterTopupDataList() { }

	// RVA: 0x4591A84 Offset: 0x4591A84 VA: 0x4591A84 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x4591AE4 Offset: 0x4591AE4 VA: 0x4591AE4
	public void .ctor() { }

	// RVA: 0x4591BE0 Offset: 0x4591BE0 VA: 0x4591BE0
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}
