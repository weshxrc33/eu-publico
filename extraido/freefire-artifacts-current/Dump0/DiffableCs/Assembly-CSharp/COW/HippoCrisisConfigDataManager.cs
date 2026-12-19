// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisConfigDataManager : SingletonModule<HippoCrisisConfigDataManager> // TypeDefIndex: 13649
{

	// Fields
	private CSVAsyncDataMap<uint, HippoCrisisPreStartConditionData> m_HippoCrisisPrestartConditionDataDic; // 0x18
	private Dictionary<uint, List<HippoCrisisPreSetData>> m_HippoCrisisPresetBundleDic; // 0x20
	private Dictionary<uint, uint> m_HippoCrisisPrestartConditionAmmoLimit; // 0x28
	private uint m_DefaultLimit; // 0x30

	// Properties
	public Dictionary<uint, List<HippoCrisisPreSetData>> HippoCrisisPresetBundleDic { get; }

	// Methods

	// RVA: 0x64D9C94 Offset: 0x64D9C94 VA: 0x64D9C94 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x64D9D1C Offset: 0x64D9D1C VA: 0x64D9D1C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x64D9FD0 Offset: 0x64D9FD0 VA: 0x64D9FD0
	public Dictionary<uint, List<HippoCrisisPreSetData>> get_HippoCrisisPresetBundleDic() { }

	// RVA: 0x64DA538 Offset: 0x64DA538 VA: 0x64DA538
	public HippoCrisisPreStartConditionData GetHippoCrisisPreStartConditionDataById(uint id) { }

	// RVA: 0x64DA120 Offset: 0x64DA120 VA: 0x64DA120
	public void LoadRecommendPreSet(List<CSVBaseData> bundleData) { }

	// RVA: 0x64D9E40 Offset: 0x64D9E40 VA: 0x64D9E40
	private void ProcessPrestartContionData() { }

	// RVA: 0x64DA5F4 Offset: 0x64DA5F4 VA: 0x64DA5F4
	public uint GetHippoCrisisPrestartConditionAmmoLimit(uint id) { }

	// RVA: 0x64DA6CC Offset: 0x64DA6CC VA: 0x64DA6CC
	public void .ctor() { }
}
