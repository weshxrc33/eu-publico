// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AvatarProficiencyInfo // TypeDefIndex: 8102
{

	// Fields
	[ProtoMember(1)]
	public uint avatar_id; // 0x10
	[ProtoMember(2)]
	public uint exp; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] rewarded_levels; // 0x18

	// Methods

	// RVA: 0x3BA6988 Offset: 0x3BA6988 VA: 0x3BA6988
	public void .ctor() { }
}
