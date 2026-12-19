// Dll : Assembly-CSharp.dll
// Namespace: COW
public class OptionalDownloadDefaultIconShowManager : SingletonModule<OptionalDownloadDefaultIconShowManager> // TypeDefIndex: 11720
{

	// Fields
	private Dictionary<uint, Dictionary<uint, ResourceID>> m_OptionalSpecialCollectionDict; // 0x18
	private Dictionary<uint, ResourceID> m_OptionalDownloadDefaultIconShowDict; // 0x20
	private Dictionary<uint, ResourceID> m_OptionalDownloadClothresIconShowDict; // 0x28

	// Methods

	// RVA: 0x4DE1BC4 Offset: 0x4DE1BC4 VA: 0x4DE1BC4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4DE1C80 Offset: 0x4DE1C80 VA: 0x4DE1C80 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4DE2D40 Offset: 0x4DE2D40 VA: 0x4DE2D40
	public ResourceID GetItemDefaultShowIconByItemID(uint itemID) { }

	[IDTag(1)]
	// RVA: 0x4DE3268 Offset: 0x4DE3268 VA: 0x4DE3268
	public ResourceID GetItemDefaultShowIconByItem(BaseItemInfo item) { }

	[IDTag(0)]
	// RVA: 0x4DE2F68 Offset: 0x4DE2F68 VA: 0x4DE2F68
	public ResourceID GetItemDefaultShowIconByItem(CSSharedItemData cssItemData) { }

	// RVA: 0x4DE3498 Offset: 0x4DE3498 VA: 0x4DE3498
	public ResourceID GetItemDefaultIconByItemType(uint type, uint subType, uint OtherType) { }

	// RVA: 0x4DE2CB4 Offset: 0x4DE2CB4 VA: 0x4DE2CB4
	protected uint GetDictKeyByItemType(uint type, uint subType, uint otherInfo) { }

	// RVA: 0x4DE2BB8 Offset: 0x4DE2BB8 VA: 0x4DE2BB8
	protected bool CheckIsSpeicalType(uint type, uint subType) { }

	// RVA: 0x4DE2C3C Offset: 0x4DE2C3C VA: 0x4DE2C3C
	protected bool CheckIsClothresType(uint type, uint subType) { }

	// RVA: 0x4DE37B8 Offset: 0x4DE37B8 VA: 0x4DE37B8
	public float GetItemUnDownloadedSpriteAlpha(uint id) { }

	// RVA: 0x4DE389C Offset: 0x4DE389C VA: 0x4DE389C
	public void .ctor() { }
}
