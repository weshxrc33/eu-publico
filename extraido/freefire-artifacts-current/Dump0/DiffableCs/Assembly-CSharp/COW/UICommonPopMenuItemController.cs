// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICommonPopMenuItemController : UIBaseController // TypeDefIndex: 20190
{

	// Fields
	protected UICommonPopMenuItemView m_View; // 0xB0
	protected CommonPopMenuData m_Data; // 0xB8
	private Vector3 m_localPostition; // 0xC0

	// Methods

	// RVA: 0x2FAEDF4 Offset: 0x2FAEDF4 VA: 0x2FAEDF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FAEEA0 Offset: 0x2FAEEA0 VA: 0x2FAEEA0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FAF10C Offset: 0x2FAF10C VA: 0x2FAF10C Slot: 56
	public virtual void SetItemData(CommonPopMenuData data, int width, int height) { }

	// RVA: 0x2FAF504 Offset: 0x2FAF504 VA: 0x2FAF504
	public int getTextPixelWidth() { }

	// RVA: 0x2FAF57C Offset: 0x2FAF57C VA: 0x2FAF57C
	public void setContainerWidth(int width) { }

	// RVA: 0x2FAF744 Offset: 0x2FAF744 VA: 0x2FAF744 Slot: 57
	protected virtual void OnPopMenuItemClick() { }

	// RVA: 0x2FAF848 Offset: 0x2FAF848 VA: 0x2FAF848
	public void .ctor() { }

	// RVA: 0x2FAF8D0 Offset: 0x2FAF8D0 VA: 0x2FAF8D0
	public void <>iFixBaseProxy_OnUIInit() { }
}
