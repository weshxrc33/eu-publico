// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPayBundleWindowDescRes // TypeDefIndex: 8363
{

	// Fields
	[ProtoMember(1)]
	public List<PayBundleWindowDesc> pay_bundle_windows; // 0x10
	[ProtoMember(2)]
	public uint next_refresh_time; // 0x18
	[ProtoMember(3)]
	public List<LevelUpPassDesc> level_up_pass; // 0x20

	// Methods

	// RVA: 0x3C95B34 Offset: 0x3C95B34 VA: 0x3C95B34
	public void .ctor() { }
}
