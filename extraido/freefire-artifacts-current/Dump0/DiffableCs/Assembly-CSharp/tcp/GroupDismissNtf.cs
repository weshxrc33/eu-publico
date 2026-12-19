// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupDismissNtf : IMessage // TypeDefIndex: 1818
{

	// Fields
	[ProtoMember(1)]
	public ulong leaver_id; // 0x10
	[ProtoMember(2)]
	public ulong group_id; // 0x18
	[ProtoMember(3)]
	public EGroup.LeaveReason reason; // 0x20

	// Methods

	// RVA: 0x22043AC Offset: 0x22043AC VA: 0x22043AC
	public void .ctor() { }

	// RVA: 0x22043B4 Offset: 0x22043B4 VA: 0x22043B4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
