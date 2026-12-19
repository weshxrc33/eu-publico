// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDPlayerAttributeUpController : UIBaseController // TypeDefIndex: 21784
{

	// Fields
	private const int MAX_ITEM_COUNT = 4;
	private float m_ItemDeltaY; // 0xAC
	private UIHUDPlayerAttributeUpItem m_ItemTemplate; // 0xB0
	private Vector3 m_TemlateLocPos; // 0xB8
	private Queue<UIHUDPlayerAttributeUpItem> m_ItemQ; // 0xC8

	// Methods

	// RVA: 0x37B3824 Offset: 0x37B3824 VA: 0x37B3824
	public static ResourceID GetResourceID() { }

	// RVA: 0x37B38D0 Offset: 0x37B38D0 VA: 0x37B38D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37B39CC Offset: 0x37B39CC VA: 0x37B39CC
	public void ShowMessage(string msg) { }

	// RVA: 0x37B3A8C Offset: 0x37B3A8C VA: 0x37B3A8C
	public UIHUDPlayerAttributeUpItem DequeueItem() { }

	// RVA: 0x37B3D0C Offset: 0x37B3D0C VA: 0x37B3D0C
	public void Reposition() { }

	// RVA: 0x37B3F48 Offset: 0x37B3F48 VA: 0x37B3F48
	public void .ctor() { }

	// RVA: 0x37B4000 Offset: 0x37B4000 VA: 0x37B4000
	public void <>iFixBaseProxy_OnUIInit() { }
}
