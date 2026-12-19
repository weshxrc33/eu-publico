// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ActivityBingoRewardsDesc : IMessage // TypeDefIndex: 10267
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint level; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] activity_ids; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> awards; // 0x20

	// Methods

	// RVA: 0x3DBF0D0 Offset: 0x3DBF0D0 VA: 0x3DBF0D0
	public void .ctor() { }

	// RVA: 0x3DBF15C Offset: 0x3DBF15C VA: 0x3DBF15C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
