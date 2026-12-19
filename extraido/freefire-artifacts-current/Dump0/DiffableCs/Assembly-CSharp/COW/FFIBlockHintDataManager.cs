// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FFIBlockHintDataManager : SingletonModule<FFIBlockHintDataManager> // TypeDefIndex: 11459
{

	// Fields
	private CSVAsyncDataMap<uint, FFIBlockHintData> m_DataMap; // 0x18

	// Methods

	// RVA: 0x4885CAC Offset: 0x4885CAC VA: 0x4885CAC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4885DAC Offset: 0x4885DAC VA: 0x4885DAC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4885E40 Offset: 0x4885E40 VA: 0x4885E40
	public FFIBlockHintData GetData(EFFIBlockType blockType) { }

	// RVA: 0x4885F04 Offset: 0x4885F04 VA: 0x4885F04
	public string GetStoreLink(EFFIBlockType blockType) { }

	// RVA: 0x4885FC8 Offset: 0x4885FC8 VA: 0x4885FC8
	private string GetStoreLinkByPlatform(FFIBlockHintData data) { }

	// RVA: 0x48860F0 Offset: 0x48860F0 VA: 0x48860F0
	public void .ctor() { }
}
