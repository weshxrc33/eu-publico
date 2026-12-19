// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EUgcInventory // TypeDefIndex: 7052
{

	// Methods

	// RVA: 0x3A8AF1C Offset: 0x3A8AF1C VA: 0x3A8AF1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TransReason // TypeDefIndex: 7051
{

	// Fields
	public int value__; // 0x0
	public const EUgcInventory.TransReason TransReason_None = 0;
	public const EUgcInventory.TransReason TransReason_Admin = 1;
	public const EUgcInventory.TransReason TransReason_ExchangeTokens = 2;
	public const EUgcInventory.TransReason TransReason_PurchaseProduct = 3;
	public const EUgcInventory.TransReason TransReason_ConsumeItemByGS = 4;
	public const EUgcInventory.TransReason TransReason_RefundProduct = 5;
	public const EUgcInventory.TransReason TransReason_ClawbackTokens = 6;
	public const EUgcInventory.TransReason TransReason_ReverseTokens = 7;
}
