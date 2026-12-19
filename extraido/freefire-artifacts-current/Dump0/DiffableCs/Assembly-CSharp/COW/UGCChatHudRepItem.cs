// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCChatHudRepItem // TypeDefIndex: 13948
{

	// Fields
	public const int PROP_ID_CUSTOMSTICKERTABLIST = -516000;
	public const int PROP_ID_CUSTOMFASTMESSAGELIST = -516001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<List<object>> OnCustomStickerTabListChangeEvent; // 0x18
	public Action<List<object>> OnCustomFastMessageListChangeEvent; // 0x20
	[CompilerGenerated]
	private List<object> <CustomStickerTabList>k__BackingField; // 0x28
	[CompilerGenerated]
	private List<object> <CustomFastMessageList>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public List<object> CustomStickerTabList { get; set; }
	public List<object> CustomFastMessageList { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EB256C Offset: 0x6EB256C VA: 0x6EB256C
	public List<object> get_CustomStickerTabList() { }

	[CompilerGenerated]
	// RVA: 0x6EB2574 Offset: 0x6EB2574 VA: 0x6EB2574
	private void set_CustomStickerTabList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6EB257C Offset: 0x6EB257C VA: 0x6EB257C
	public List<object> get_CustomFastMessageList() { }

	[CompilerGenerated]
	// RVA: 0x6EB2584 Offset: 0x6EB2584 VA: 0x6EB2584
	private void set_CustomFastMessageList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6EB258C Offset: 0x6EB258C VA: 0x6EB258C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB2594 Offset: 0x6EB2594 VA: 0x6EB2594
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB259C Offset: 0x6EB259C VA: 0x6EB259C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB2758 Offset: 0x6EB2758 VA: 0x6EB2758
	public void OnDestroy() { }

	// RVA: 0x6EB2860 Offset: 0x6EB2860 VA: 0x6EB2860
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
