// Dll : Assembly-CSharp.dll
// Namespace: UnityStandardAssets.CrossPlatformInput
public class TiltInput : MonoBehaviour // TypeDefIndex: 1422
{

	// Fields
	public TiltInput.AxisMapping mapping; // 0x20
	public TiltInput.AxisOptions tiltAroundAxis; // 0x28
	public float fullTiltAngle; // 0x2C
	public float centreAngleOffset; // 0x30
	private CrossPlatformInputManager.VirtualAxis m_SteerAxis; // 0x38

	// Methods

	// RVA: 0x1FF7944 Offset: 0x1FF7944 VA: 0x1FF7944
	private void OnEnable() { }

	// RVA: 0x1FF7A84 Offset: 0x1FF7A84 VA: 0x1FF7A84
	private void Update() { }

	// RVA: 0x1FF7E4C Offset: 0x1FF7E4C VA: 0x1FF7E4C
	private void OnDisable() { }

	// RVA: 0x1FF7EDC Offset: 0x1FF7EDC VA: 0x1FF7EDC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AxisOptions // TypeDefIndex: 1419
{

	// Fields
	public int value__; // 0x0
	public const TiltInput.AxisOptions ForwardAxis = 0;
	public const TiltInput.AxisOptions SidewaysAxis = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AxisMapping // TypeDefIndex: 1421
{

	// Fields
	public TiltInput.AxisMapping.MappingType type; // 0x10
	public string axisName; // 0x18

	// Methods

	// RVA: 0x1FF7EEC Offset: 0x1FF7EEC VA: 0x1FF7EEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MappingType // TypeDefIndex: 1420
{

	// Fields
	public int value__; // 0x0
	public const TiltInput.AxisMapping.MappingType NamedAxis = 0;
	public const TiltInput.AxisMapping.MappingType MousePositionX = 1;
	public const TiltInput.AxisMapping.MappingType MousePositionY = 2;
	public const TiltInput.AxisMapping.MappingType MousePositionZ = 3;
}
