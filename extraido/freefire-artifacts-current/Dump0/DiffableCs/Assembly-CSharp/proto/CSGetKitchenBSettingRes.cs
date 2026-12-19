// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetKitchenBSettingRes // TypeDefIndex: 9267
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_award; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public KitchenBWishSettingDesc setting; // 0x20
	[ProtoMember(4)]
	public List<KitchenBNPCDesc> npc_descs; // 0x28
	[ProtoMember(5)]
	public List<KitchenBWishWordDesc> word_descs; // 0x30

	// Methods

	// RVA: 0x3CB09D4 Offset: 0x3CB09D4 VA: 0x3CB09D4
	public void .ctor() { }
}
