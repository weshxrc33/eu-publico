// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SmartAdjustSettingDataManager : SingletonModule<SmartAdjustSettingDataManager> // TypeDefIndex: 25053
{

	// Fields
	private CSVAsyncDataMap<uint, SmartAdjustSetting> m_SmartAdjustSettings; // 0x18

	// Methods

	// RVA: 0x45900F0 Offset: 0x45900F0 VA: 0x45900F0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x45901F8 Offset: 0x45901F8 VA: 0x45901F8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x45902A4 Offset: 0x45902A4 VA: 0x45902A4 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x4590304 Offset: 0x4590304 VA: 0x4590304
	public SmartAdjustSetting GetSettingByLevel(uint level) { }

	// RVA: 0x45903C0 Offset: 0x45903C0 VA: 0x45903C0
	public string[] GetTrackedHudNames(uint level) { }

	// RVA: 0x4590438 Offset: 0x4590438 VA: 0x4590438
	public uint GetMaxClickRecords(uint level) { }

	// RVA: 0x45904B0 Offset: 0x45904B0 VA: 0x45904B0
	public float GetNoiseThresholdMultiplier(uint level) { }

	// RVA: 0x4590538 Offset: 0x4590538 VA: 0x4590538
	public uint GetMinClickCountForAdjust(uint level) { }

	// RVA: 0x45905B0 Offset: 0x45905B0 VA: 0x45905B0
	public uint GetMinMatchCountForAdjust(uint level) { }

	// RVA: 0x4590628 Offset: 0x4590628 VA: 0x4590628
	public uint GetSmartHudAdjustType(uint level) { }

	// RVA: 0x45906A0 Offset: 0x45906A0 VA: 0x45906A0
	public uint GetMaxDisplayRecords(uint level) { }

	// RVA: 0x4590718 Offset: 0x4590718 VA: 0x4590718
	public uint GetMaxMatchFilesPerPreset(uint level) { }

	// RVA: 0x4590788 Offset: 0x4590788 VA: 0x4590788
	public void .ctor() { }

	// RVA: 0x45907E0 Offset: 0x45907E0 VA: 0x45907E0
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}
