// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGachaDescRes : IMessage // TypeDefIndex: 8210
{

	// Fields
	[ProtoMember(1)]
	public List<GachaDesc> gacha_desc_list; // 0x10
	[ProtoMember(2)]
	public List<ChestLuckyRemindConfigDesc> lucky_remind_configs; // 0x18

	// Methods

	// RVA: 0x3BAAE34 Offset: 0x3BAAE34 VA: 0x3BAAE34
	public void .ctor() { }

	// RVA: 0x3BAAF14 Offset: 0x3BAAF14 VA: 0x3BAAF14 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
