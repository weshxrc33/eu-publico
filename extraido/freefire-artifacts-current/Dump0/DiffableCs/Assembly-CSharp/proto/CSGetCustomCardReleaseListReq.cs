// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCustomCardReleaseListReq // TypeDefIndex: 9300
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public List<CustomCardFriendInfo> friends; // 0x18

	// Methods

	// RVA: 0x3CB12AC Offset: 0x3CB12AC VA: 0x3CB12AC
	public void .ctor() { }
}
