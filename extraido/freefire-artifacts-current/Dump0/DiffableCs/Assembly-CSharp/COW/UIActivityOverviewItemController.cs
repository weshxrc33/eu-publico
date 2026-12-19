// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityOverviewItemController : UIBaseController // TypeDefIndex: 15392
{

	// Fields
	private UIActivityOverviewItemView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private AdvertDesc m_Data; // 0xC0
	private ClientActivityDesc m_OverViewDesc; // 0xC8
	private const string COMING_STRING = "TXT_OB8_GXQ_EVENT_NOTSTARTED";
	private const string ACTIVE_STRING = "TXT_LOBBY_EVENT_GOTO";
	private const string EXPIRED_STRING = "TXT_OB9_GXQ_GIFTMALL_TIMEOUT";
	private UIActivityOverviewItemController.EActivityState m_ActivityState; // 0xD0

	// Methods

	// RVA: 0x1978B44 Offset: 0x1978B44 VA: 0x1978B44
	public static ResourceID GetResourceID() { }

	// RVA: 0x1978BE8 Offset: 0x1978BE8 VA: 0x1978BE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19771D4 Offset: 0x19771D4 VA: 0x19771D4
	public void SetData(AdvertDesc data) { }

	// RVA: 0x1978F00 Offset: 0x1978F00 VA: 0x1978F00
	private void UpdateView() { }

	// RVA: 0x1979354 Offset: 0x1979354 VA: 0x1979354
	private void OnGoToClick() { }

	// RVA: 0x1979534 Offset: 0x1979534 VA: 0x1979534
	private void SendBannerClickLog(uint id) { }

	// RVA: 0x1977488 Offset: 0x1977488 VA: 0x1977488
	public void Reload() { }

	// RVA: 0x1979688 Offset: 0x1979688 VA: 0x1979688
	public void .ctor() { }

	// RVA: 0x1979710 Offset: 0x1979710 VA: 0x1979710
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EActivityState // TypeDefIndex: 15391
{

	// Fields
	public int value__; // 0x0
	public const UIActivityOverviewItemController.EActivityState Coming = 0;
	public const UIActivityOverviewItemController.EActivityState Normal = 1;
	public const UIActivityOverviewItemController.EActivityState Expired = 2;
}
