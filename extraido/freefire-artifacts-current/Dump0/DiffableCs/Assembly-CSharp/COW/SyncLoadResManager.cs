// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SyncLoadResManager : SingletonModule<SyncLoadResManager> // TypeDefIndex: 11924
{

	// Fields
	private CSVAsyncDataUIntKeyMap<SyncLoadResData> m_DictData; // 0x18

	// Methods

	// RVA: 0x50CEE24 Offset: 0x50CEE24 VA: 0x50CEE24 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x50CEEAC Offset: 0x50CEEAC VA: 0x50CEEAC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x50CEFAC Offset: 0x50CEFAC VA: 0x50CEFAC
	public bool NeedSyncLoad(ResourceID resId) { }

	// RVA: 0x50CF074 Offset: 0x50CF074 VA: 0x50CF074
	public void .ctor() { }
}
