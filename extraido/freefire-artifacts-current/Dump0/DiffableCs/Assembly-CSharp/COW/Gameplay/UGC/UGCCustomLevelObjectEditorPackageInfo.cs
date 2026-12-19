// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCCustomLevelObjectEditorPackageInfo // TypeDefIndex: 32922
{

	// Fields
	public UGCCustomLevelObjectPackageConfigData ConfigData; // 0x10
	public UGCResInfo ResInfo; // 0x18
	public JIFCJJNJCAO CustomTypeMap; // 0x20
	public UGCCustomLevelObjectEditorManifest.ManifestData ManifestData; // 0x28
	public UGCCustomLevelObjectEditorSetting.SettingData SettingData; // 0x30
	public string DescriptionText; // 0x38
	public bool IsCustomResourcesLoaded; // 0x40
	public byte[] DynamicPackageBytes; // 0x48
	public UGCResourceShopMetaData ShopMetaData; // 0x50

	// Properties
	public string PackageId { get; }
	public bool IsDynamicPackage { get; }

	// Methods

	// RVA: 0x57ACBC0 Offset: 0x57ACBC0 VA: 0x57ACBC0
	public string get_PackageId() { }

	// RVA: 0x57ACDE8 Offset: 0x57ACDE8 VA: 0x57ACDE8
	public bool get_IsDynamicPackage() { }

	// RVA: 0x57ACE50 Offset: 0x57ACE50 VA: 0x57ACE50
	public bool IsDownloaded() { }

	// RVA: 0x57AD344 Offset: 0x57AD344 VA: 0x57AD344
	public bool LoadDynamicPackageBytes() { }

	// RVA: 0x57AD578 Offset: 0x57AD578 VA: 0x57AD578
	public bool LoadResInfo() { }

	// RVA: 0x57ADA2C Offset: 0x57ADA2C VA: 0x57ADA2C
	public bool LoadFullData() { }

	// RVA: 0x57AF4C0 Offset: 0x57AF4C0 VA: 0x57AF4C0
	public void UnloadFullData() { }

	// RVA: 0x57AF57C Offset: 0x57AF57C VA: 0x57AF57C
	public bool IsFullyLoaded() { }

	// RVA: 0x57AEA1C Offset: 0x57AEA1C VA: 0x57AEA1C
	private bool BuildRelevantLevelObjectInfoByConfig() { }

	// RVA: 0x57AF614 Offset: 0x57AF614 VA: 0x57AF614
	public List<uint> GetItemIds() { }

	// RVA: 0x57AF9C8 Offset: 0x57AF9C8 VA: 0x57AF9C8
	public void RemoveSimulationDataFromItemPrefabDic(uint itemId) { }

	// RVA: 0x57AE314 Offset: 0x57AE314 VA: 0x57AE314
	public bool Init(byte[] gameBytes, string manifestText, string settingText, string descriptionText, bool isCalledByTools = false) { }

	// RVA: 0x57AFE28 Offset: 0x57AFE28 VA: 0x57AFE28
	public void .ctor() { }
}
