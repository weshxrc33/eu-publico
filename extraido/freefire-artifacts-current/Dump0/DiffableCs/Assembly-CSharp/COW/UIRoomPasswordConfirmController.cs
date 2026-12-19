// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomPasswordConfirmController : UIPopupWindowController // TypeDefIndex: 23339
{

	// Fields
	private UIRoomPasswordConfirmView m_View; // 0xF0
	private Action<string, string, string> m_ConfirmCallback; // 0xF8
	private UIRoomPasswordConfirmController.UIStyle m_Style; // 0x100

	// Methods

	// RVA: 0x3F2B780 Offset: 0x3F2B780 VA: 0x3F2B780
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F2B82C Offset: 0x3F2B82C VA: 0x3F2B82C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F2BAC0 Offset: 0x3F2BAC0 VA: 0x3F2BAC0
	public void SetUIStyle(UIRoomPasswordConfirmController.UIStyle style) { }

	// RVA: 0x3F2BB84 Offset: 0x3F2BB84 VA: 0x3F2BB84
	private void RefreshCacheGroupName() { }

	// RVA: 0x3F2C150 Offset: 0x3F2C150 VA: 0x3F2C150
	public void SetConfirmCallback(Action<string, string, string> callback) { }

	// RVA: 0x3F2C1B8 Offset: 0x3F2C1B8 VA: 0x3F2C1B8
	private void OnBtnConfirm() { }

	// RVA: 0x3F2C7B4 Offset: 0x3F2C7B4 VA: 0x3F2C7B4
	private void OnBtnClose() { }

	// RVA: 0x3F2C818 Offset: 0x3F2C818 VA: 0x3F2C818
	public void .ctor() { }

	// RVA: 0x3F2C820 Offset: 0x3F2C820 VA: 0x3F2C820
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UIStyle // TypeDefIndex: 23338
{

	// Fields
	public int value__; // 0x0
	public const UIRoomPasswordConfirmController.UIStyle PasswordOnly = 0;
	public const UIRoomPasswordConfirmController.UIStyle GroupNameAndPassword = 1;
}
