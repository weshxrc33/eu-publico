// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class HorseObstacleAvoidance : MonoBehaviour // TypeDefIndex: 35292
{

	// Fields
	public float WallHitPositionOffset; // 0x20
	public float WallHitPositionOffsetHigh; // 0x24
	[Range(0.3, 1)]
	public float WallSlideTangentScale; // 0x28
	public float WallHitHighSpeedThreshold; // 0x2C
	public float WallSlideCooldown; // 0x30
	public float WallSlideNormalOutwardScale; // 0x34
	public float WallSlideNormalOutwardMin; // 0x38
	public float WallSlideNormalOutwardScaleLow; // 0x3C
	public float WallSlideNormalOutwardMinLow; // 0x40
	public float WallHitPositionOffsetSpeedScale; // 0x44
	[Range(0, 1)]
	public float CollisionSlideYawLerp; // 0x48
	private float KGCLKMGBHKJ; // 0x4C
	public float PerpendicularTangentThreshold; // 0x50
	public float MinSlideSpeedWhenPerpendicular; // 0x54
	[Range(0, 1)]
	[Header("Trigger 提前切向")]
	public float TriggerPreSlideBlend; // 0x58
	[Range(0, 1)]
	public float TriggerSlideYawLerp; // 0x5C
	[Range(0, 1)]
	public float CornerStickDotThreshold; // 0x60
	public float WallDirectionChangeCooldown; // 0x64
	[Range(0.5, 1)]
	public float MinDotToSwitchDuringCooldown; // 0x68
	[Header("贴墙朝向 Lerp")]
	public float WallStaySteerDuration; // 0x6C
	[Range(0.02, 0.5)]
	public float WallStayYawLerp; // 0x70
	private Rigidbody HCDEKOOIFBD; // 0x78
	private float JJJBDCMIIDF; // 0x80
	private float KLLBFEKMEBJ; // 0x84
	private Vector3 OJBFNIJFBDL; // 0x88
	private float JGCMIOBJOCE; // 0x94
	private const float CGEPHNGFHBM = 0.0001;
	private const int JFFKFBEFIDD = 8;
	private const float FJDDFPDJNIK = -0.1;
	private static readonly Vector3 OOEIDKLJEPE; // 0x0
	private const float MJEHMNAIIAG = 0.55;
	private const float KKCGBJAENKA = 0.75;
	private ContactPoint[] MGKJGKEDDBH; // 0x98
	private int JEACKCBHFMD; // 0xA0
	private int HFOFCPLGMMF; // 0xA4
	private bool HFDMKNFPEBB; // 0xA8
	private bool BNJIGCBBEAI; // 0xA9
	private Vector3 GHHOELPLGIC; // 0xAC
	private Vector3 EJKPPGBIBCM; // 0xB8
	private const float COAJHFGNEOI = 0.0025;
	private const float JDJKPGEPMBG = 0.999;
	private const int GMGIFPEIGFG = 4;
	private int DGJOIHNNFGF; // 0xC4
	private int GCMLNDAEIHO; // 0xC8
	private readonly Vector3[] BGCAOIEPEFB; // 0xD0
	private readonly bool[] PPKAJFMBGOM; // 0xD8
	private const float ILCEJIBFCON = 0.9995;

	// Properties
	private bool PEGFAJDEPHF { get; }
	private bool ADGLNJGFOEB { get; }

	// Methods

	// RVA: 0x6200538 Offset: 0x6200538 VA: 0x6200538
	private bool CBLBCLBGDLD() { }

	// RVA: 0x62005A8 Offset: 0x62005A8 VA: 0x62005A8
	private bool PMCGAJCALAI() { }

	// RVA: 0x6200618 Offset: 0x6200618 VA: 0x6200618
	private Vector3 PHKJABOJDHD() { }

	// RVA: 0x6200730 Offset: 0x6200730 VA: 0x6200730
	private void MBBFODMOLGB(Vector3 BLEFNDMPIAG) { }

	// RVA: 0x6200A44 Offset: 0x6200A44 VA: 0x6200A44
	public void ApplyWallStayYawLerp(Rigidbody PGIDMDHBFGM, bool MPOBEMNEGBB) { }

	// RVA: 0x6201A90 Offset: 0x6201A90 VA: 0x6201A90
	public bool CanRotateTo(Rigidbody CAMDEPAFLMI, Quaternion MCABKJGOEJD, Vector3 AKAMJJBIBLI) { }

	// RVA: 0x6201B80 Offset: 0x6201B80 VA: 0x6201B80
	public bool HasTurnSpace(Rigidbody CAMDEPAFLMI) { }

	// RVA: 0x6201BF4 Offset: 0x6201BF4 VA: 0x6201BF4
	public void OnCollisionHitStaticObject(Collision DKNFKCFMLOI, Rigidbody DEAGCPJDJOH) { }

	// RVA: 0x6201CEC Offset: 0x6201CEC VA: 0x6201CEC
	private void LDGIMOCEHCK(Collision DKNFKCFMLOI, Rigidbody DEAGCPJDJOH) { }

	// RVA: 0x6202110 Offset: 0x6202110 VA: 0x6202110
	private bool MCPMDEPLPPJ(Collision DKNFKCFMLOI, Rigidbody PGIDMDHBFGM, out Vector3 AAOJJOBKOKI, out Vector3 EJAIEPIEOFG, out float OHELGMGHILJ) { }

	// RVA: 0x62037C8 Offset: 0x62037C8 VA: 0x62037C8
	private int CCAOEBFHCLP(Collision DKNFKCFMLOI) { }

	// RVA: 0x6203464 Offset: 0x6203464 VA: 0x6203464
	private void IHBHOIMOKHF(Vector3 AAOJJOBKOKI, Transform JDHIDINKDEJ) { }

	// RVA: 0x6202618 Offset: 0x6202618 VA: 0x6202618
	private Vector3 CCCFBGIIPPH(Vector3 AAOJJOBKOKI, Vector3 JLFACNIPIPF, Transform JDHIDINKDEJ, bool BNEBLDHAKPL, float OHELGMGHILJ) { }

	// RVA: 0x62031C8 Offset: 0x62031C8 VA: 0x62031C8
	private void OGDMLMPFMJM(Rigidbody CAMDEPAFLMI, Vector3 KGAPDNGNLAN, Vector3 JLFACNIPIPF, float HBABNFKLBED, float KCEGNIGKDID) { }

	// RVA: 0x620138C Offset: 0x620138C VA: 0x620138C
	private bool IAGLKLOCAIN(Rigidbody CAMDEPAFLMI, Vector3 KGAPDNGNLAN) { }

	// RVA: 0x62038C4 Offset: 0x62038C4 VA: 0x62038C4
	private bool HDHEAHBHJIO(Vector3 ACFCFIPNJEA, out bool CNHKMMFNBJG) { }

	// RVA: 0x6203AE8 Offset: 0x6203AE8 VA: 0x6203AE8
	private void HGJJEJCGGHC(Vector3 ACFCFIPNJEA, bool CNHKMMFNBJG) { }

	// RVA: 0x62017F0 Offset: 0x62017F0 VA: 0x62017F0
	private bool IFPEHOGJBCE(Rigidbody CAMDEPAFLMI, Quaternion MCABKJGOEJD, Vector3 HIGFMHPJNHM) { }

	// RVA: 0x6200ED4 Offset: 0x6200ED4 VA: 0x6200ED4
	private bool JIDFDKLBPCL(Rigidbody CAMDEPAFLMI) { }

	// RVA: 0x6202C80 Offset: 0x6202C80 VA: 0x6202C80
	private bool NGEELICPENJ(Collision DKNFKCFMLOI, Rigidbody CAMDEPAFLMI, Vector3 KGAPDNGNLAN) { }

	// RVA: 0x6202F64 Offset: 0x6202F64 VA: 0x6202F64
	private Vector3 FGLEFMPDLKC(Collision DKNFKCFMLOI, Rigidbody CAMDEPAFLMI, Vector3 JLFACNIPIPF, Vector3 JFKEHPENKGE) { }

	// RVA: 0x6203C20 Offset: 0x6203C20 VA: 0x6203C20
	private Vector3 LCKEHKFDPDN(ContactPoint HDFECLCGFFN) { }

	// RVA: 0x6203E00 Offset: 0x6203E00 VA: 0x6203E00
	private Vector3 HNJJOGOJLKJ(Vector3 JLFACNIPIPF, Vector3 AGPEMPFKMKA) { }

	// RVA: 0x6200E24 Offset: 0x6200E24 VA: 0x6200E24
	private void BNGIFOMNAIN() { }

	// RVA: 0x6201290 Offset: 0x6201290 VA: 0x6201290
	private void EAPOHEIPAMM() { }

	// RVA: 0x6203A28 Offset: 0x6203A28 VA: 0x6203A28
	private int EDABHPHAKPG() { }

	// RVA: 0x6203FB0 Offset: 0x6203FB0 VA: 0x6203FB0
	public void SetEnterLevelTrigger(Collider IOKLCGOOKLO, bool IBMGBFJHMAH) { }

	// RVA: 0x62049FC Offset: 0x62049FC VA: 0x62049FC
	public void SetStayLevelTrigger(Collider IOKLCGOOKLO) { }

	// RVA: 0x620451C Offset: 0x620451C VA: 0x620451C
	private void MFJMDAGENBN(Collider IOKLCGOOKLO) { }

	// RVA: 0x6204054 Offset: 0x6204054 VA: 0x6204054
	private void DLOCEAPHEDD(Collider IOKLCGOOKLO, float HBABNFKLBED) { }

	// RVA: 0x6204A68 Offset: 0x6204A68 VA: 0x6204A68
	public void .ctor() { }

	// RVA: 0x6204B6C Offset: 0x6204B6C VA: 0x6204B6C
	private static void .cctor() { }
}
