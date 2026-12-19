// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PaymentShopUrlData : CSVBaseData // TypeDefIndex: 11750
{

	// Fields
	public uint ProcutionID; // 0x10
	public int ServerID; // 0x14
	public string AndroidPaymentShopUrl; // 0x18
	public string AndroidMaxPaymentShopUrl; // 0x20
	public string IOSPaymentShopUrl; // 0x28
	public string IOSMaxPaymentShopUrl; // 0x30
	public string AndroidThirdPartyPaymentShopUrl; // 0x38
	public string HuaWeiPaymentShopUrl; // 0x40
	public string SamsungPaymentShopUrl; // 0x48

	// Methods

	// RVA: 0x4DEC2D0 Offset: 0x4DEC2D0 VA: 0x4DEC2D0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DEC32C Offset: 0x4DEC32C VA: 0x4DEC32C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4DEC654 Offset: 0x4DEC654 VA: 0x4DEC654
	public void .ctor() { }

	// RVA: 0x4DEC6DC Offset: 0x4DEC6DC VA: 0x4DEC6DC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DEC728 Offset: 0x4DEC728 VA: 0x4DEC728
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
