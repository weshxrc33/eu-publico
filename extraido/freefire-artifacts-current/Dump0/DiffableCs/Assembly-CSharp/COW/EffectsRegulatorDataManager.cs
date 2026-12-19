// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EffectsRegulatorDataManager : SingletonModule<EffectsRegulatorDataManager> // TypeDefIndex: 11443
{

	// Fields
	private CSVAsyncDataMap<uint, EffectsRegulatorData> m_DicData; // 0x18

	// Methods

	// RVA: 0x4880A8C Offset: 0x4880A8C VA: 0x4880A8C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4880B14 Offset: 0x4880B14 VA: 0x4880B14 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4880C14 Offset: 0x4880C14 VA: 0x4880C14
	public EffectsRegulatorData GetEffectRegularData(ResourceID key) { }

	// RVA: 0x4880D00 Offset: 0x4880D00 VA: 0x4880D00
	public void .ctor() { }
}
