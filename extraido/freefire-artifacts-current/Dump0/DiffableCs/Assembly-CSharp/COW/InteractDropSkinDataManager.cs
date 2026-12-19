// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InteractDropSkinDataManager : SingletonModule<InteractDropSkinDataManager> // TypeDefIndex: 11592
{

	// Fields
	private CSVAsyncDataMap<uint, BigItemInteractDropConfigData> m_SkinDatas; // 0x18
	public const uint SKIN_TYPE_DEFAULT = 0;
	public const uint SKIN_TYPE_CSABILITYPOINT_DEFAULT = 13;

	// Methods

	// RVA: 0x4B43714 Offset: 0x4B43714 VA: 0x4B43714 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4B43814 Offset: 0x4B43814 VA: 0x4B43814 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4B4389C Offset: 0x4B4389C VA: 0x4B4389C
	public BigItemInteractDropConfigData GetSkinDataByType(uint skinType) { }

	// RVA: 0x4B43958 Offset: 0x4B43958 VA: 0x4B43958
	public string GetModelRes(uint skinType) { }

	// RVA: 0x4B43A54 Offset: 0x4B43A54 VA: 0x4B43A54
	public string GetMapIconRes(uint skinType) { }

	// RVA: 0x4B43B68 Offset: 0x4B43B68 VA: 0x4B43B68
	public void .ctor() { }
}
