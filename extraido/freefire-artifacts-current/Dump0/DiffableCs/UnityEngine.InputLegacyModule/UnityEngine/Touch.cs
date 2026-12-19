// Dll : UnityEngine.InputLegacyModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Input/InputBindings.h")]
public struct Touch // TypeDefIndex: 44379
{

	// Fields
	private int m_FingerId; // 0x0
	private Vector2 m_Position; // 0x4
	private Vector2 m_RawPosition; // 0xC
	private Vector2 m_PositionDelta; // 0x14
	private float m_TimeDelta; // 0x1C
	private int m_TapCount; // 0x20
	private TouchPhase m_Phase; // 0x24
	private TouchType m_Type; // 0x28
	private float m_Pressure; // 0x2C
	private float m_maximumPossiblePressure; // 0x30
	private float m_Radius; // 0x34
	private float m_RadiusVariance; // 0x38
	private float m_AltitudeAngle; // 0x3C
	private float m_AzimuthAngle; // 0x40

	// Properties
	public int fingerId { get; }
	public Vector2 position { get; }
	public Vector2 deltaPosition { get; }
	public float deltaTime { get; }
	public int tapCount { get; }
	public TouchPhase phase { get; }

	// Methods

	// RVA: 0x8DE859C Offset: 0x8DE859C VA: 0x8DE859C
	public int get_fingerId() { }

	// RVA: 0x8DE85AC Offset: 0x8DE85AC VA: 0x8DE85AC
	public Vector2 get_position() { }

	// RVA: 0x8DE85BC Offset: 0x8DE85BC VA: 0x8DE85BC
	public Vector2 get_deltaPosition() { }

	// RVA: 0x8DE85CC Offset: 0x8DE85CC VA: 0x8DE85CC
	public float get_deltaTime() { }

	// RVA: 0x8DE85DC Offset: 0x8DE85DC VA: 0x8DE85DC
	public int get_tapCount() { }

	// RVA: 0x8DE85EC Offset: 0x8DE85EC VA: 0x8DE85EC
	public TouchPhase get_phase() { }
}
