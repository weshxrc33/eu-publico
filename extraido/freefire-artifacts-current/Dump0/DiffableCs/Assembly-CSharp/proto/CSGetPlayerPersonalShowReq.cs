// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPlayerPersonalShowReq // TypeDefIndex: 7523
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public EAccount.CallSignSrc call_sign_src; // 0x18
	[ProtoMember(3)]
	public bool need_gallery_info; // 0x1C
	[ProtoMember(4)]
	public bool need_blacklist; // 0x1D
	[ProtoMember(5)]
	public bool need_spark_info; // 0x1E
	[ProtoMember(6)]
	public bool need_photo_wall_ban; // 0x1F

	// Methods

	// RVA: 0x3A9404C Offset: 0x3A9404C VA: 0x3A9404C
	public void .ctor() { }
}
