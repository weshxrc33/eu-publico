// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetTreasureBoxRes : IMessage // TypeDefIndex: 7869
{

	// Fields
	[ProtoMember(1)]
	public List<TreasureBoxShow> boxes; // 0x10
	[ProtoMember(2)]
	public List<CrateDescs> crates; // 0x18

	// Methods

	// RVA: 0x3B9D258 Offset: 0x3B9D258 VA: 0x3B9D258
	public void .ctor() { }

	// RVA: 0x3B9D338 Offset: 0x3B9D338 VA: 0x3B9D338 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
