// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISeasonYearPopMenuItemController : UIBaseController // TypeDefIndex: 19010
{

	// Fields
	private UISeasonYearPopMenuItemView m_View; // 0xB0
	private UIModelSeasonYear m_ModelSeasonYear; // 0xB8
	private PopMenuData m_Data; // 0xC0
	private uint m_SeasonYearId; // 0xC8
	private bool m_AllowCSTag; // 0xCC
	private const string SelectedLabelColor = "#272a2b";
	private const string NormalLabelColor = "#bababa";

	// Methods

	// RVA: 0x29D3C60 Offset: 0x29D3C60 VA: 0x29D3C60
	public static ResourceID GetResourceID() { }

	// RVA: 0x29D356C Offset: 0x29D356C VA: 0x29D356C
	public void SetItemData(PopMenuData data, bool allowCSTag) { }

	// RVA: 0x29D3720 Offset: 0x29D3720 VA: 0x29D3720
	public void SetDragDisable() { }

	// RVA: 0x29D3D14 Offset: 0x29D3D14 VA: 0x29D3D14
	public void SetHighLight(bool highLight) { }

	// RVA: 0x29D242C Offset: 0x29D242C VA: 0x29D242C
	public void RefreshGiftIcon() { }

	// RVA: 0x29D2660 Offset: 0x29D2660 VA: 0x29D2660
	public void RefreshCSTag() { }

	// RVA: 0x29D3E4C Offset: 0x29D3E4C VA: 0x29D3E4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29D40D8 Offset: 0x29D40D8 VA: 0x29D40D8
	private void OnItemBtnClick() { }

	// RVA: 0x29D42CC Offset: 0x29D42CC VA: 0x29D42CC
	public void .ctor() { }

	// RVA: 0x29D4354 Offset: 0x29D4354 VA: 0x29D4354
	public void <>iFixBaseProxy_OnUIInit() { }
}
