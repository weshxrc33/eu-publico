// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WishListItem // TypeDefIndex: 27522
{

	// Fields
	public CSSharedItemData itemData; // 0x10
	private BaseItemInfo m_baseItemInfo; // 0x18
	public uint addToWishListTimeStamp; // 0x20
	private bool isHadFindGiftItem; // 0x24
	public GiftItem m_giftItem; // 0x28

	// Properties
	public BaseItemInfo baseItemInfo { get; }
	public GiftItem giftItem { get; }

	// Methods

	// RVA: 0x4E3B1EC Offset: 0x4E3B1EC VA: 0x4E3B1EC
	public BaseItemInfo get_baseItemInfo() { }

	// RVA: 0x4E3B2F0 Offset: 0x4E3B2F0 VA: 0x4E3B2F0
	public GiftItem get_giftItem() { }

	// RVA: 0x4E3B3DC Offset: 0x4E3B3DC VA: 0x4E3B3DC
	public void .ctor() { }
}
