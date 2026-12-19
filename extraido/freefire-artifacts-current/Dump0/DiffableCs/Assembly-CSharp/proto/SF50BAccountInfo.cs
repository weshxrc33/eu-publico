// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SF50BAccountInfo // TypeDefIndex: 9703
{

	// Fields
	[ProtoMember(1)]
	public List<SF50BCareerInfo> infos; // 0x10
	[ProtoMember(2)]
	public List<SF50BCareerData> datas; // 0x18
	[ProtoMember(3)]
	public List<SF50BActivityInfo> activity_infos; // 0x20

	// Methods

	// RVA: 0x3DB1B08 Offset: 0x3DB1B08 VA: 0x3DB1B08
	public void .ctor() { }
}
