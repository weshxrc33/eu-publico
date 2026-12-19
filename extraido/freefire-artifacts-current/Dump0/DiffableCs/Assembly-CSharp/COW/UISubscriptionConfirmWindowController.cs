// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISubscriptionConfirmWindowController : UIPopupWindowController // TypeDefIndex: 23515
{

	// Fields
	private UISubscriptionConfirmWindowView m_View; // 0xF0
	private UISubscriptionConfirmWindowController.SubscriptionConfirmDisplayInfo m_Info; // 0xF8

	// Methods

	// RVA: 0x3FF5ADC Offset: 0x3FF5ADC VA: 0x3FF5ADC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FF5B88 Offset: 0x3FF5B88 VA: 0x3FF5B88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FF5E70 Offset: 0x3FF5E70 VA: 0x3FF5E70
	public void SetData(UISubscriptionConfirmWindowController.SubscriptionConfirmDisplayInfo info) { }

	// RVA: 0x3FF621C Offset: 0x3FF621C VA: 0x3FF621C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3FF6280 Offset: 0x3FF6280 VA: 0x3FF6280
	private void OnBtnOKClick() { }

	// RVA: 0x3FF6314 Offset: 0x3FF6314 VA: 0x3FF6314
	private void OnBtnConfirmClick() { }

	// RVA: 0x3FF66B0 Offset: 0x3FF66B0 VA: 0x3FF66B0
	private void OnBtnCancelClick() { }

	// RVA: 0x3FF6714 Offset: 0x3FF6714 VA: 0x3FF6714
	public void .ctor() { }

	// RVA: 0x3FF671C Offset: 0x3FF671C VA: 0x3FF671C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FF6724 Offset: 0x3FF6724 VA: 0x3FF6724
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ButtonStyle // TypeDefIndex: 23513
{

	// Fields
	public int value__; // 0x0
	public const UISubscriptionConfirmWindowController.ButtonStyle None = 0;
	public const UISubscriptionConfirmWindowController.ButtonStyle OK = 1;
	public const UISubscriptionConfirmWindowController.ButtonStyle Confirm_Cancel = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SubscriptionConfirmDisplayInfo // TypeDefIndex: 23514
{

	// Fields
	public string Title; // 0x10
	public string Desc_1; // 0x18
	public string Desc_2; // 0x20
	public string Desc_3; // 0x28
	public string Desc; // 0x30
	public string SubscriptionProductIdentifier; // 0x38
	public Action<string> OnOK; // 0x40
	public bool ShowClose; // 0x48
	public UISubscriptionConfirmWindowController.ButtonStyle ButtonStyle; // 0x4C
	public RebateCardInfo RebateCard; // 0x50
	public ClientMemberShipCardData MembershipCard; // 0x58

	// Methods

	// RVA: 0x3FF672C Offset: 0x3FF672C VA: 0x3FF672C
	public void .ctor() { }
}
