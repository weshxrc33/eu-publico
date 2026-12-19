// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetHurricaneBCheckPointSettingRes // TypeDefIndex: 9085
{

	// Fields
	[ProtoMember(1)]
	public List<HurricaneBMapShapeDesc> maps_shape; // 0x10
	[ProtoMember(2)]
	public List<HurricaneBEleConfigDesc> maps_config; // 0x18
	[ProtoMember(3)]
	public List<HurricaneBEleRandomDesc> random_descs; // 0x20

	// Methods

	// RVA: 0x3CAB988 Offset: 0x3CAB988 VA: 0x3CAB988
	public void .ctor() { }
}
