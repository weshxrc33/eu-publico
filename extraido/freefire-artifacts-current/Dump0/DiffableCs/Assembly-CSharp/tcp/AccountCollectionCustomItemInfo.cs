// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AccountCollectionCustomItemInfo : IMessage // TypeDefIndex: 2298
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string custom_info; // 0x18

	// Methods

	// RVA: 0x220EF14 Offset: 0x220EF14 VA: 0x220EF14
	public void .ctor() { }

	// RVA: 0x220EF78 Offset: 0x220EF78 VA: 0x220EF78 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
