// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AwardWithExtra : IMessage // TypeDefIndex: 7281
{

	// Fields
	[ProtoMember(1)]
	public AwardDesc award; // 0x10
	[ProtoMember(2)]
	public AwardExtraConfig extra; // 0x18

	// Methods

	// RVA: 0x3A8F688 Offset: 0x3A8F688 VA: 0x3A8F688
	public void .ctor() { }

	// RVA: 0x3A8F690 Offset: 0x3A8F690 VA: 0x3A8F690 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
