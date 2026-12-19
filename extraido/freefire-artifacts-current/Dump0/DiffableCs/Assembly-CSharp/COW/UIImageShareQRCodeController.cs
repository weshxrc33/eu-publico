// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIImageShareQRCodeController : UIBaseController // TypeDefIndex: 22354
{

	// Fields
	private UIImageShareQRCodeView m_View; // 0xB0
	private UIQRCodeController m_QRCodeCtrl; // 0xB8
	private UIModelUser m_ModelUser; // 0xC0
	private UIModelQRCode m_ModelQRCode; // 0xC8
	private uint m_CurQRCodeType; // 0xD0

	// Methods

	// RVA: 0x3A5A6AC Offset: 0x3A5A6AC VA: 0x3A5A6AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A5A760 Offset: 0x3A5A760 VA: 0x3A5A760 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A5A99C Offset: 0x3A5A99C VA: 0x3A5A99C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3A5AA00 Offset: 0x3A5AA00 VA: 0x3A5AA00 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A5AA68 Offset: 0x3A5AA68 VA: 0x3A5AA68
	private void CreateQRCode(Transform transform, Texture2D texture, int depth = 100) { }

	// RVA: 0x3A5AC38 Offset: 0x3A5AC38 VA: 0x3A5AC38
	public void SetProfileData(int depth = 100, uint qrCodeType = 1) { }

	// RVA: 0x3A5B0B8 Offset: 0x3A5B0B8 VA: 0x3A5B0B8
	public void .ctor() { }

	// RVA: 0x3A5B140 Offset: 0x3A5B140 VA: 0x3A5B140
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A5B148 Offset: 0x3A5B148 VA: 0x3A5B148
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3A5B150 Offset: 0x3A5B150 VA: 0x3A5B150
	public void <>iFixBaseProxy_OnUIDestory() { }
}
