// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallGiftSendController : UIMallPurchaseBaseController // TypeDefIndex: 17649
{

	// Fields
	private GiftItem m_GiftItemData; // 0x150
	private PrimeStoreItemDesc m_PrimeGiftItemData; // 0x158
	private string m_ReceiversName; // 0x160
	private Dictionary<ulong, string> m_MessageDict; // 0x168
	private ulong[] m_ReceiversIdList; // 0x170
	private EGiftStore_BuddyType m_BuddyType; // 0x178
	private EGiftSendSource m_GiftSource; // 0x17C
	private bool m_IsPrimeSend; // 0x180
	private string m_Message; // 0x188
	private uint m_TrueShowPrice; // 0x190

	// Methods

	// RVA: 0x23A82C0 Offset: 0x23A82C0 VA: 0x23A82C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x23A836C Offset: 0x23A836C VA: 0x23A836C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23A855C Offset: 0x23A855C VA: 0x23A855C
	private void OnGemsPurchaseBtnClick() { }

	// RVA: 0x23A8684 Offset: 0x23A8684 VA: 0x23A8684
	private void OnGoldPurchaseBtnClick() { }

	// RVA: 0x23A860C Offset: 0x23A860C VA: 0x23A860C
	private void SendItem(EInventory.CurrencyType currency) { }

	// RVA: 0x23A87E8 Offset: 0x23A87E8 VA: 0x23A87E8
	public void RefreshData(GiftItem giftItem, ulong[] receiversIdList, EGiftStore_BuddyType buddyType, string message, string receiversName, int itemCount = 1, Dictionary<ulong, string> messageDict, EGiftSendSource source = 5, bool isPrime = false) { }

	// RVA: 0x23A8BC4 Offset: 0x23A8BC4 VA: 0x23A8BC4
	private void SetPriceData() { }

	// RVA: 0x23A8DCC Offset: 0x23A8DCC VA: 0x23A8DCC
	public void .ctor() { }

	// RVA: 0x23A8DDC Offset: 0x23A8DDC VA: 0x23A8DDC
	public void <>iFixBaseProxy_OnUIInit() { }
}
