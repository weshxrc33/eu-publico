// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetTrea25BSettingRes // TypeDefIndex: 9910
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public Trea25BSettingDesc setting; // 0x18
	[ProtoMember(3)]
	public List<Trea25BResultDesc> results; // 0x20
	[ProtoMember(4)]
	public List<Trea25BAwardDesc> awards; // 0x28
	[ProtoMember(5)]
	public List<Trea25BMapGridDesc> map_grids; // 0x30

	// Methods

	// RVA: 0x3DB5A40 Offset: 0x3DB5A40 VA: 0x3DB5A40
	public void .ctor() { }
}
