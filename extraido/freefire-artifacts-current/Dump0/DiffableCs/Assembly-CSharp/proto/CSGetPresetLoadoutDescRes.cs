// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPresetLoadoutDescRes // TypeDefIndex: 8080
{

	// Fields
	[ProtoMember(1)]
	public List<LoadoutRecommendTabDesc> tab_desc_list; // 0x10
	[ProtoMember(2)]
	public List<LoadoutRecommendEntryDesc> entry_desc_list; // 0x18
	[ProtoMember(3)]
	public LoadoutBuildSettingDesc settings; // 0x20

	// Methods

	// RVA: 0x3BA6468 Offset: 0x3BA6468 VA: 0x3BA6468
	public void .ctor() { }
}
