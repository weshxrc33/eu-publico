// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPlayersNearbyReq // TypeDefIndex: 8151
{

	// Fields
	[ProtoMember(1)]
	public Coordinate coor; // 0x10
	[ProtoMember(2)]
	public double distance; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string ip_address; // 0x20
	[ProtoMember(4)]
	public ESocial.Gender gender; // 0x28

	// Methods

	// RVA: 0x3BA7968 Offset: 0x3BA7968 VA: 0x3BA7968
	public void .ctor() { }
}
