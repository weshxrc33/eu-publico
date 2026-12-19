// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LuckySpinStatus // TypeDefIndex: 8211
{

	// Fields
	[ProtoMember(1)]
	public ELottery.Type type; // 0x10
	[ProtoMember(2)]
	public ELottery.LuckySpinType lucky_spin_type; // 0x14
	[ProtoMember(3)]
	public uint lucky_spin_unique_id; // 0x18
	[ProtoMember(4)]
	public uint lucky_spin_sub_id; // 0x1C

	// Methods

	// RVA: 0x3BAB264 Offset: 0x3BAB264 VA: 0x3BAB264
	public void .ctor() { }
}
