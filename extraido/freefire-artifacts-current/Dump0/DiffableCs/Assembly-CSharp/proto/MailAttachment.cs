// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MailAttachment : IMessage // TypeDefIndex: 6629
{

	// Fields
	[ProtoMember(1)]
	public AwardData rewards; // 0x10
	[ProtoMember(2)]
	public List<ExchangedAward> exchange_awards; // 0x18

	// Methods

	// RVA: 0x398B860 Offset: 0x398B860 VA: 0x398B860
	public void .ctor() { }

	// RVA: 0x398B8EC Offset: 0x398B8EC VA: 0x398B8EC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
