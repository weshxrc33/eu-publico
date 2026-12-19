// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBattleTagRes // TypeDefIndex: 8745
{

	// Fields
	[ProtoMember(1)]
	public List<BattleTagCount> battle_tag_counts; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] show_tag_ids; // 0x18

	// Methods

	// RVA: 0x3CA0EA0 Offset: 0x3CA0EA0 VA: 0x3CA0EA0
	public void .ctor() { }
}
