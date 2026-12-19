// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class CSVManager : SingletonModule<CSVManager> // TypeDefIndex: 38998
{

	// Fields
	public const int TABLE_LOAD_INTERVAL = 10;
	private List<ICSVDataMap> m_Tables; // 0x18
	private bool m_EnableCSVAsyncLoad; // 0x20

	// Methods

	// RVA: 0x71A9BD8 Offset: 0x71A9BD8 VA: 0x71A9BD8
	public void .ctor() { }

	// RVA: 0x71A9E48 Offset: 0x71A9E48 VA: 0x71A9E48
	public void OnApplicationQuit() { }

	// RVA: 0x71A9F98 Offset: 0x71A9F98 VA: 0x71A9F98 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x71AA004 Offset: 0x71AA004 VA: 0x71AA004 Slot: 7
	protected override void OnInit() { }

	// RVA: -1 Offset: -1
	public CSVAsyncDataIntKeyMap<TVal> CreateIntKeyCSVData<TVal>(ResourceID resourceID, int capcity = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78E0508 Offset: 0x78E0508 VA: 0x78E0508
	|-CSVManager.CreateIntKeyCSVData<object>
	*/

	// RVA: -1 Offset: -1
	public CSVAsyncDataUIntKeyMap<TVal> CreateUIntKeyCSVData<TVal>(ResourceID resourceID, int capcity = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78E0D68 Offset: 0x78E0D68 VA: 0x78E0D68
	|-CSVManager.CreateUIntKeyCSVData<object>
	*/

	// RVA: -1 Offset: -1
	public CSVAsyncDataPairKeyMap<TKey1, TKey2, TVal> CreatePairKeyCSVData<TKey1, TKey2, TVal>(ResourceID resourceID, Func<TVal, Pair<TKey1, TKey2>> keySelector, int capcity = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78E06F4 Offset: 0x78E06F4 VA: 0x78E06F4
	|-CSVManager.CreatePairKeyCSVData<uint, object, object>
	|
	|-RVA: 0x78E08EC Offset: 0x78E08EC VA: 0x78E08EC
	|-CSVManager.CreatePairKeyCSVData<uint, uint, object>
	|
	|-RVA: 0x78E0AE4 Offset: 0x78E0AE4 VA: 0x78E0AE4
	|-CSVManager.CreatePairKeyCSVData<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, object>
	*/

	// RVA: -1 Offset: -1
	public CSVAsyncDataMap<TKey, TVal> CreateCSVData<TKey, TVal>(ResourceID resourceID, Func<TVal, TKey> valueSelector, int capcity = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DFE94 Offset: 0x78DFE94 VA: 0x78DFE94
	|-CSVManager.CreateCSVData<object, object>
	|
	|-RVA: 0x78E008C Offset: 0x78E008C VA: 0x78E008C
	|-CSVManager.CreateCSVData<uint, object>
	|
	|-RVA: 0x78E0284 Offset: 0x78E0284 VA: 0x78E0284
	|-CSVManager.CreateCSVData<__Il2CppFullySharedGenericType, object>
	*/

	// RVA: 0x71AA008 Offset: 0x71AA008 VA: 0x71AA008
	public AnonymousCSVAsyncDataMap CreateAnonymousCSVData(ResourceID resourceID, Type dateType) { }
}
