// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPGCWorkshopCodeInfoByGameModeReq // TypeDefIndex: 8933
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] game_modes; // 0x10
	[ProtoMember(2)]
	public bool need_basic_info; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string language; // 0x20

	// Methods

	// RVA: 0x3CA5904 Offset: 0x3CA5904 VA: 0x3CA5904
	public void .ctor() { }
}
