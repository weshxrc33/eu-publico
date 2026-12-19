// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionTrialDataManager : SingletonModule<CollectionTrialDataManager> // TypeDefIndex: 24780
{

	// Fields
	private CSVAsyncDataMap<uint, CollectionTrialData> m_CollectionTrialIdToRegions; // 0x18

	// Methods

	// RVA: 0x44ECD70 Offset: 0x44ECD70 VA: 0x44ECD70 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44ECE78 Offset: 0x44ECE78 VA: 0x44ECE78 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44ECF08 Offset: 0x44ECF08 VA: 0x44ECF08
	public bool IsItemCanTrial(uint itemId) { }

	// RVA: 0x44ED090 Offset: 0x44ED090 VA: 0x44ED090 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x44ED0F0 Offset: 0x44ED0F0 VA: 0x44ED0F0
	public void .ctor() { }

	// RVA: 0x44ED148 Offset: 0x44ED148 VA: 0x44ED148
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}
