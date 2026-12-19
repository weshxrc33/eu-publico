// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopSearchConfigDesc // TypeDefIndex: 10705
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint random_hot_word_count; // 0x18
	[ProtoMember(3)]
	public uint algorithm_hot_word_count; // 0x1C
	[ProtoMember(4)]
	public uint algorithm_hot_word_priority; // 0x20
	[ProtoMember(5)]
	public ulong feature_id; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string default_lang; // 0x30

	// Methods

	// RVA: 0x3FBE254 Offset: 0x3FBE254 VA: 0x3FBE254
	public void .ctor() { }
}
