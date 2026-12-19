// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetLoginHistoryRes // TypeDefIndex: 9393
{

	// Fields
	[ProtoMember(1)]
	public List<DeviceInfo> login_history; // 0x10
	[ProtoMember(2)]
	public bool has_unknown_device; // 0x18
	[ProtoMember(3)]
	public bool is_different_device; // 0x19

	// Methods

	// RVA: 0x3CB4028 Offset: 0x3CB4028 VA: 0x3CB4028
	public void .ctor() { }
}
