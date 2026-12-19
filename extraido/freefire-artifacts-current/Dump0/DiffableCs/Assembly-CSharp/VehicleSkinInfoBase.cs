// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class VehicleSkinInfoBase : MonoBehaviour // TypeDefIndex: 684
{

	// Fields
	[CompilerGenerated]
	private uint <SkinResID>k__BackingField; // 0x20
	public Animation TailAni; // 0x28
	public int FirstAniSpeed; // 0x30
	public int SecondAniSpeed; // 0x34
	public string BoostEndEffectRes; // 0x38
	public string BoostStartEffectRes; // 0x40
	public string BoostLoopEffectRes; // 0x48
	public Vector3 LeftFrontWheel; // 0x50
	public Vector3 RightFrontWheel; // 0x5C
	public Vector3 LeftBottomWheel; // 0x68
	public Vector3 RightBottomWheel; // 0x74
	public Vector3 DriveSeat; // 0x80
	public Vector3 PassengerSeat; // 0x8C
	public Vector3 SteeringWheel; // 0x98
	public string GearVFX; // 0xA8
	public GameObject RunningVFX; // 0xB0
	public Transform[] Seats; // 0xB8

	// Properties
	public uint SkinResID { get; set; }
	public abstract Transform BodyModel { get; }
	public abstract List<Transform> WheelModels { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x62B6B08 Offset: 0x62B6B08 VA: 0x62B6B08
	public uint get_SkinResID() { }

	[CompilerGenerated]
	// RVA: 0x62B6B10 Offset: 0x62B6B10 VA: 0x62B6B10
	public void set_SkinResID(uint value) { }

	//  Slot: 4
	public abstract Transform get_BodyModel();

	//  Slot: 5
	public abstract List<Transform> get_WheelModels();

	//  Slot: 6
	public abstract void SetSkinState(bool is_show);

	//  Slot: 7
	public abstract void ClearSkinAttached();

	//  Slot: 8
	public abstract void EnableBrakeLightsEffect(bool enable);

	//  Slot: 9
	public abstract void EnableTailAimi(int state);

	// RVA: 0x62B6864 Offset: 0x62B6864 VA: 0x62B6864
	protected void .ctor() { }
}
