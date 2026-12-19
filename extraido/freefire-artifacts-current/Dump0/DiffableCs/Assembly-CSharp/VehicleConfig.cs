// Dll : Assembly-CSharp.dll
// Namespace: 
public class VehicleConfig : MonoBehaviour // TypeDefIndex: 437
{

	// Fields
	public EControlMode conrolMode; // 0x20
	[SerializeField]
	public VehicleConfig.CarCrashParam crashParam; // 0x28
	[SerializeField]
	public VehicleConfig.CarExplodeParam ExplodeParam; // 0x30
	[SerializeField]
	public VehicleConfig.CarOverdriveParam overdriveParam; // 0x38
	[SerializeField]
	public CarInWaterParam InWaterParam; // 0x40
	public VehicleInteractWorldTrigger InteractWorldTrigger; // 0x48

	// Methods

	// RVA: 0x3531134 Offset: 0x3531134 VA: 0x3531134
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class CarCrashParam // TypeDefIndex: 434
{

	// Fields
	public float messFactor; // 0x10
	[Tooltip("km/h")]
	public float maxSpeed; // 0x14
	public float minDamage; // 0x18
	public float maxDamage; // 0x1C

	// Methods

	// RVA: 0x353113C Offset: 0x353113C VA: 0x353113C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class CarExplodeParam // TypeDefIndex: 435
{

	// Fields
	public float ExplodeDelay; // 0x10
	public float ExplodeRange; // 0x14
	public uint ExplodeDamage; // 0x18
	public float BurnTime; // 0x1C
	public BoxCollider BurnRange; // 0x20
	public uint BurnDamage; // 0x28
	public float BurnInterval; // 0x2C

	// Methods

	// RVA: 0x3531144 Offset: 0x3531144 VA: 0x3531144
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class CarOverdriveParam // TypeDefIndex: 436
{

	// Fields
	public float CooldownTime; // 0x10
	public float AccelerationTime; // 0x14
	public float AccelerationMaxSpeed; // 0x18
	public float DecelerationTime; // 0x1C
	public float DecelerationMaxSpeed; // 0x20

	// Methods

	// RVA: 0x353114C Offset: 0x353114C VA: 0x353114C
	public void .ctor() { }
}
