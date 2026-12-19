// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DeviceInfo // TypeDefIndex: 7274
{

	// Fields
	[ProtoMember(1)]
	public long login_at; // 0x10
	[ProtoMember(2)]
	public uint memory; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string device_model; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string cpu_hardware; // 0x28
	[ProtoMember(5)]
	public EDevice.State state; // 0x30

	// Methods

	// RVA: 0x3A8F284 Offset: 0x3A8F284 VA: 0x3A8F284
	public void .ctor() { }
}
