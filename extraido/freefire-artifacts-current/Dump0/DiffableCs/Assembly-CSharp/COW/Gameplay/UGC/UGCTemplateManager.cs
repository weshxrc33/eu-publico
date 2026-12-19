// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTemplateManager : SingletonModule<UGCTemplateManager> // TypeDefIndex: 32846
{

	// Fields
	public Dictionary<string, uint> PrefabIdDic; // 0x18
	private Dictionary<uint, WorkShopTemplateResourceContentConfigData> m_TemplateConfigDic; // 0x20

	// Methods

	// RVA: 0x57686C4 Offset: 0x57686C4 VA: 0x57686C4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x5768844 Offset: 0x5768844 VA: 0x5768844 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x57688F8 Offset: 0x57688F8 VA: 0x57688F8
	public WorkShopPrefabResourceContentConfigData GetTemplateConfigData(uint prefabId) { }

	[IDTag(0)]
	// RVA: 0x57689C4 Offset: 0x57689C4 VA: 0x57689C4
	public void BuildResourceContentConfigData(uint prefabId, IGADFDKGMEI templateData, uint optionId, EUGCAssetProviderType type) { }

	[IDTag(1)]
	// RVA: 0x5768F48 Offset: 0x5768F48 VA: 0x5768F48
	public void BuildResourceContentConfigData(string assetId, IGADFDKGMEI templateData, uint optionId, EUGCAssetProviderType type) { }

	// RVA: 0x5769100 Offset: 0x5769100 VA: 0x5769100
	public void UnregisterObjectTemplate(string assetId) { }

	// RVA: 0x5769398 Offset: 0x5769398 VA: 0x5769398
	public void .ctor() { }
}
