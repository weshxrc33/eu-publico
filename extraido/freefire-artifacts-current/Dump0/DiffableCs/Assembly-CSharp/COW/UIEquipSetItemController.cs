// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEquipSetItemController : UIBaseController // TypeDefIndex: 20439
{

	// Fields
	private UIEquipSetItemView m_View; // 0xB0
	public int m_Index; // 0xB8
	public Action<int> OnSelect; // 0xC0
	public LinkEquipSetData m_equipSetData; // 0xC8
	public bool m_IsForbid; // 0xD0

	// Methods

	// RVA: 0x3097808 Offset: 0x3097808 VA: 0x3097808
	public static ResourceID GetResourceID() { }

	// RVA: 0x30978B4 Offset: 0x30978B4 VA: 0x30978B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3097B48 Offset: 0x3097B48 VA: 0x3097B48
	public void SetUIData(int index, LinkEquipSetData data) { }

	[IDTag(1)]
	// RVA: 0x3097C84 Offset: 0x3097C84 VA: 0x3097C84
	private void SetEquips(EquipIdCountDataList data, GameObject widget, UILabel nameLabel, UISprite icon, bool bigIcon = false) { }

	// RVA: 0x3097EA8 Offset: 0x3097EA8 VA: 0x3097EA8
	private CHJDJHMPOJG SetEquipWidget(EquipIdCountDataList data, GameObject widget) { }

	[IDTag(0)]
	// RVA: 0x3097FEC Offset: 0x3097FEC VA: 0x3097FEC
	private void SetEquips(CHJDJHMPOJG itemData, UILabel nameLabel, UISprite icon, bool bigIcon) { }

	// RVA: 0x3097D54 Offset: 0x3097D54 VA: 0x3097D54
	private void SetArmor(EquipIdCountDataList data, GameObject widget, UISprite icon) { }

	// RVA: 0x3097AD4 Offset: 0x3097AD4 VA: 0x3097AD4
	public void Highlight(bool highlight) { }

	// RVA: 0x3098124 Offset: 0x3098124 VA: 0x3098124
	private void OnClick() { }

	// RVA: 0x30981A4 Offset: 0x30981A4 VA: 0x30981A4
	public void .ctor() { }

	// RVA: 0x309822C Offset: 0x309822C VA: 0x309822C
	public void <>iFixBaseProxy_OnUIInit() { }
}
