// Dll : Assembly-CSharp.dll
// Namespace: 
[RequireComponent]
public class CameraReflection : MonoBehaviour // TypeDefIndex: 746
{

	// Fields
	public const int DISTRICT_COUNT = 3;
	public CameraClearFlags clearFlag; // 0x20
	public Color backgroundColor; // 0x24
	public CameraReflection.SizeEnum sizeType; // 0x34

	// Methods

	// RVA: 0x6FACFF4 Offset: 0x6FACFF4 VA: 0x6FACFF4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SizeEnum // TypeDefIndex: 744
{

	// Fields
	public int value__; // 0x0
	public const CameraReflection.SizeEnum Sixteenth = 64;
	public const CameraReflection.SizeEnum Eighth = 128;
	public const CameraReflection.SizeEnum Quarter = 256;
	public const CameraReflection.SizeEnum Half = 512;
	public const CameraReflection.SizeEnum One = 1024;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ReflectDistrict // TypeDefIndex: 745
{

	// Fields
	public int value__; // 0x0
	public const CameraReflection.ReflectDistrict Sea = 0;
	public const CameraReflection.ReflectDistrict Dam = 1;
	public const CameraReflection.ReflectDistrict UnderDam = 2;
}
