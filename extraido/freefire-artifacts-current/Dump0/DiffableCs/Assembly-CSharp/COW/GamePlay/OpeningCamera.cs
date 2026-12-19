// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class OpeningCamera : CameraControllerBase // TypeDefIndex: 34321
{

	// Fields
	public float Phase1CameraUpOffset; // 0x6C
	public float Phase1CameraBackOffset; // 0x70
	public float Phase1CameraRightOffset; // 0x74
	public float Phase1CameraEulerAnglesX; // 0x78
	public float Phase1CameraEulerAnglesY; // 0x7C
	public float Phase1Duration; // 0x80
	public float Phase2Duration; // 0x84
	public float Phase3Duration; // 0x88
	public float Phase2CameraUpOffset; // 0x8C
	public float Phase2CameraBackOffset; // 0x90
	public float Phase2CameraRightOffset; // 0x94
	public float Phase2CameraEulerAnglesX; // 0x98
	public float Phase2CameraEulerAnglesY; // 0x9C
	public float Phase3CameraUpOffset; // 0xA0
	public float Phase3CameraBackOffset; // 0xA4
	public float Phase3CameraEulerAnglesX; // 0xA8
	public float Phase3CameraEulerAnglesY; // 0xAC
	private float AOJNAOKGCPI; // 0xB0
	private float CCDHDIKHKIL; // 0xB4
	private float HNEOKNABBHK; // 0xB8
	private float KJGOIEELDBH; // 0xBC
	private float MMBNCHKGAJL; // 0xC0
	private float HNBHCEPDMKJ; // 0xC4
	public float TransSpeed; // 0xC8
	private OpeningCamera.OLMILFMGINI HGCIALFNBDP; // 0xCC
	private float JNBDICPEIEL; // 0xD0
	private float ELFMJIPNHIP; // 0xD4
	private float MLHOCHDCNPA; // 0xD8
	private float JBOKEGJAFPD; // 0xDC

	// Methods

	// RVA: 0x5E24360 Offset: 0x5E24360 VA: 0x5E24360 Slot: 7
	public override void OnCameraChanged() { }

	// RVA: 0x5E244C8 Offset: 0x5E244C8 VA: 0x5E244C8
	public void FinishOpening() { }

	// RVA: 0x5E245A0 Offset: 0x5E245A0 VA: 0x5E245A0
	protected void FixedUpdate() { }

	// RVA: 0x5E247EC Offset: 0x5E247EC VA: 0x5E247EC
	public void .ctor() { }

	// RVA: 0x5E24844 Offset: 0x5E24844 VA: 0x5E24844
	public void <>iFixBaseProxy_OnCameraChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum OLMILFMGINI // TypeDefIndex: 34320
{

	// Fields
	public int value__; // 0x0
	public const OpeningCamera.OLMILFMGINI EOpeningPhase_None = 0;
	public const OpeningCamera.OLMILFMGINI EOpeningPhase_Enter = 1;
	public const OpeningCamera.OLMILFMGINI EOpeningPhase_Far = 2;
	public const OpeningCamera.OLMILFMGINI EOpeningPhase_Approach = 3;
	public const OpeningCamera.OLMILFMGINI EOpeningPhase_Transition = 4;
	public const OpeningCamera.OLMILFMGINI EOpeningPhse_End = 5;
}
