// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountNews : IMessage // TypeDefIndex: 6653
{

	// Fields
	[ProtoMember(1)]
	public EAccount.NewsType type; // 0x10
	[ProtoMember(2)]
	public AccountNewsContent content; // 0x18
	[ProtoMember(3)]
	public long update_time; // 0x20

	// Methods

	// RVA: 0x3A83890 Offset: 0x3A83890 VA: 0x3A83890
	public void .ctor() { }

	// RVA: 0x3A83898 Offset: 0x3A83898 VA: 0x3A83898 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
