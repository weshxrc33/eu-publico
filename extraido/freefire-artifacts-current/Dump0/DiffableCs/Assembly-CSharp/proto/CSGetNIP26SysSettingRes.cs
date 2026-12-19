// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNIP26SysSettingRes // TypeDefIndex: 10191
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public NIP26SysSettingDesc setting; // 0x20
	[ProtoMember(4)]
	public List<NIP26SysStarDesc> stars; // 0x28

	// Methods

	// RVA: 0x3DBBC04 Offset: 0x3DBBC04 VA: 0x3DBBC04
	public void .ctor() { }
}
