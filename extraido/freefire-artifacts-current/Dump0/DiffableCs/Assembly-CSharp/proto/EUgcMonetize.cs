// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EUgcMonetize // TypeDefIndex: 7056
{

	// Methods

	// RVA: 0x3A8AF24 Offset: 0x3A8AF24 VA: 0x3A8AF24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum OwnerType // TypeDefIndex: 7053
{

	// Fields
	public int value__; // 0x0
	public const EUgcMonetize.OwnerType OwnerType_None = 0;
	public const EUgcMonetize.OwnerType OwnerType_Creator = 1;
	public const EUgcMonetize.OwnerType OwnerType_OfficialRevenue = 2;
	public const EUgcMonetize.OwnerType OwnerType_OfficialRisk = 3;
	public const EUgcMonetize.OwnerType OwnerType_OfficialCash = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum OrderType // TypeDefIndex: 7054
{

	// Fields
	public int value__; // 0x0
	public const EUgcMonetize.OrderType OrderType_None = 0;
	public const EUgcMonetize.OrderType OrderType_Sale = 1;
	public const EUgcMonetize.OrderType OrderType_Refund = 2;
	public const EUgcMonetize.OrderType OrderType_Transfer = 3;
	public const EUgcMonetize.OrderType OrderType_Clawback = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TransReason // TypeDefIndex: 7055
{

	// Fields
	public int value__; // 0x0
	public const EUgcMonetize.TransReason TransReason_None = 0;
	public const EUgcMonetize.TransReason TransReason_RevenueShare = 101;
	public const EUgcMonetize.TransReason TransReason_RefundDeduct = 102;
	public const EUgcMonetize.TransReason TransReason_ClawbackDeduct = 103;
	public const EUgcMonetize.TransReason TransReason_AdminTransfer = 104;
}
