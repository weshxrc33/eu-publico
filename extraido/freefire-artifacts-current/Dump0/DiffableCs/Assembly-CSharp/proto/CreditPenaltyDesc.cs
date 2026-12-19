// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditPenaltyDesc : IMessage // TypeDefIndex: 10764
{

	// Fields
	[ProtoMember(1)]
	public uint key; // 0x10
	[ProtoMember(4)]
	[DefaultValue("")]
	public string name; // 0x18
	[ProtoMember(7)]
	public uint punish_type; // 0x20

	// Methods

	// RVA: 0x3FC160C Offset: 0x3FC160C VA: 0x3FC160C
	public void .ctor() { }

	// RVA: 0x3FC1670 Offset: 0x3FC1670 VA: 0x3FC1670 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
