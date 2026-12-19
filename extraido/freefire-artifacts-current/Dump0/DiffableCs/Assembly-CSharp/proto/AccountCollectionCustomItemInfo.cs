// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountCollectionCustomItemInfo : IMessage // TypeDefIndex: 7437
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string custom_info; // 0x18

	// Methods

	// RVA: 0x3A92FAC Offset: 0x3A92FAC VA: 0x3A92FAC
	public void .ctor() { }

	// RVA: 0x3A93010 Offset: 0x3A93010 VA: 0x3A93010 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
