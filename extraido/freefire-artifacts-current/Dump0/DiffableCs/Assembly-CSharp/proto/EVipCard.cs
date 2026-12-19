// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EVipCard // TypeDefIndex: 7154
{

	// Methods

	// RVA: 0x3A8DA14 Offset: 0x3A8DA14 VA: 0x3A8DA14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VipCardType // TypeDefIndex: 7147
{

	// Fields
	public int value__; // 0x0
	public const EVipCard.VipCardType VipCardType_NONE = 0;
	public const EVipCard.VipCardType VipCardType_WEEKLY = 1;
	public const EVipCard.VipCardType VipCardType_MONTHLY = 2;
	public const EVipCard.VipCardType VipCardType_MINI_WEEKLY = 4;
	public const EVipCard.VipCardType VipCardType_MAX = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AwardStatus // TypeDefIndex: 7148
{

	// Fields
	public int value__; // 0x0
	public const EVipCard.AwardStatus AwardStatus_INIT = 0;
	public const EVipCard.AwardStatus AwardStatus_CLAIMED = 1;
	public const EVipCard.AwardStatus AwardStatus_LOGIN_NOT_CLAIMED = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GoodsType // TypeDefIndex: 7149
{

	// Fields
	public int value__; // 0x0
	public const EVipCard.GoodsType GoodsType_NONE = 0;
	public const EVipCard.GoodsType GoodsType_VIPONLY = 1;
	public const EVipCard.GoodsType GoodsType_FREE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GoodsPriceType // TypeDefIndex: 7150
{

	// Fields
	public int value__; // 0x0
	public const EVipCard.GoodsPriceType GoodsPriceType_NONE = 0;
	public const EVipCard.GoodsPriceType GoodsPriceType_GEMS = 1;
	public const EVipCard.GoodsPriceType GoodsPriceType_COINS = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RebateType // TypeDefIndex: 7151
{

	// Fields
	public int value__; // 0x0
	public const EVipCard.RebateType RebateType_NONE = 0;
	public const EVipCard.RebateType RebateType_WEEKLY = 1;
	public const EVipCard.RebateType RebateType_MONTHLY = 2;
	public const EVipCard.RebateType RebateType_WEEKLY_DISCOUNT = 3;
	public const EVipCard.RebateType RebateType_MONTHLY_DISCOUNT = 4;
	public const EVipCard.RebateType RebateType_MINI_WEEKLY = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PrivilegeID // TypeDefIndex: 7152
{

	// Fields
	public int value__; // 0x0
	public const EVipCard.PrivilegeID PrivilegeID_NONE = 0;
	public const EVipCard.PrivilegeID PrivilegeID_V_BADGE = 1;
	public const EVipCard.PrivilegeID PrivilegeID_PROFILE_USE = 2;
	public const EVipCard.PrivilegeID PrivilegeID_PET_USE = 3;
	public const EVipCard.PrivilegeID PrivilegeID_MSG_BUBBLE = 4;
	public const EVipCard.PrivilegeID PrivilegeID_FRIEND_LIMIT = 5;
	public const EVipCard.PrivilegeID PrivilegeID_CLOTHES_SLOT_LIMIT = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MembershipRebateType // TypeDefIndex: 7153
{

	// Fields
	public int value__; // 0x0
	public const EVipCard.MembershipRebateType MembershipRebateType_NONE = 0;
	public const EVipCard.MembershipRebateType MembershipRebateType_TRIDUUM = 1;
	public const EVipCard.MembershipRebateType MembershipRebateType_WEEKLY = 2;
	public const EVipCard.MembershipRebateType MembershipRebateType_MONTHLY = 3;
}
