// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCChatChannelRepItem // TypeDefIndex: 13947
{

	// Fields
	public const int PROP_ID_CHANNELID = -109000;
	public const int PROP_ID_PLAYERS = -109001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnChannelIDChangeEvent; // 0x18
	public Action<List<object>> OnPlayersChangeEvent; // 0x20
	[CompilerGenerated]
	private string <ChannelID>k__BackingField; // 0x28
	[CompilerGenerated]
	private List<object> <Players>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public string ChannelID { get; set; }
	public List<object> Players { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EB2128 Offset: 0x6EB2128 VA: 0x6EB2128
	public string get_ChannelID() { }

	[CompilerGenerated]
	// RVA: 0x6EB2130 Offset: 0x6EB2130 VA: 0x6EB2130
	private void set_ChannelID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2138 Offset: 0x6EB2138 VA: 0x6EB2138
	public List<object> get_Players() { }

	[CompilerGenerated]
	// RVA: 0x6EB2140 Offset: 0x6EB2140 VA: 0x6EB2140
	private void set_Players(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6EB2148 Offset: 0x6EB2148 VA: 0x6EB2148
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB2150 Offset: 0x6EB2150 VA: 0x6EB2150
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB2158 Offset: 0x6EB2158 VA: 0x6EB2158
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB2314 Offset: 0x6EB2314 VA: 0x6EB2314
	public void OnDestroy() { }

	// RVA: 0x6EB241C Offset: 0x6EB241C VA: 0x6EB241C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
