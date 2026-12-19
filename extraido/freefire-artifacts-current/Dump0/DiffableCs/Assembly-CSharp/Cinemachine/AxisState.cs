// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[DocumentationSorting]
[Serializable]
public struct AxisState // TypeDefIndex: 1460
{

	// Fields
	[Tooltip("The current value of the axis.")]
	[NoSaveDuringPlay]
	public float Value; // 0x0
	[Tooltip("The maximum speed of this axis in units/second")]
	public float m_MaxSpeed; // 0x4
	[Tooltip("The amount of time in seconds it takes to accelerate to MaxSpeed with the supplied Axis at its maximum value")]
	public float m_AccelTime; // 0x8
	[Tooltip("The amount of time in seconds it takes to decelerate the axis to zero if the supplied axis is in a neutral position")]
	public float m_DecelTime; // 0xC
	[FormerlySerializedAs("m_AxisName")]
	[Tooltip("The name of this axis as specified in Unity Input manager. Setting to an empty string will disable the automatic updating of this axis")]
	public string m_InputAxisName; // 0x10
	[Tooltip("The value of the input axis.  A value of 0 means no input.  You can drive this directly from a custom input system, or you can set the Axis Name and have the value driven by the internal Input Manager")]
	[NoSaveDuringPlay]
	public float m_InputAxisValue; // 0x18
	[FormerlySerializedAs("m_InvertAxis")]
	[Tooltip("If checked, then the raw value of the input axis will be inverted before it is used")]
	public bool m_InvertInput; // 0x1C
	[Tooltip("The minimum value for the axis")]
	public float m_MinValue; // 0x20
	[Tooltip("The maximum value for the axis")]
	public float m_MaxValue; // 0x24
	[Tooltip("If checked, then the axis will wrap around at the min/max values, forming a loop")]
	public bool m_Wrap; // 0x28
	[Tooltip("Automatic recentering to at-rest position")]
	public AxisState.Recentering m_Recentering; // 0x2C
	private float mCurrentSpeed; // 0x48
	private const float Epsilon = 0.0001;
	private bool m_ValueRangeLocked; // 0x4C
	private bool m_HasRecentering; // 0x4D

	// Properties
	public bool ValueRangeLocked { get; set; }
	public bool HasRecentering { get; set; }

	// Methods

	// RVA: 0x20EF0BC Offset: 0x20EF0BC VA: 0x20EF0BC
	public void .ctor(float minValue, float maxValue, bool wrap, bool rangeLocked, float maxSpeed, float accelTime, float decelTime, string name, bool invert) { }

	// RVA: 0x20EF1C0 Offset: 0x20EF1C0 VA: 0x20EF1C0
	public void Validate() { }

	// RVA: 0x20EF230 Offset: 0x20EF230 VA: 0x20EF230
	public void Reset() { }

	// RVA: 0x20EF248 Offset: 0x20EF248 VA: 0x20EF248
	public bool Update(float deltaTime) { }

	// RVA: 0x20EF5AC Offset: 0x20EF5AC VA: 0x20EF5AC
	private float GetMaxSpeed() { }

	// RVA: 0x20EF6D4 Offset: 0x20EF6D4 VA: 0x20EF6D4
	public bool get_ValueRangeLocked() { }

	// RVA: 0x20EF6E4 Offset: 0x20EF6E4 VA: 0x20EF6E4
	public void set_ValueRangeLocked(bool value) { }

	// RVA: 0x20EF6F4 Offset: 0x20EF6F4 VA: 0x20EF6F4
	public bool get_HasRecentering() { }

	// RVA: 0x20EF704 Offset: 0x20EF704 VA: 0x20EF704
	public void set_HasRecentering(bool value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DocumentationSorting]
[Serializable]
public struct Recentering // TypeDefIndex: 1459
{

	// Fields
	[Tooltip("If checked, will enable automatic recentering of the axis. If unchecked, recenting is disabled.")]
	public bool m_enabled; // 0x0
	[Tooltip("If no user input has been detected on the axis, the axis will wait this long in seconds before recentering.")]
	public float m_WaitTime; // 0x4
	[Tooltip("How long it takes to reach destination once recentering has started.")]
	public float m_RecenteringTime; // 0x8
	private float mLastAxisInputTime; // 0xC
	private float mRecenteringVelocity; // 0x10
	[FormerlySerializedAs("m_HeadingDefinition")]
	[SerializeField]
	[HideInInspector]
	private int m_LegacyHeadingDefinition; // 0x14
	[HideInInspector]
	[SerializeField]
	[FormerlySerializedAs("m_VelocityFilterStrength")]
	private int m_LegacyVelocityFilterStrength; // 0x18

	// Methods

	// RVA: 0x20EF130 Offset: 0x20EF130 VA: 0x20EF130
	public void .ctor(bool enabled, float waitTime, float recenteringTime) { }

	// RVA: 0x20EF72C Offset: 0x20EF72C VA: 0x20EF72C
	public void Validate() { }

	// RVA: 0x20EF754 Offset: 0x20EF754 VA: 0x20EF754
	public void CopyStateFrom(ref AxisState.Recentering other) { }

	// RVA: 0x20EF79C Offset: 0x20EF79C VA: 0x20EF79C
	public void CancelRecentering() { }

	// RVA: 0x20EF7F4 Offset: 0x20EF7F4 VA: 0x20EF7F4
	public void RecenterNow() { }

	// RVA: 0x20EF804 Offset: 0x20EF804 VA: 0x20EF804
	public void DoRecentering(ref AxisState axis, float deltaTime, float recenterTarget) { }

	// RVA: 0x20EF964 Offset: 0x20EF964 VA: 0x20EF964
	public bool LegacyUpgrade(ref int heading, ref int velocityFilter) { }
}
