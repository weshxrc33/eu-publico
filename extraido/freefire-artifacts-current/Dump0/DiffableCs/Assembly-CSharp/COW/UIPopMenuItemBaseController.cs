// Dll : Assembly-CSharp.dll
// Namespace: COW
[Obsolete("Not use Again,Use PopMenuSmall/PopMenuBig Instead")]
[AddComponentMenu("")]
public class UIPopMenuItemBaseController : UIBaseController // TypeDefIndex: 22983
{

	// Fields
	public uint ItemIdex; // 0xAC

	// Methods

	[IDTag(0)]
	// RVA: 0x3D5F018 Offset: 0x3D5F018 VA: 0x3D5F018 Slot: 56
	public virtual void SetItemData(PopMenuData data) { }

	[IDTag(1)]
	// RVA: 0x3D5F07C Offset: 0x3D5F07C VA: 0x3D5F07C Slot: 57
	public virtual void SetItemData(PopMenuData data, int CellWidth, int CellHeight) { }

	[IDTag(2)]
	// RVA: 0x3D5F0FC Offset: 0x3D5F0FC VA: 0x3D5F0FC Slot: 58
	public virtual void SetItemData(PopMenuData data, int CellWidth, int CellHeight, float itemLocalPositionX, NGUIText.Alignment labelAlignment, UIWidget.Pivot labelPivot) { }

	// RVA: 0x3D5F1AC Offset: 0x3D5F1AC VA: 0x3D5F1AC
	public void .ctor() { }
}
