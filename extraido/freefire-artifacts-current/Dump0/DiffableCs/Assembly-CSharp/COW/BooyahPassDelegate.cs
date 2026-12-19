// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BooyahPassDelegate : PayUtility.PaymentDelegate // TypeDefIndex: 24748
{

	// Fields
	private static BooyahPassDelegate m_Instance; // 0x0
	private bool m_IsDuoVersionLocked; // 0x38
	private bool m_IsSubscriptionLocked; // 0x39
	private string m_LastPurchasedSubscriptionProduct; // 0x40
	private string[] m_DemandDuoVersionProducts; // 0x48
	private string[] m_DemandSubscriptionProducts; // 0x50

	// Properties
	public static BooyahPassDelegate I { get; }
	public override string Name { get; }

	// Methods

	// RVA: 0x44D6C64 Offset: 0x44D6C64 VA: 0x44D6C64
	public static BooyahPassDelegate get_I() { }

	// RVA: 0x44D6DE0 Offset: 0x44D6DE0 VA: 0x44D6DE0 Slot: 4
	public override string get_Name() { }

	// RVA: 0x44D6E68 Offset: 0x44D6E68 VA: 0x44D6E68 Slot: 19
	public override void OnProductsUpdated(string reason, bool result, string[] productIdentifiers) { }

	// RVA: 0x44D7244 Offset: 0x44D7244 VA: 0x44D7244 Slot: 22
	public override PayUtility.PaymentDelegate.ProductPurchasedReaction OnProductPurchased(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result, string productIdentifier, long rebateId, int quantity) { }

	// RVA: 0x44D7680 Offset: 0x44D7680 VA: 0x44D7680 Slot: 25
	public override void OnPurchasing(string reason, bool willPurchase, string productIdentifier, long rebateId, bool isEvent, long eventId) { }

	// RVA: 0x44D77E8 Offset: 0x44D77E8 VA: 0x44D77E8
	public bool IsAllProductsAvailable() { }

	// RVA: 0x44D78A0 Offset: 0x44D78A0 VA: 0x44D78A0
	public void UpdateProductsInDemand(string[] duoVersions, string[] subscriptions, string[] demand, string reason) { }

	// RVA: 0x44D7AB4 Offset: 0x44D7AB4 VA: 0x44D7AB4
	public void ResetProductsInDemand() { }

	// RVA: 0x44D752C Offset: 0x44D752C VA: 0x44D752C
	public void SetDuoVersionOperationLock(bool lockOperation) { }

	// RVA: 0x44D70E8 Offset: 0x44D70E8 VA: 0x44D70E8
	public void SetSubscriptionOperationLock(bool lockOperation) { }

	// RVA: 0x44D6D28 Offset: 0x44D6D28 VA: 0x44D6D28
	public void .ctor() { }

	// RVA: 0x44D7BA4 Offset: 0x44D7BA4 VA: 0x44D7BA4
	public void <>iFixBaseProxy_OnProductsUpdated(string P0, bool P1, string[] P2) { }

	// RVA: 0x44D7BAC Offset: 0x44D7BAC VA: 0x44D7BAC
	public PayUtility.PaymentDelegate.ProductPurchasedReaction <>iFixBaseProxy_OnProductPurchased(string P0, PayUtility.PaymentDelegate.ProductPurchasedResult P1, string P2, long P3, int P4) { }

	// RVA: 0x44D7BB4 Offset: 0x44D7BB4 VA: 0x44D7BB4
	public void <>iFixBaseProxy_OnPurchasing(string P0, bool P1, string P2, long P3, bool P4, long P5) { }
}
