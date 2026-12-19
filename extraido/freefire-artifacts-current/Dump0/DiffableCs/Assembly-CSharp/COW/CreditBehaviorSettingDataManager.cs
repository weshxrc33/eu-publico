// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CreditBehaviorSettingDataManager : SingletonModule<CreditBehaviorSettingDataManager> // TypeDefIndex: 11383
{

	// Fields
	private Dictionary<uint, CreditBehaviorSettingData> m_CreditBehaviorSettingDataMap; // 0x18

	// Methods

	// RVA: 0x4752D08 Offset: 0x4752D08 VA: 0x4752D08 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4752D90 Offset: 0x4752D90 VA: 0x4752D90 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x475303C Offset: 0x475303C VA: 0x475303C
	public CreditBehaviorSettingData GetCreditBehaviorSettingData(uint behaviorID) { }

	// RVA: 0x47530F8 Offset: 0x47530F8 VA: 0x47530F8
	public void .ctor() { }
}
