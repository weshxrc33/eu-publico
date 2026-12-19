// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFreshActivityInfoRes // TypeDefIndex: 8492
{

	// Fields
	[ProtoMember(1)]
	public uint day; // 0x10
	[ProtoMember(2)]
	public List<ActivityInfo> activitys; // 0x18
	[ProtoMember(3)]
	public ulong expire_time; // 0x20

	// Methods

	// RVA: 0x3C99DE4 Offset: 0x3C99DE4 VA: 0x3C99DE4
	public void .ctor() { }
}
