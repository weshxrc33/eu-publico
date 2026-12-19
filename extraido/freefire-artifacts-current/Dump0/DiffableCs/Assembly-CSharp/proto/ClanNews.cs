// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanNews // TypeDefIndex: 6714
{

	// Fields
	[ProtoMember(1)]
	public EClan.NewsType type; // 0x10
	[ProtoMember(2)]
	public ClanNewsContent content; // 0x18
	[ProtoMember(3)]
	public ulong update_time; // 0x20

	// Methods

	// RVA: 0x3A85BFC Offset: 0x3A85BFC VA: 0x3A85BFC
	public void .ctor() { }
}
