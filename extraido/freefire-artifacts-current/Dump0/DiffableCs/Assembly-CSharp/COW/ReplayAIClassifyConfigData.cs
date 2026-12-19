// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ReplayAIClassifyConfigData : SingletonModule<ReplayAIClassifyConfigData> // TypeDefIndex: 11835
{

	// Fields
	private List<ReplayAIClassify> m_ReplayAIClassifyList; // 0x18
	private Dictionary<uint, List<ReplayAIClassify>> m_ReplayAIClassifyTypeDict; // 0x20
	private Dictionary<uint, ReplayAIClassify> m_ReplayAIClassifyIDDict; // 0x28

	// Methods

	// RVA: 0x4F35D68 Offset: 0x4F35D68 VA: 0x4F35D68 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4F35E4C Offset: 0x4F35E4C VA: 0x4F35E4C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4F362E8 Offset: 0x4F362E8 VA: 0x4F362E8
	public ReplayAIClassify GetReplayAIClassifyByID(uint id) { }

	// RVA: 0x4F363AC Offset: 0x4F363AC VA: 0x4F363AC
	public List<ReplayAIClassify> GetDataByType(uint type) { }

	// RVA: 0x4F36470 Offset: 0x4F36470 VA: 0x4F36470
	public void .ctor() { }
}
