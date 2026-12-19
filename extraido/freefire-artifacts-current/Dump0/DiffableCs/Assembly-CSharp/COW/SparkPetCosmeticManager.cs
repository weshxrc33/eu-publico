// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SparkPetCosmeticManager // TypeDefIndex: 15928
{

	// Fields
	private SparkPetCosmeticManager.CosmeticSlot[] m_CosmeticSlots; // 0x10
	private Entity m_OwnerEntity; // 0x18
	private const int COSMETIC_TYPE_COUNT = 5;
	private GameObject[] m_HideMaterialByDressUp; // 0x20
	private bool m_IsHeadMaterialHidden; // 0x28

	// Methods

	// RVA: 0x1B4A26C Offset: 0x1B4A26C VA: 0x1B4A26C
	public void .ctor(Entity ownerEntity, GameObject[] hideMaterialByDressUp) { }

	// RVA: 0x1B4A66C Offset: 0x1B4A66C VA: 0x1B4A66C
	public void UpdateCosmetics(SparkPetCosmeticData cosmeticData) { }

	// RVA: 0x1B4A790 Offset: 0x1B4A790 VA: 0x1B4A790
	public void UpdateCosmeticItem(ESparkPetCosmeticType cosmeticType, ResourceID resourceID) { }

	// RVA: 0x1B4BE70 Offset: 0x1B4BE70 VA: 0x1B4BE70
	public void RecycleAllCosmetics() { }

	// RVA: 0x1B4BF60 Offset: 0x1B4BF60 VA: 0x1B4BF60
	public void Clear() { }

	// RVA: 0x1B4C440 Offset: 0x1B4C440 VA: 0x1B4C440
	public void SetAnimHideCosmeticsVisible(bool visible) { }

	// RVA: 0x1B4AD54 Offset: 0x1B4AD54 VA: 0x1B4AD54
	public void RefreshHeadMaterialVisibility() { }

	// RVA: 0x1B4ACEC Offset: 0x1B4ACEC VA: 0x1B4ACEC
	private int GetSlotIndex(ESparkPetCosmeticType cosmeticType) { }

	// RVA: 0x1B4B02C Offset: 0x1B4B02C VA: 0x1B4B02C
	private void RecycleCosmeticSlot(SparkPetCosmeticManager.CosmeticSlot slot) { }

	// RVA: 0x1B4B19C Offset: 0x1B4B19C VA: 0x1B4B19C
	private GameObject LoadAndAttachCosmetic(ResourceID resourceID, ref ITransformNode cachedParent) { }

	// RVA: 0x1B4CF98 Offset: 0x1B4CF98 VA: 0x1B4CF98
	private void ProcessChildBoneNameRefs(GameObject rootGO) { }

	// RVA: 0x1B4CB0C Offset: 0x1B4CB0C VA: 0x1B4CB0C
	private void RestoreBoneNameRefs(GameObject rootGO) { }

	// RVA: 0x1B4CDB4 Offset: 0x1B4CDB4 VA: 0x1B4CDB4
	private void ResetCosmeticTransform(GameObject cosmeticGO) { }

	// RVA: 0x1B4CA1C Offset: 0x1B4CA1C VA: 0x1B4CA1C
	private void SetGameObjectActive(GameObject go, bool active) { }

	// RVA: 0x1B4B664 Offset: 0x1B4B664 VA: 0x1B4B664
	private void HideHeadMaterial() { }

	// RVA: 0x1B4BCB0 Offset: 0x1B4BCB0 VA: 0x1B4BCB0
	private void ShowHeadMaterial() { }

	// RVA: 0x1B4B824 Offset: 0x1B4B824 VA: 0x1B4B824
	private bool IsAnyOtherCosmeticHidingHeadMaterial(int excludeSlotIndex) { }

	// RVA: 0x1B4ADCC Offset: 0x1B4ADCC VA: 0x1B4ADCC
	private uint GetItemIDFromResourceID(ResourceID resourceID) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CosmeticSlot // TypeDefIndex: 15927
{

	// Fields
	public GameObject CosmeticGO; // 0x10
	public ResourceID CurrentID; // 0x18
	public ITransformNode ParentNode; // 0x20

	// Methods

	// RVA: 0x1B4A5F8 Offset: 0x1B4A5F8 VA: 0x1B4A5F8
	public void .ctor() { }
}
