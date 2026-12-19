// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopHotSearchConfigDesc // TypeDefIndex: 10706
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string language; // 0x10
	[ProtoMember(2)]
	public uint priority; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string hot_search_word; // 0x20
	[ProtoMember(4)]
	public long online_date; // 0x28
	[ProtoMember(5)]
	public long offline_date; // 0x30

	// Methods

	// RVA: 0x3FBE2C8 Offset: 0x3FBE2C8 VA: 0x3FBE2C8
	public void .ctor() { }
}
