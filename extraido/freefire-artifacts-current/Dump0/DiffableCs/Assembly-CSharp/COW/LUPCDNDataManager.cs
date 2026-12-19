// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LUPCDNDataManager : SingletonModule<LUPCDNDataManager> // TypeDefIndex: 24906
{

	// Fields
	private CSVAsyncDataMap<uint, LUPCDNData> m_Dict; // 0x18

	// Methods

	// RVA: 0x454F2BC Offset: 0x454F2BC VA: 0x454F2BC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x454F3C4 Offset: 0x454F3C4 VA: 0x454F3C4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x454F460 Offset: 0x454F460 VA: 0x454F460 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x454F4C0 Offset: 0x454F4C0 VA: 0x454F4C0
	public string GetLUPCDNUrlByType(uint type) { }

	// RVA: 0x454F5C0 Offset: 0x454F5C0 VA: 0x454F5C0
	public void .ctor() { }

	// RVA: 0x454F668 Offset: 0x454F668 VA: 0x454F668
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}
