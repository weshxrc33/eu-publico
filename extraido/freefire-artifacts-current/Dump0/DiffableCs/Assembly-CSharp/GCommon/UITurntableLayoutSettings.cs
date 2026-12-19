// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[Serializable]
public class UITurntableLayoutSettings // TypeDefIndex: 39420
{

	// Fields
	[Header("Shape")]
	[Tooltip("Horizontal ellipse radius in NGUI units.")]
	public float RadiusX; // 0x10
	[Tooltip("Vertical ellipse radius in NGUI units.")]
	public float RadiusY; // 0x14
	[Tooltip("Ring center offset in the turntable local space.")]
	public Vector2 RingCenterOffset; // 0x18
	[Tooltip("Whole-track tilt around Z.")]
	[Range(-45, 45)]
	public float TrackTiltDegrees; // 0x20
	[Range(-45, 45)]
	public float ItemTiltDegrees; // 0x24
	public bool ItemFollowsTrackTilt; // 0x28
	public UITurntableLayoutSettings.ECardFacing CardFacing; // 0x2C
	[Header("Distribution")]
	[Range(1, 8)]
	[Tooltip("Slots from the front vertex to each side that use the front arc. Default 2 yields 5 clickable front positions.")]
	public int FrontSlotSpan; // 0x30
	[Tooltip("Degrees covered by the front span on both sides. Default 180 makes k=0 front, k=±2 left/right vertices.")]
	[Range(1, 359)]
	public float FrontArcDegrees; // 0x34
	[Header("Depth")]
	public float ScaleAtFront; // 0x38
	public float ScaleAtBack; // 0x3C
	[Range(0, 1)]
	public float AlphaAtFront; // 0x40
	[Tooltip("Alpha at the back vertex. Default 0 hides the rear-most cards.")]
	[Range(0, 1)]
	public float AlphaAtBack; // 0x44
	[Range(0, 1)]
	public float BrightnessAtFront; // 0x48
	[Range(0, 1)]
	public float BrightnessAtBack; // 0x4C
	[Tooltip("Keep full front alpha until this |angle|, then fade toward AlphaAtBack at 180 degrees.")]
	[Range(0, 180)]
	public float FadeStartAngleDegrees; // 0x50
	[Header("Hidden Arc")]
	[Tooltip("Hide cards inside an orbit arc, e.g. where they would overlap a background element. Applied on top of every alpha source.")]
	public bool UseHiddenArc; // 0x54
	[Tooltip("Arc center as a signed orbit angle: 0 is the front vertex, +/-180 the back vertex, positive is the left side.")]
	[Range(-180, 180)]
	public float HiddenArcCenterDegrees; // 0x58
	[Range(0, 180)]
	[Tooltip("Cards within this many degrees of the center are fully hidden.")]
	public float HiddenArcHalfWidthDegrees; // 0x5C
	[Range(0, 180)]
	[Tooltip("Degrees outside the hidden arc over which cards fade back to their normal alpha. 0 pops instantly.")]
	public float HiddenArcFadeDegrees; // 0x60
	[Header("Custom Curves")]
	[Tooltip("Override angle, scale and alpha together. All three curves require at least two keys.")]
	public bool UseCustomCurves; // 0x64
	[Tooltip("Normalized ring phase [-0.5, 0.5] to signed orbit angle [-180, 180] degrees.")]
	public AnimationCurve AngleByPhase; // 0x68
	[Tooltip("Signed orbit angle in degrees to card scale.")]
	public AnimationCurve ScaleByAngle; // 0x70
	[Tooltip("Signed orbit angle in degrees to alpha. Values at or below 0.001 hide the card.")]
	public AnimationCurve AlphaByAngle; // 0x78
	[HideInInspector]
	public bool UseDistributionPoints; // 0x80
	[HideInInspector]
	public List<float> DistributionPoints; // 0x88
	[HideInInspector]
	public List<float> DistributionScales; // 0x90
	[HideInInspector]
	public List<float> DistributionAlphas; // 0x98
	[HideInInspector]
	public int FrontSlotIndex; // 0xA0
	[HideInInspector]
	public bool UseDetailArc; // 0xA4
	[HideInInspector]
	public float DetailArc; // 0xA8
	internal float[] ArcLengths; // 0xB0
	internal float ArcRadiusX; // 0xB8
	internal float ArcRadiusY; // 0xBC

	// Properties
	public bool HasDistributionPoints { get; }
	public bool HasFrontSlot { get; }
	public bool HasDetailArc { get; }
	public bool HasCustomCurves { get; }

	// Methods

	// RVA: 0x72FEEDC Offset: 0x72FEEDC VA: 0x72FEEDC
	public bool get_HasDistributionPoints() { }

	// RVA: 0x7303084 Offset: 0x7303084 VA: 0x7303084
	public bool get_HasFrontSlot() { }

	// RVA: 0x73030FC Offset: 0x73030FC VA: 0x73030FC
	public bool get_HasDetailArc() { }

	// RVA: 0x7303164 Offset: 0x7303164 VA: 0x7303164
	public bool get_HasCustomCurves() { }

	// RVA: 0x72FA7C0 Offset: 0x72FA7C0 VA: 0x72FA7C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECardFacing // TypeDefIndex: 39419
{

	// Fields
	public int value__; // 0x0
	public const UITurntableLayoutSettings.ECardFacing Screen = 0;
	public const UITurntableLayoutSettings.ECardFacing Orbit = 1;
}
