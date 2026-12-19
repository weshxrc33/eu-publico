// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PaymentShopConfigDataManager : SingletonModule<PaymentShopConfigDataManager> // TypeDefIndex: 11753
{

	// Fields
	private const int DEFAULTSERVERID = 0;
	private List<PaymentShopUrlData> m_Datas; // 0x18

	// Methods

	// RVA: 0x4DEC730 Offset: 0x4DEC730 VA: 0x4DEC730 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4DEC7D8 Offset: 0x4DEC7D8 VA: 0x4DEC7D8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4DECB00 Offset: 0x4DECB00 VA: 0x4DECB00
	public string GetPaymentShopUrl(bool isProduction, int serverID, PaymentShopConfigDataManager.PaymentShopPlatformType platformType) { }

	// RVA: 0x4DECD64 Offset: 0x4DECD64 VA: 0x4DECD64
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PaymentShopPlatformType // TypeDefIndex: 11751
{

	// Fields
	public int value__; // 0x0
	public const PaymentShopConfigDataManager.PaymentShopPlatformType Default = 0;
	public const PaymentShopConfigDataManager.PaymentShopPlatformType IOS = 1;
	public const PaymentShopConfigDataManager.PaymentShopPlatformType Android = 2;
	public const PaymentShopConfigDataManager.PaymentShopPlatformType IOSMAX = 3;
	public const PaymentShopConfigDataManager.PaymentShopPlatformType AndroidMAX = 4;
	public const PaymentShopConfigDataManager.PaymentShopPlatformType AndroidThirdParty = 5;
	public const PaymentShopConfigDataManager.PaymentShopPlatformType HuaWei = 6;
	public const PaymentShopConfigDataManager.PaymentShopPlatformType Samsung = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 11752
{

	// Fields
	public int serverID; // 0x10
	public uint productionID; // 0x14

	// Methods

	// RVA: 0x4DECD5C Offset: 0x4DECD5C VA: 0x4DECD5C
	public void .ctor() { }

	// RVA: 0x4DECE0C Offset: 0x4DECE0C VA: 0x4DECE0C
	internal bool <GetPaymentShopUrl>b__0(PaymentShopUrlData x) { }

	// RVA: 0x4DECE48 Offset: 0x4DECE48 VA: 0x4DECE48
	internal bool <GetPaymentShopUrl>b__1(PaymentShopUrlData x) { }
}
