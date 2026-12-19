// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AnonymousCSVAsyncDataMap : CSVAsyncDataMap<string, CSVBaseData> // TypeDefIndex: 38988
{

	// Fields
	public Type DataType; // 0x50
	private List<CSVBaseData> m_DataList; // 0x58

	// Methods

	// RVA: 0x71A97D0 Offset: 0x71A97D0 VA: 0x71A97D0
	public void .ctor() { }

	// RVA: 0x71A9880 Offset: 0x71A9880 VA: 0x71A9880
	public List<CSVBaseData> GetDataList() { }

	// RVA: 0x71A998C Offset: 0x71A998C VA: 0x71A998C Slot: 20
	protected override Type GetDataType() { }

	// RVA: 0x71A9994 Offset: 0x71A9994 VA: 0x71A9994
	public Dictionary<string, CSVBaseData> GetDataMap() { }

	// RVA: 0x71A9A20 Offset: 0x71A9A20 VA: 0x71A9A20 Slot: 21
	protected override void OnClear() { }

	// RVA: 0x71A9A84 Offset: 0x71A9A84 VA: 0x71A9A84 Slot: 19
	protected override CSVBaseData GetInstacne() { }

	// RVA: 0x71A9B08 Offset: 0x71A9B08 VA: 0x71A9B08
	private static string KeySelectorDelegate(CSVBaseData data) { }

	// RVA: 0x71A9B44 Offset: 0x71A9B44 VA: 0x71A9B44
	public static Dictionary<string, CSVBaseData> op_Implicit(AnonymousCSVAsyncDataMap dataMap) { }
}
