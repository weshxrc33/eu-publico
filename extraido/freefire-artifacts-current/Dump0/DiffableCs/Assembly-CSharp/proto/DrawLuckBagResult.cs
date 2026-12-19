// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DrawLuckBagResult // TypeDefIndex: 7993
{

	// Fields
	[ProtoMember(1)]
	public ulong bag_id; // 0x10
	[ProtoMember(2)]
	public AwardData award_datas; // 0x18
	[ProtoMember(3)]
	public bool is_super_reward; // 0x20

	// Methods

	// RVA: 0x3BA2F3C Offset: 0x3BA2F3C VA: 0x3BA2F3C
	public void .ctor() { }
}
