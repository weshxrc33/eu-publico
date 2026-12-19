// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITailorClothItemController : UIBaseController // TypeDefIndex: 19264
{

	// Fields
	private UITailorClothItemView m_View; // 0xB0
	private TailorItemInfo m_TailorItemInfo; // 0xB8
	private UIModelTailor m_ModelTailor; // 0xC0
	private uint m_TailorID; // 0xC8
	private bool m_Invalid; // 0xCC
	private uint m_PreviewAvatarID; // 0xD0

	// Methods

	// RVA: 0x2B1114C Offset: 0x2B1114C VA: 0x2B1114C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B114AC Offset: 0x2B114AC VA: 0x2B114AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B11558 Offset: 0x2B11558 VA: 0x2B11558
	public void SetData(TailorItemInfo info, uint tailorID, uint previewAvatarID) { }

	// RVA: 0x2B115FC Offset: 0x2B115FC VA: 0x2B115FC
	private void HideAllUI() { }

	// RVA: 0x2B11718 Offset: 0x2B11718 VA: 0x2B11718
	private void RefreshView() { }

	// RVA: 0x2B11A48 Offset: 0x2B11A48 VA: 0x2B11A48
	private void ShowEquip() { }

	// RVA: 0x2B11AE8 Offset: 0x2B11AE8 VA: 0x2B11AE8
	private void OnClothItemClick() { }

	// RVA: 0x2B11D00 Offset: 0x2B11D00 VA: 0x2B11D00
	private void OnTailorItemClick(TailorItemInfo ctx) { }

	// RVA: 0x2B11D84 Offset: 0x2B11D84 VA: 0x2B11D84
	private void OnTailorEquipCloth(UiTailorEquipClothContext data) { }

	// RVA: 0x2B11E98 Offset: 0x2B11E98 VA: 0x2B11E98
	public void .ctor() { }

	// RVA: 0x2B11F20 Offset: 0x2B11F20 VA: 0x2B11F20
	public void <>iFixBaseProxy_OnUIInit() { }
}
