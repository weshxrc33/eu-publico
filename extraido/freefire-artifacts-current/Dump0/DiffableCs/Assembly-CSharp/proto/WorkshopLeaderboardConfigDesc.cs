// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopLeaderboardConfigDesc // TypeDefIndex: 10715
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint pool_type; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string name; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string desc; // 0x20
	[ProtoMember(5)]
	public uint weight; // 0x28

	// Methods

	// RVA: 0x3FBE5A8 Offset: 0x3FBE5A8 VA: 0x3FBE5A8
	public void .ctor() { }
}
