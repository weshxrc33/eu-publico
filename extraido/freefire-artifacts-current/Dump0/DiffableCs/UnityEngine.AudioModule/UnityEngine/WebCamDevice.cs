// Dll : UnityEngine.AudioModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
public struct WebCamDevice // TypeDefIndex: 44243
{

	// Fields
	[NativeName("name")]
	internal string m_Name; // 0x0
	[NativeName("depthCameraName")]
	internal string m_DepthCameraName; // 0x8
	[NativeName("flags")]
	internal int m_Flags; // 0x10
	[NativeName("kind")]
	internal WebCamKind m_Kind; // 0x14
	[NativeName("resolutions")]
	internal Resolution[] m_Resolutions; // 0x18

	// Properties
	public string name { get; }
	public bool isFrontFacing { get; }
	public bool isAutoFocusPointSupported { get; }

	// Methods

	// RVA: 0x8D389E0 Offset: 0x8D389E0 VA: 0x8D389E0
	public string get_name() { }

	// RVA: 0x8D389F0 Offset: 0x8D389F0 VA: 0x8D389F0
	public bool get_isFrontFacing() { }

	// RVA: 0x8D38A08 Offset: 0x8D38A08 VA: 0x8D38A08
	public bool get_isAutoFocusPointSupported() { }
}
