// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomCardRewardDesc // TypeDefIndex: 10520
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint id; // 0x14
	[ProtoMember(3)]
	public List<AwardDesc> awards; // 0x18
	[ProtoMember(4)]
	public List<CustomCardRewardDesc.CardInfo> cards; // 0x20

	// Methods

	// RVA: 0x3FB793C Offset: 0x3FB793C VA: 0x3FB793C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class CardInfo // TypeDefIndex: 10519
{

	// Fields
	[ProtoMember(1)]
	public uint card_id; // 0x10
	[ProtoMember(2)]
	public uint card_num; // 0x14

	// Methods

	// RVA: 0x3FB7A1C Offset: 0x3FB7A1C VA: 0x3FB7A1C
	public void .ctor() { }
}
