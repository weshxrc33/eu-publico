// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EInventory // TypeDefIndex: 1906
{

	// Methods

	// RVA: 0x2209A34 Offset: 0x2209A34 VA: 0x2209A34
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1904
{

	// Fields
	public int value__; // 0x0
	public const EInventory.Proto Proto_NONE = 0;
	public const EInventory.Proto Proto_TOPUP_NTF = 1;
	public const EInventory.Proto Proto_MONEY_UPDATE_NTF = 2;
	public const EInventory.Proto Proto_NEW_ITEMS_NTF = 3;
	public const EInventory.Proto proto_REBATECARD_NTF = 4;
	public const EInventory.Proto proto_REBATECARD_REDEEM_NTF = 5;
	public const EInventory.Proto proto_ITEM_CHANGE = 6;
	public const EInventory.Proto proto_SELECTED_ITEMS_CHANGE = 7;
	public const EInventory.Proto proto_EP_CARD_NTF = 8;
	public const EInventory.Proto Proto_INSTALLMENT_ITEMS_NEW_NTF = 9;
	public const EInventory.Proto Proto_INSTALLMENT_ITEMS_CHANGE_NTF = 10;
	public const EInventory.Proto Proto_INSTALLMENT_ITEMS_DELETE_NTF = 11;
	public const EInventory.Proto Proto_INSTALLMENT_PAY_NTF = 12;
	public const EInventory.Proto Proto_LIMITED_AVATAR_OUT_EXPIRE_NTF = 13;
	public const EInventory.Proto Proto_VIRTUAL_BRAND_NTF = 14;
	public const EInventory.Proto Proto_TAILOR_CHANGE_NTF = 15;
	public const EInventory.Proto Proto_LIMITED_PET_OUT_EXPIRE_NTF = 16;
	public const EInventory.Proto Proto_COINS_OUT_GAME_NTF = 17;
	public const EInventory.Proto Proto_Exceed_MAX_NUM_ITEMS_NTF = 18;
	public const EInventory.Proto Proto_WISH_LIST_OUT_NTF = 19;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1905
{

	// Fields
	public int value__; // 0x0
	public const EInventory.ErrCode ErrCode_SUSS = 0;
}
