// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[DocumentationSorting]
[Serializable]
public sealed class CinemachineBlenderSettings : ScriptableObject // TypeDefIndex: 1470
{

	// Fields
	[Tooltip("The array containing explicitly defined blends between two Virtual Cameras")]
	public CinemachineBlenderSettings.CustomBlend[] m_CustomBlends; // 0x18
	public const string kBlendFromAnyCameraLabel = "**ANY CAMERA**";

	// Methods

	// RVA: 0x20F4EB8 Offset: 0x20F4EB8 VA: 0x20F4EB8
	public CinemachineBlendDefinition GetBlendForVirtualCameras(string fromCameraName, string toCameraName, CinemachineBlendDefinition defaultBlend) { }

	// RVA: 0x20F5094 Offset: 0x20F5094 VA: 0x20F5094
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DocumentationSorting]
[Serializable]
public class CustomBlend // TypeDefIndex: 1469
{

	// Fields
	[Tooltip("When blending from this camera")]
	public string m_From; // 0x10
	[Tooltip("When blending to this camera")]
	public string m_To; // 0x18
	[Tooltip("Blend curve definition")]
	[CinemachineBlendDefinitionProperty]
	public CinemachineBlendDefinition m_Blend; // 0x20

	// Methods

	// RVA: 0x20F509C Offset: 0x20F509C VA: 0x20F509C
	public void .ctor() { }
}
