// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCheckOwnedBeforeSendGiftRes // TypeDefIndex: 8322
{

	// Fields
	[ProtoMember(2)]
	public List<CSCheckOwnedBeforeSendGiftRes.ItemsSource> accs_owned_list; // 0x10

	// Methods

	// RVA: 0x3C944D0 Offset: 0x3C944D0 VA: 0x3C944D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class ItemSource // TypeDefIndex: 8319
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public uint commodity_id; // 0x14
	[ProtoMember(3)]
	public CSCheckOwnedBeforeSendGiftRes.GiftSource source; // 0x18

	// Methods

	// RVA: 0x3C9455C Offset: 0x3C9455C VA: 0x3C9455C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class ItemsSource // TypeDefIndex: 8320
{

	// Fields
	[ProtoMember(1)]
	public List<CSCheckOwnedBeforeSendGiftRes.ItemSource> items; // 0x10

	// Methods

	// RVA: 0x3C94564 Offset: 0x3C94564 VA: 0x3C94564
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GiftSource // TypeDefIndex: 8321
{

	// Fields
	public int value__; // 0x0
	public const CSCheckOwnedBeforeSendGiftRes.GiftSource GiftSource_None = 0;
	public const CSCheckOwnedBeforeSendGiftRes.GiftSource GiftSource_INVENTORY = 1;
	public const CSCheckOwnedBeforeSendGiftRes.GiftSource GiftSource_MAIL = 2;
}
