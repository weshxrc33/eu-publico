// Dll : Assembly-CSharp.dll
// Namespace: 
public class VehicleSkinInfo : VehicleSkinInfoBase // TypeDefIndex: 686
{

	// Fields
	private const float DrivingAnimationStopSpeedKmh = 0.1;
	private static readonly int ForwardStateHash; // 0x0
	private static readonly int AnimSpeedHash; // 0x4
	public Transform VehicleBodyModel; // 0xC0
	public Transform VehicleBrakeLight; // 0xC8
	public Transform VehicleSteeringWheel; // 0xD0
	public Transform FrontLeftWheelModel; // 0xD8
	public Transform FrontRightWheelModel; // 0xE0
	public Transform RearLeftWheelModel; // 0xE8
	public Transform RearRightWheelModel; // 0xF0
	public Animator VehicleAnimator; // 0xF8
	public float ReferenceSpeedKmh; // 0x100
	public float MaxSpeedMultiplier; // 0x104
	private int AnimState; // 0x108
	private bool m_IsDrivingAnimationStopped; // 0x10C
	private List<Transform> m_WheelModels; // 0x110

	// Properties
	public override Transform BodyModel { get; }
	public bool HasDrivingAnimator { get; }
	public override List<Transform> WheelModels { get; }

	// Methods

	// RVA: 0x62B6B18 Offset: 0x62B6B18 VA: 0x62B6B18 Slot: 4
	public override Transform get_BodyModel() { }

	// RVA: 0x62B6B20 Offset: 0x62B6B20 VA: 0x62B6B20
	public bool get_HasDrivingAnimator() { }

	// RVA: 0x62B6B8C Offset: 0x62B6B8C VA: 0x62B6B8C Slot: 5
	public override List<Transform> get_WheelModels() { }

	// RVA: 0x62B6E50 Offset: 0x62B6E50 VA: 0x62B6E50 Slot: 6
	public override void SetSkinState(bool is_show) { }

	// RVA: 0x62B7278 Offset: 0x62B7278 VA: 0x62B7278 Slot: 7
	public override void ClearSkinAttached() { }

	// RVA: 0x62B7504 Offset: 0x62B7504 VA: 0x62B7504
	public void UpdateDrivingAnimation(float signedSpeedKmh) { }

	// RVA: 0x62B7108 Offset: 0x62B7108 VA: 0x62B7108
	private void ResetDrivingAnimation() { }

	// RVA: 0x62B76BC Offset: 0x62B76BC VA: 0x62B76BC Slot: 8
	public override void EnableBrakeLightsEffect(bool enable) { }

	// RVA: 0x62B7788 Offset: 0x62B7788 VA: 0x62B7788 Slot: 9
	public override void EnableTailAimi(int state) { }

	// RVA: 0x62B7988 Offset: 0x62B7988 VA: 0x62B7988
	public void .ctor() { }

	// RVA: 0x62B79A8 Offset: 0x62B79A8 VA: 0x62B79A8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TailAnimState // TypeDefIndex: 685
{

	// Fields
	public int value__; // 0x0
	public const VehicleSkinInfo.TailAnimState DownFirstState = 1;
	public const VehicleSkinInfo.TailAnimState DownSecondState = 2;
	public const VehicleSkinInfo.TailAnimState UpFirstState = 3;
	public const VehicleSkinInfo.TailAnimState UpSecondState = 4;
}
