// Dll : Assembly-CSharp.dll
// Namespace: COW
[Obsolete("Not use Again,Use PopMenuItemSmall/PopMenuItemBig Instead")]
[AddComponentMenu("")]
public class UIMultiPopMenuItemController : UIPopMenuItemBaseController // TypeDefIndex: 22775
{

	// Fields
	private UIMultiPopMenuItemView m_View; // 0xB0
	private PopMenuData m_Data; // 0xB8
	private MultiPopMenuItemVO m_VO; // 0xC0

	// Methods

	// RVA: 0x3C533F8 Offset: 0x3C533F8 VA: 0x3C533F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C534A4 Offset: 0x3C534A4 VA: 0x3C534A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C536D8 Offset: 0x3C536D8 VA: 0x3C536D8 Slot: 57
	public override void SetItemData(PopMenuData data, int CellWidth, int CellHeight) { }

	// RVA: 0x3C539D4 Offset: 0x3C539D4 VA: 0x3C539D4
	public void SetDisableState(bool CanSelect) { }

	// RVA: 0x3C5388C Offset: 0x3C5388C VA: 0x3C5388C
	public void SetSelectedState(bool selected) { }

	// RVA: 0x3C53AB0 Offset: 0x3C53AB0 VA: 0x3C53AB0
	private void OnPopMenuItemClick() { }

	// RVA: 0x3C53D28 Offset: 0x3C53D28 VA: 0x3C53D28
	public void .ctor() { }

	// RVA: 0x3C53D30 Offset: 0x3C53D30 VA: 0x3C53D30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C53D38 Offset: 0x3C53D38 VA: 0x3C53D38
	public void <>iFixBaseProxy_SetItemData(PopMenuData P0, int P1, int P2) { }
}
