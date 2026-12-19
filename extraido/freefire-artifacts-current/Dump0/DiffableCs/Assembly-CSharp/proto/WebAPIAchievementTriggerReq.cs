// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WebAPIAchievementTriggerReq // TypeDefIndex: 9083
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string lock_region; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string noti_region; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] events; // 0x28
	[ProtoMember(5)]
	public uint resource_liked; // 0x30

	// Methods

	// RVA: 0x3CAB90C Offset: 0x3CAB90C VA: 0x3CAB90C
	public void .ctor() { }
}
