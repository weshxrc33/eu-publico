// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PayItemDisplayManager : SingletonModule<PayItemDisplayManager> // TypeDefIndex: 24954
{

	// Fields
	private Dictionary<string, PayItemDisplay_iOS_Data> m_Dict; // 0x18
	private List<CSVBaseData> m_DataList; // 0x20

	// Methods

	// RVA: 0x456CFB4 Offset: 0x456CFB4 VA: 0x456CFB4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x456D2B4 Offset: 0x456D2B4 VA: 0x456D2B4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x456D344 Offset: 0x456D344 VA: 0x456D344
	public PayItemDisplay_iOS_Data GetPayItemDisplayIOSDataByItemIdentifier(string itemIdentifier) { }

	// RVA: 0x456D400 Offset: 0x456D400 VA: 0x456D400
	public List<CSVBaseData> GetPayItemDisplayIOSDataList() { }

	// RVA: 0x456D458 Offset: 0x456D458 VA: 0x456D458 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x456D4B8 Offset: 0x456D4B8 VA: 0x456D4B8
	public void .ctor() { }

	// RVA: 0x456D560 Offset: 0x456D560 VA: 0x456D560
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}
