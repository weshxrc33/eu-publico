// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLogoutAllDevicesReq // TypeDefIndex: 8312
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string login_token; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string device_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string device_model; // 0x20

	// Methods

	// RVA: 0x3C938B4 Offset: 0x3C938B4 VA: 0x3C938B4
	public void .ctor() { }
}
