// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileWishListItemController : UIEasyListItemController // TypeDefIndex: 24070
{

	// Fields
	private UIProfileWishListItemView m_View; // 0xC8
	private UIStandardItemMAXBController m_StandardItemCtrl; // 0xD0
	private Vector3 m_NewestLabelPosition; // 0xD8
	private Vector3 m_CanObtainLabelPosition; // 0xE4
	private WishListItem m_Data; // 0xF0
	private int m_Index; // 0xF8
	private UIModelGift m_modelGift; // 0x100
	private UIProfileWishListController m_parent; // 0x108
	private UIModelWishList m_modelWishList; // 0x110

	// Properties
	private UIProfileWishListController ParentCtrl { get; }

	// Methods

	// RVA: 0x4269A08 Offset: 0x4269A08 VA: 0x4269A08
	private UIProfileWishListController get_ParentCtrl() { }

	// RVA: 0x4269BA8 Offset: 0x4269BA8 VA: 0x4269BA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4269F50 Offset: 0x4269F50 VA: 0x4269F50
	public static ResourceID GetResourceID() { }

	// RVA: 0x4269FFC Offset: 0x4269FFC VA: 0x4269FFC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x426A704 Offset: 0x426A704 VA: 0x426A704
	public void RefreshTopRightLabelGroup() { }

	// RVA: 0x426A648 Offset: 0x426A648 VA: 0x426A648
	public void RefreshGiftIcon() { }

	// RVA: 0x426AA6C Offset: 0x426AA6C VA: 0x426AA6C
	public bool CanGiftIconShow() { }

	// RVA: 0x426ABB8 Offset: 0x426ABB8 VA: 0x426ABB8 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x426ACBC Offset: 0x426ACBC VA: 0x426ACBC Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x426AD34 Offset: 0x426AD34 VA: 0x426AD34
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x426AD3C Offset: 0x426AD3C VA: 0x426AD3C
	private void <RefreshTopRightLabelGroup>b__14_0() { }

	// RVA: 0x426AD40 Offset: 0x426AD40 VA: 0x426AD40
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x426AD48 Offset: 0x426AD48 VA: 0x426AD48
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x426AD50 Offset: 0x426AD50 VA: 0x426AD50
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
