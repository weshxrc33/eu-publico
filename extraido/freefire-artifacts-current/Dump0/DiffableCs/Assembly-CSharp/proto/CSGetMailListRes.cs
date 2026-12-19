// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetMailListRes : IMessage // TypeDefIndex: 7940
{

	// Fields
	[ProtoMember(1)]
	public List<MailInfo> mails; // 0x10

	// Methods

	// RVA: 0x3BA1B24 Offset: 0x3BA1B24 VA: 0x3BA1B24
	public void .ctor() { }

	// RVA: 0x3BA1BB0 Offset: 0x3BA1BB0 VA: 0x3BA1BB0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
