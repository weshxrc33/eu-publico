// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class HuntingGroundLikePVEInfo : IMessage // TypeDefIndex: 2355
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] unlocked_difficulties; // 0x18
	[ProtoMember(3)]
	public List<HuntingGroundLikePVERecords> records; // 0x20

	// Methods

	// RVA: 0x23123CC Offset: 0x23123CC VA: 0x23123CC
	public void .ctor() { }

	// RVA: 0x2312458 Offset: 0x2312458 VA: 0x2312458 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
