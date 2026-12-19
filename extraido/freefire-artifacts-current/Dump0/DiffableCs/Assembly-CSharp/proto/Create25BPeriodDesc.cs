// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Create25BPeriodDesc // TypeDefIndex: 10945
{

	// Fields
	[ProtoMember(1)]
	public uint period; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] building_ids; // 0x18
	[ProtoMember(3)]
	public List<string> formulas; // 0x20
	[ProtoMember(4)]
	public long start_time; // 0x28
	[ProtoMember(5)]
	public long end_time; // 0x30
	[ProtoMember(6)]
	public uint true_building; // 0x38

	// Methods

	// RVA: 0x40ACEDC Offset: 0x40ACEDC VA: 0x40ACEDC
	public void .ctor() { }
}
