// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFourSymbolsSettingRes // TypeDefIndex: 8805
{

	// Fields
	[ProtoMember(1)]
	public FourSymbolsSettingDesc setting; // 0x10
	[ProtoMember(2)]
	public List<FourSymbolsChatDesc> chat_descs; // 0x18
	[ProtoMember(3)]
	public FourSymbolsTreasureMapDesc treasure_map_desc; // 0x20
	[ProtoMember(4)]
	public FourSymbolsSignInDesc sign_in_desc; // 0x28
	[ProtoMember(5)]
	public List<FourSymbolsRoadDesc> road_desc; // 0x30

	// Methods

	// RVA: 0x3CA1F6C Offset: 0x3CA1F6C VA: 0x3CA1F6C
	public void .ctor() { }
}
