// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EPChallengesUpdateInfo // TypeDefIndex: 1722
{

	// Fields
	[ProtoMember(1)]
	public uint challenge_id; // 0x10
	[ProtoMember(2)]
	public uint current_value; // 0x14
	[ProtoMember(3)]
	public uint current_value2; // 0x18
	[ProtoMember(4)]
	public uint status; // 0x1C
	[ProtoMember(5)]
	public long update_time; // 0x20

	// Methods

	// RVA: 0x2201EDC Offset: 0x2201EDC VA: 0x2201EDC
	public void .ctor() { }
}
