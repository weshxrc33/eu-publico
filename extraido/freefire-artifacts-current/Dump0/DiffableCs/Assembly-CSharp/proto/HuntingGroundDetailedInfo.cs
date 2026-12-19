// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HuntingGroundDetailedInfo // TypeDefIndex: 7219
{

	// Fields
	[ProtoMember(1)]
	public uint unlocked_difficulty; // 0x10
	[ProtoMember(2)]
	public List<HuntingGroundRecords> records; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] unlocked_difficulties; // 0x20

	// Methods

	// RVA: 0x3A8E274 Offset: 0x3A8E274 VA: 0x3A8E274
	public void .ctor() { }
}
