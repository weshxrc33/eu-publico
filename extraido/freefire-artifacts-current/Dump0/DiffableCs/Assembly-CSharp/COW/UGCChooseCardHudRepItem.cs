// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCChooseCardHudRepItem // TypeDefIndex: 13950
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1040000;
	public const int PROP_ID_LOCSWITCH = -1040001;
	public const int PROP_ID_COUNTDOWNKEY = -1040002;
	public const int PROP_ID_COUNTDOWNTIMES = -1040003;
	public const int PROP_ID_DESCRIPTIONKEY = -1040004;
	public const int PROP_ID_DESCRIPTIONPARAMS = -1040005;
	public const int PROP_ID_ITEMBGSPRITES = -1040006;
	public const int PROP_ID_ITEMBGCOLORS = -1040007;
	public const int PROP_ID_ITEMICONSPRITES = -1040008;
	public const int PROP_ID_ITEMNAMES = -1040009;
	public const int PROP_ID_ITEMDESCS = -1040010;
	public const int PROP_ID_SELECTITEMINDEX = -1040011;
	public const int PROP_ID_BUTTONNAMES = -1040012;
	public const int PROP_ID_BUTTONCOLORS = -1040013;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnLocSwitchChangeEvent; // 0x20
	public Action<string> OnCountDownKeyChangeEvent; // 0x28
	public Action<int> OnCountDownTimeSChangeEvent; // 0x30
	public Action<string> OnDescriptionKeyChangeEvent; // 0x38
	public Action<List<object>> OnDescriptionParamsChangeEvent; // 0x40
	public Action<List<object>> OnItemBGSpritesChangeEvent; // 0x48
	public Action<List<object>> OnItemBGColorsChangeEvent; // 0x50
	public Action<List<object>> OnItemIconSpritesChangeEvent; // 0x58
	public Action<List<object>> OnItemNamesChangeEvent; // 0x60
	public Action<List<object>> OnItemDescsChangeEvent; // 0x68
	public Action<int> OnSelectItemIndexChangeEvent; // 0x70
	public Action<List<object>> OnButtonNamesChangeEvent; // 0x78
	public Action<List<object>> OnButtonColorsChangeEvent; // 0x80
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x88
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x89
	[CompilerGenerated]
	private string <CountDownKey>k__BackingField; // 0x90
	[CompilerGenerated]
	private int <CountDownTimeS>k__BackingField; // 0x98
	[CompilerGenerated]
	private string <DescriptionKey>k__BackingField; // 0xA0
	[CompilerGenerated]
	private List<object> <DescriptionParams>k__BackingField; // 0xA8
	[CompilerGenerated]
	private List<object> <ItemBGSprites>k__BackingField; // 0xB0
	[CompilerGenerated]
	private List<object> <ItemBGColors>k__BackingField; // 0xB8
	[CompilerGenerated]
	private List<object> <ItemIconSprites>k__BackingField; // 0xC0
	[CompilerGenerated]
	private List<object> <ItemNames>k__BackingField; // 0xC8
	[CompilerGenerated]
	private List<object> <ItemDescs>k__BackingField; // 0xD0
	[CompilerGenerated]
	private int <SelectItemIndex>k__BackingField; // 0xD8
	[CompilerGenerated]
	private List<object> <ButtonNames>k__BackingField; // 0xE0
	[CompilerGenerated]
	private List<object> <ButtonColors>k__BackingField; // 0xE8
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xF0

	// Properties
	public bool OpenState { get; set; }
	public bool LocSwitch { get; set; }
	public string CountDownKey { get; set; }
	public int CountDownTimeS { get; set; }
	public string DescriptionKey { get; set; }
	public List<object> DescriptionParams { get; set; }
	public List<object> ItemBGSprites { get; set; }
	public List<object> ItemBGColors { get; set; }
	public List<object> ItemIconSprites { get; set; }
	public List<object> ItemNames { get; set; }
	public List<object> ItemDescs { get; set; }
	public int SelectItemIndex { get; set; }
	public List<object> ButtonNames { get; set; }
	public List<object> ButtonColors { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EB2D30 Offset: 0x6EB2D30 VA: 0x6EB2D30
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x6EB2D38 Offset: 0x6EB2D38 VA: 0x6EB2D38
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2D40 Offset: 0x6EB2D40 VA: 0x6EB2D40
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x6EB2D48 Offset: 0x6EB2D48 VA: 0x6EB2D48
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2D50 Offset: 0x6EB2D50 VA: 0x6EB2D50
	public string get_CountDownKey() { }

	[CompilerGenerated]
	// RVA: 0x6EB2D58 Offset: 0x6EB2D58 VA: 0x6EB2D58
	private void set_CountDownKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2D60 Offset: 0x6EB2D60 VA: 0x6EB2D60
	public int get_CountDownTimeS() { }

	[CompilerGenerated]
	// RVA: 0x6EB2D68 Offset: 0x6EB2D68 VA: 0x6EB2D68
	private void set_CountDownTimeS(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2D70 Offset: 0x6EB2D70 VA: 0x6EB2D70
	public string get_DescriptionKey() { }

	[CompilerGenerated]
	// RVA: 0x6EB2D78 Offset: 0x6EB2D78 VA: 0x6EB2D78
	private void set_DescriptionKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2D80 Offset: 0x6EB2D80 VA: 0x6EB2D80
	public List<object> get_DescriptionParams() { }

	[CompilerGenerated]
	// RVA: 0x6EB2D88 Offset: 0x6EB2D88 VA: 0x6EB2D88
	private void set_DescriptionParams(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2D90 Offset: 0x6EB2D90 VA: 0x6EB2D90
	public List<object> get_ItemBGSprites() { }

	[CompilerGenerated]
	// RVA: 0x6EB2D98 Offset: 0x6EB2D98 VA: 0x6EB2D98
	private void set_ItemBGSprites(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2DA0 Offset: 0x6EB2DA0 VA: 0x6EB2DA0
	public List<object> get_ItemBGColors() { }

	[CompilerGenerated]
	// RVA: 0x6EB2DA8 Offset: 0x6EB2DA8 VA: 0x6EB2DA8
	private void set_ItemBGColors(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2DB0 Offset: 0x6EB2DB0 VA: 0x6EB2DB0
	public List<object> get_ItemIconSprites() { }

	[CompilerGenerated]
	// RVA: 0x6EB2DB8 Offset: 0x6EB2DB8 VA: 0x6EB2DB8
	private void set_ItemIconSprites(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2DC0 Offset: 0x6EB2DC0 VA: 0x6EB2DC0
	public List<object> get_ItemNames() { }

	[CompilerGenerated]
	// RVA: 0x6EB2DC8 Offset: 0x6EB2DC8 VA: 0x6EB2DC8
	private void set_ItemNames(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2DD0 Offset: 0x6EB2DD0 VA: 0x6EB2DD0
	public List<object> get_ItemDescs() { }

	[CompilerGenerated]
	// RVA: 0x6EB2DD8 Offset: 0x6EB2DD8 VA: 0x6EB2DD8
	private void set_ItemDescs(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2DE0 Offset: 0x6EB2DE0 VA: 0x6EB2DE0
	public int get_SelectItemIndex() { }

	[CompilerGenerated]
	// RVA: 0x6EB2DE8 Offset: 0x6EB2DE8 VA: 0x6EB2DE8
	private void set_SelectItemIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2DF0 Offset: 0x6EB2DF0 VA: 0x6EB2DF0
	public List<object> get_ButtonNames() { }

	[CompilerGenerated]
	// RVA: 0x6EB2DF8 Offset: 0x6EB2DF8 VA: 0x6EB2DF8
	private void set_ButtonNames(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2E00 Offset: 0x6EB2E00 VA: 0x6EB2E00
	public List<object> get_ButtonColors() { }

	[CompilerGenerated]
	// RVA: 0x6EB2E08 Offset: 0x6EB2E08 VA: 0x6EB2E08
	private void set_ButtonColors(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2E10 Offset: 0x6EB2E10 VA: 0x6EB2E10
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB2E18 Offset: 0x6EB2E18 VA: 0x6EB2E18
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB2E20 Offset: 0x6EB2E20 VA: 0x6EB2E20
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB320C Offset: 0x6EB320C VA: 0x6EB320C
	public void OnDestroy() { }

	// RVA: 0x6EB33D4 Offset: 0x6EB33D4 VA: 0x6EB33D4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
