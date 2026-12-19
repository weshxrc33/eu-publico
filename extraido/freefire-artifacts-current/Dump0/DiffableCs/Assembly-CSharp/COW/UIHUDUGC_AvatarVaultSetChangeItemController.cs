// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_AvatarVaultSetChangeItemController : UIBaseController // TypeDefIndex: 19385
{

	// Fields
	private UIClothesSetChangeItemView m_View; // 0xB0
	private uint m_SetID; // 0xB8
	private Action<uint> m_OnClick; // 0xC0

	// Methods

	// RVA: 0x2B93404 Offset: 0x2B93404 VA: 0x2B93404
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B934B8 Offset: 0x2B934B8 VA: 0x2B934B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B936EC Offset: 0x2B936EC VA: 0x2B936EC
	public void SetViewData(uint setID, int index, bool isSelected, Action<uint> onClick) { }

	// RVA: 0x2B9384C Offset: 0x2B9384C VA: 0x2B9384C
	public void RefreshSelect(uint selectedSetID) { }

	// RVA: 0x2B93918 Offset: 0x2B93918 VA: 0x2B93918
	private void OnBtnClothesChangeClick() { }

	// RVA: 0x2B93998 Offset: 0x2B93998 VA: 0x2B93998
	public void .ctor() { }

	// RVA: 0x2B93A20 Offset: 0x2B93A20 VA: 0x2B93A20
	public void <>iFixBaseProxy_OnUIInit() { }
}
