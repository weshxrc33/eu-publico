// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SupercarSpeedDesc // TypeDefIndex: 10571
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x14
	[ProtoMember(3)]
	public uint speed; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string icon; // 0x20
	[ProtoMember(5)]
	public uint gopos; // 0x28
	[ProtoMember(6)]
	public uint sub_gopos; // 0x2C

	// Methods

	// RVA: 0x3FB985C Offset: 0x3FB985C VA: 0x3FB985C
	public void .ctor() { }
}
