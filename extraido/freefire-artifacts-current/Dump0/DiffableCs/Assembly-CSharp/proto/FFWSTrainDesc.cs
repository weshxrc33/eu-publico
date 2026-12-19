// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFWSTrainDesc // TypeDefIndex: 10634
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint token_num; // 0x14
	[ProtoMember(3)]
	public uint experience; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] token_required; // 0x20
	[ProtoMember(5)]
	public uint train_limit; // 0x28
	[ProtoMember(6)]
	public uint match_limit; // 0x2C
	[ProtoMember(7)]
	public uint policy_parameter; // 0x30
	[ProtoMember(8)]
	public uint sword_parameter; // 0x34

	// Methods

	// RVA: 0x3FBBA20 Offset: 0x3FBBA20 VA: 0x3FBBA20
	public void .ctor() { }
}
