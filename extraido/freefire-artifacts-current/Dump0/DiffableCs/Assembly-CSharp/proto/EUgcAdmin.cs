// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EUgcAdmin // TypeDefIndex: 7062
{

	// Methods

	// RVA: 0x3A8AF2C Offset: 0x3A8AF2C VA: 0x3A8AF2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TransReason // TypeDefIndex: 7057
{

	// Fields
	public int value__; // 0x0
	public const EUgcAdmin.TransReason TransReason_None = 0;
	public const EUgcAdmin.TransReason TransReason_Admin = 1;
	public const EUgcAdmin.TransReason TransReason_ExchangeTokens = 2;
	public const EUgcAdmin.TransReason TransReason_PurchaseProduct = 3;
	public const EUgcAdmin.TransReason TransReason_ConsumeItemByGS = 4;
	public const EUgcAdmin.TransReason TransReason_RefundProduct = 5;
	public const EUgcAdmin.TransReason TransReason_ClawbackTokens = 6;
	public const EUgcAdmin.TransReason TransReason_ReverseTokens = 7;
	public const EUgcAdmin.TransReason TransReason_RevenueShare = 101;
	public const EUgcAdmin.TransReason TransReason_RefundDeduct = 102;
	public const EUgcAdmin.TransReason TransReason_ClawbackDeduct = 103;
	public const EUgcAdmin.TransReason TransReason_AdminTransfer = 104;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum QueryType // TypeDefIndex: 7058
{

	// Fields
	public int value__; // 0x0
	public const EUgcAdmin.QueryType QueryType_Player = 0;
	public const EUgcAdmin.QueryType QueryType_Creator = 1;
	public const EUgcAdmin.QueryType QueryType_OfficialRevenue = 2;
	public const EUgcAdmin.QueryType QueryType_OfficialRisk = 3;
	public const EUgcAdmin.QueryType QueryType_OfficialCash = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TxDirection // TypeDefIndex: 7059
{

	// Fields
	public int value__; // 0x0
	public const EUgcAdmin.TxDirection TxDirection_All = 0;
	public const EUgcAdmin.TxDirection TxDirection_Income = 1;
	public const EUgcAdmin.TxDirection TxDirection_Expense = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ItemsTransReason // TypeDefIndex: 7060
{

	// Fields
	public int value__; // 0x0
	public const EUgcAdmin.ItemsTransReason ItemsTransReason_None = 0;
	public const EUgcAdmin.ItemsTransReason ItemsTransReason_PurchaseProduct = 3;
	public const EUgcAdmin.ItemsTransReason ItemsTransReason_ConsumeItemByGS = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ReverseTokensMode // TypeDefIndex: 7061
{

	// Fields
	public int value__; // 0x0
	public const EUgcAdmin.ReverseTokensMode ReverseTokensMode_All = 0;
	public const EUgcAdmin.ReverseTokensMode ReverseTokensMode_Specific = 1;
}
