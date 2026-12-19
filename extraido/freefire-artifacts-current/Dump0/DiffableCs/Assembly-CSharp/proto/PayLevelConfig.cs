// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PayLevelConfig : IMessage // TypeDefIndex: 7855
{

	// Fields
	[ProtoMember(1)]
	public PayLevelPoolDesc pool; // 0x10
	[ProtoMember(2)]
	public List<PayLevelRewardDesc> rewards; // 0x18

	// Methods

	// RVA: 0x3B9C158 Offset: 0x3B9C158 VA: 0x3B9C158
	public void .ctor() { }

	// RVA: 0x3B9C1E4 Offset: 0x3B9C1E4 VA: 0x3B9C1E4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
