// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponFinalShotItem // TypeDefIndex: 7320
{

	// Fields
	[ProtoMember(2)]
	public uint pre_final_shot_id; // 0x10
	[ProtoMember(3)]
	public uint cur_final_shot_id; // 0x14
	[ProtoMember(4, IsPacked = true)]
	public uint[] random_final_shot_ids; // 0x18

	// Methods

	// RVA: 0x3A906AC Offset: 0x3A906AC VA: 0x3A906AC
	public void .ctor() { }
}
