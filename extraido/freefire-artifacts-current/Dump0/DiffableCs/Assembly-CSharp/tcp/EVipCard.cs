// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EVipCard // TypeDefIndex: 2457
{

	// Methods

	// RVA: 0x2317544 Offset: 0x2317544 VA: 0x2317544
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2454
{

	// Fields
	public int value__; // 0x0
	public const EVipCard.Proto Proto_NONE = 0;
	public const EVipCard.Proto Proto_PURCHASE_CARD_NTF = 1;
	public const EVipCard.Proto Proto_PURCHASE_MEMBERSHIP_NTF = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2455
{

	// Fields
	public int value__; // 0x0
	public const EVipCard.ErrCode ErrCode_SUSS = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VipCardType // TypeDefIndex: 2456
{

	// Fields
	public int value__; // 0x0
	public const EVipCard.VipCardType VipCardType_NONE = 0;
	public const EVipCard.VipCardType VipCardType_WEEKLY = 1;
	public const EVipCard.VipCardType VipCardType_MONTHLY = 2;
	public const EVipCard.VipCardType VipCardType_SVIP = 3;
	public const EVipCard.VipCardType VipCardType_MINI_WEEKLY = 4;
}
