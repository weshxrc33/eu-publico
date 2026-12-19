// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudInventoryView : UIBaseView // TypeDefIndex: 29527
{

	// Fields
	public UIButton BtnClose1; // 0x88
	public UIButton BtnClose; // 0x90
	public UIScrollView ScrollViewRoot; // 0x98
	public UIPanel ScrollViewPanel; // 0xA0
	public Transform ItemListGridTF; // 0xA8
	public UIGrid ItemListGrid; // 0xB0
	public UILabel BagCapacity; // 0xB8
	public UILabel Bagrighttxt; // 0xC0
	public UIButton BtnSort; // 0xC8
	public UILabel EmptyTipLabel; // 0xD0
	public Transform VestSlot; // 0xD8
	public GameObject VestHolderEmptyBG; // 0xE0
	public UIToggle VestToggle; // 0xE8
	public GameObject VestHighlightGO; // 0xF0
	public Transform HelmetSlot; // 0xF8
	public GameObject HelmetHolderEmptyBG; // 0x100
	public UIToggle HelmetToggle; // 0x108
	public GameObject HelmetHighlightGO; // 0x110
	public Transform BagSlot; // 0x118
	public GameObject BagHolderEmptyBG; // 0x120
	public UIToggle BagToggle; // 0x128
	public GameObject BagHighlightGO; // 0x130
	public Transform CamouflageSlot; // 0x138
	public GameObject CamouflageHolderEmptyBG; // 0x140
	public UIToggle CoverToggle; // 0x148
	public GameObject CoverHighlightGO; // 0x150
	public UILabel DescItemName; // 0x158
	public UIScrollView ScrollView; // 0x160
	public UITable TagTable; // 0x168
	public UILabel DescItemInfo; // 0x170
	public GameObject TagDescContainer; // 0x178
	public UILabel TagDesc; // 0x180
	public UISprite TagDescBG; // 0x188
	public Transform Prim1WeaponSlot; // 0x190
	public GameObject P1HolderEmptyBG; // 0x198
	public UIToggle PrimaryWToggle; // 0x1A0
	public GameObject PrimaryWHighlightGO; // 0x1A8
	public Transform MeleeWeaponSlot; // 0x1B0
	public GameObject M1HolderEmptyBG; // 0x1B8
	public GameObject MeleeHighlightGO; // 0x1C0
	public Transform Prim2WeaponSlot; // 0x1C8
	public GameObject P2HolderEmptyBG; // 0x1D0
	public UIToggle SecondaryWToggle; // 0x1D8
	public GameObject SecondaryWHighlightGO; // 0x1E0
	public Transform SecWeaponSlot; // 0x1E8
	public GameObject S1HolderEmptyBG; // 0x1F0
	public UIToggle SideWToggle; // 0x1F8
	public GameObject SideWHighlightGO; // 0x200
	public GameObject Token; // 0x208
	public UISprite TokenIcon; // 0x210
	public UILabel TokenNum; // 0x218
	public Transform PartialTransform; // 0x220
	public UIPanel TrashPanel; // 0x228
	public GameObject TrashGO; // 0x230
	public BoxCollider TrashGOBox; // 0x238
	public GameObject TrashDragHighlight; // 0x240
	public GameObject TrashDragOverHighlight; // 0x248
	public GameObject TrashPartialGO; // 0x250
	public GameObject TrashPartialDragHighlight; // 0x258
	public GameObject TrashPartialDragOverHighlight; // 0x260
	public GameObject TrashHint; // 0x268
	public UIButton BtnCloseMask; // 0x270
	public Transform MultipleMenu; // 0x278
	public UIToggleButton CapactiyMenu; // 0x280
	public UIToggleButton DeviceMenu; // 0x288
	public UIPanel DeviceItemList; // 0x290
	public UITable2 ItemTableList; // 0x298
	public GameObject IceMakerExp; // 0x2A0
	public UILabel CurExp; // 0x2A8
	public UISprite ExpProcess; // 0x2B0
	public GameObject Title; // 0x2B8
	public UILabel PartialNum; // 0x2C0
	public UISprite PartialScrollLine; // 0x2C8
	public GameObject PartialScrollCon; // 0x2D0
	public UIButton DropUselessBtn; // 0x2D8
	public GameObject ParticalLineCon; // 0x2E0
	public UISprite PartialLine; // 0x2E8
	public GameObject UIFXSortGuide; // 0x2F0
	public GameObject UIFXUselessGuide; // 0x2F8
	public GameObject TrashSingleAll; // 0x300
	public GameObject TrashSingleAllDrag; // 0x308
	public GameObject TrashSingleAllDragOver; // 0x310
	public GameObject TrashPartialAll; // 0x318
	public BoxCollider TrashPartialAllBox; // 0x320
	public GameObject TrashPartialAllDrag; // 0x328
	public GameObject TrashPartialAllDragOver; // 0x330
	public GameObject PartialAllScrollCon; // 0x338
	public UILabel PartialAllNum; // 0x340
	public UISprite PartialAllScrollLine; // 0x348
	public GameObject ParticalAllLineCon; // 0x350
	public UISprite PartialAllLine; // 0x358
	public GameObject TrashOld; // 0x360
	public GameObject TrashDragHighlightOld; // 0x368
	public GameObject TrashDragOverHighlightOld; // 0x370
	public GameObject TrashPartialOld; // 0x378
	public GameObject TrashPartialDragHighlightOld; // 0x380
	public GameObject TrashPartialDragOverHighlightOld; // 0x388
	public Transform TeammateItemGivenTrans; // 0x390
	public Transform PartialTransferTrans; // 0x398
	public UIWidget MistakeClickMask; // 0x3A0
	public GameObject DropInfoEffect; // 0x3A8
	public UISprite DropAfterFill; // 0x3B0
	public UISprite DropBeforeFill; // 0x3B8
	public UILabel DropInfoText; // 0x3C0
	public GameObject TrashDragHighlight_Right; // 0x3C8
	public GameObject TrashDragOverHighlight_Right; // 0x3D0
	public UISprite SortSpr; // 0x3D8
	public GameObject NameTipColor; // 0x3E0
	public Transform DeviceSlot; // 0x3E8
	public GameObject DeviceHolderEmptyBG; // 0x3F0
	public UIToggle DeviceToggle; // 0x3F8
	public GameObject DeviceHighlightGO; // 0x400
	public GameObject BgContainer; // 0x408
	public GameObject EighthInfiniteBgContainer; // 0x410
	public UIToggle MeleeToggle; // 0x418
	public GameObject EquipTitle; // 0x420
	public GameObject LeftToggleTrans; // 0x428
	public GameObject EquipmentSection; // 0x430
	public GameObject UpgradeSection; // 0x438
	public Transform UpgradeTrans; // 0x440
	public GameObject NormalContainer; // 0x448
	public GameObject WeaponContainer; // 0x450
	public UILabel ItemType; // 0x458
	public UITable PropertyTable; // 0x460
	public Transform PassiveDeviceSlot; // 0x468
	public GameObject PassiveDeviceHolderEmptyBG; // 0x470
	public UIToggle PassiveDeviceToggle; // 0x478
	public GameObject PassiveDeviceHighlightGO; // 0x480
	public UITable DescTable; // 0x488
	public GameObject TechDevicePowerUp; // 0x490
	public UIWidget TechDevicePowerUpWidget; // 0x498
	public Transform TechDeviceEnergyRoot; // 0x4A0
	public UILabel TechDevicePowerUpDesc; // 0x4A8

	// Methods

	// RVA: 0x51B12D8 Offset: 0x51B12D8 VA: 0x51B12D8 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x51B2F30 Offset: 0x51B2F30 VA: 0x51B2F30
	public void .ctor() { }

	// RVA: 0x51B2F38 Offset: 0x51B2F38 VA: 0x51B2F38
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}
