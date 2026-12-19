// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetRecommandedFriendsByCdtReq // TypeDefIndex: 8125
{

	// Fields
	[ProtoMember(1)]
	public ESocial.Language language; // 0x10
	[ProtoMember(2)]
	public ESocial.Gender gender; // 0x14
	[ProtoMember(3)]
	public ESocial.TimeActive time_active; // 0x18
	[ProtoMember(4)]
	public ESocial.ModePrefer mode_prefer; // 0x1C
	[ProtoMember(5)]
	public uint rank; // 0x20

	// Methods

	// RVA: 0x3BA735C Offset: 0x3BA735C VA: 0x3BA735C
	public void .ctor() { }
}
