// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSUploadCoordinateReq // TypeDefIndex: 10045
{

	// Fields
	[ProtoMember(1)]
	public Coordinate coor; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string ip_address; // 0x18
	[ProtoMember(3)]
	public ELbs.HideDistance hide_distance; // 0x20
	[ProtoMember(4)]
	public byte[] sdk_data; // 0x28

	// Methods

	// RVA: 0x3DB9AD0 Offset: 0x3DB9AD0 VA: 0x3DB9AD0
	public void .ctor() { }
}
