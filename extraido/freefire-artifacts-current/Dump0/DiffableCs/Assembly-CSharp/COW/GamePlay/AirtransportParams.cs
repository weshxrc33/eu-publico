// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class AirtransportParams : MonoBehaviour // TypeDefIndex: 35226
{

	// Fields
	public Transform InnerSphere; // 0x20
	public Transform OuterSphere; // 0x28
	public float EndJumpDeltaMin; // 0x30
	public float StartJump; // 0x34
	public float EndJump; // 0x38
	public float EndJumpMin; // 0x3C
	public float EndJumpMax; // 0x40
	public float Duration; // 0x44
	public bool IsCurve; // 0x48
	public Vector3 Center; // 0x4C
	public float YOffset; // 0x58
	public float YFallingParam; // 0x5C
	public float CenterOffsetParam; // 0x60
	public KGLKHJNDABM PathType; // 0x64
	private readonly List<AirtransportParams.PDPPDAHGEMG> LCLOHDHDHKB; // 0x68
	public float AirLineLength; // 0x70
	public float AirlineOffsetParam; // 0x74
	public Vector2 Airline_X_VectorInWorld; // 0x78
	public Vector2 Airline_Z_VectorInWorld; // 0x80
	public bool ShowDragon; // 0x88
	public float DragonBeginRadio; // 0x8C
	public float DragonEndRadio; // 0x90
	public float DragonAppearOffset; // 0x94
	public float DragonBeginYOffset; // 0x98
	public float DragonEndYOffset; // 0x9C
	public Vector3 DragonBeginLocalPosition; // 0xA0
	public Vector3 DragonEndLocalPosition; // 0xAC
	private List<AirtransportParams.BJEACKFHKIH> CFGGPCHAIAJ; // 0xB8
	private List<AirtransportParams.EPPPILNIPKF> MIPAJNCDINI; // 0xC0
	private List<AirtransportParams.EPPPILNIPKF> AGAKAGPNFHF; // 0xC8
	public AirtransportParams.ONMCMLBBKDH MatchType; // 0xD0
	private Dictionary<HMGPJFPFGNN, float> LHNOAIJBMCG; // 0xD8
	private Vector3 BEGDFJHMLGK; // 0xE0
	private Vector3 AODHCKHDCAO; // 0xEC

	// Properties
	public Vector3 DBLKHBPJNBJ { get; }
	public Vector3 LLPNDBNKAGO { get; }
	public bool LPHNJJMBGCM { get; }

	// Methods

	// RVA: 0x61D96FC Offset: 0x61D96FC VA: 0x61D96FC
	public Vector3 get_StartPosition() { }

	// RVA: 0x61D969C Offset: 0x61D969C VA: 0x61D969C
	public Vector3 get_EndPosition() { }

	// RVA: 0x61DAB48 Offset: 0x61DAB48 VA: 0x61DAB48
	public bool get_IsCustomCurve() { }

	// RVA: 0x61DABEC Offset: 0x61DABEC VA: 0x61DABEC
	public Vector3 GetStartJumpWorldPos() { }

	// RVA: 0x61DB038 Offset: 0x61DB038 VA: 0x61DB038
	public Vector3 GetStartJumpMapPos() { }

	// RVA: 0x61DB13C Offset: 0x61DB13C VA: 0x61DB13C
	public Vector3 GetEndJumpWorldPos() { }

	// RVA: 0x61DB198 Offset: 0x61DB198 VA: 0x61DB198
	public Vector3 GetEndJumpMapPos() { }

	// RVA: 0x61DB29C Offset: 0x61DB29C VA: 0x61DB29C
	public Vector3 GetAircraftMapLocalAngles(float BBPCBKGLLGJ) { }

	// RVA: 0x61DB52C Offset: 0x61DB52C VA: 0x61DB52C
	public Vector3 GetAircraftMapLocalPos(float BDPKCGHJAJO) { }

	// RVA: 0x61DB884 Offset: 0x61DB884 VA: 0x61DB884
	public void TrySetupSpeedUpData() { }

	// RVA: 0x61DB664 Offset: 0x61DB664 VA: 0x61DB664
	public float GetFixedRatio(float BDPKCGHJAJO) { }

	// RVA: 0x61DC294 Offset: 0x61DC294 VA: 0x61DC294
	public AirtransportParams.EPPPILNIPKF GetCurSpeedUpVFXData(float BDPKCGHJAJO) { }

	// RVA: 0x61DC3A8 Offset: 0x61DC3A8 VA: 0x61DC3A8
	public AirtransportParams.EPPPILNIPKF GetCurSpeedUpUIFXData(float BDPKCGHJAJO) { }

	// RVA: 0x61DC4BC Offset: 0x61DC4BC VA: 0x61DC4BC
	public float GetEndJumpRatio(HMGPJFPFGNN MLEMDLEGAFG) { }

	// RVA: 0x61D9584 Offset: 0x61D9584 VA: 0x61D9584
	public void SetStartPosition(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x61D9610 Offset: 0x61D9610 VA: 0x61D9610
	public void SetEndPosition(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x61DA070 Offset: 0x61DA070 VA: 0x61DA070
	public void CalcCurveParam() { }

	// RVA: 0x61DAC48 Offset: 0x61DAC48 VA: 0x61DAC48
	public Vector3 GetAirLineWorldPositionByRatio(float BBPCBKGLLGJ) { }

	// RVA: 0x61DC868 Offset: 0x61DC868 VA: 0x61DC868
	public Vector2 GetAirLineLocalPositionByRatio(float BBPCBKGLLGJ) { }

	// RVA: 0x61DC6B4 Offset: 0x61DC6B4 VA: 0x61DC6B4
	private float NGCKOPKKFIJ(float BBPCBKGLLGJ) { }

	// RVA: 0x61D9E68 Offset: 0x61D9E68 VA: 0x61D9E68
	public void SetPathData(KGLKHJNDABM BIGEIFGMFOD, List<AJHMIJCAAJJ> ABOOKGAGEFE) { }

	// RVA: 0x61DC930 Offset: 0x61DC930 VA: 0x61DC930
	public float GetAirLineRollAngleByRatio(float BBPCBKGLLGJ) { }

	// RVA: 0x61DCA20 Offset: 0x61DCA20 VA: 0x61DCA20
	private float MNADJIFPJIB(float BBPCBKGLLGJ) { }

	// RVA: 0x61DCCE4 Offset: 0x61DCCE4 VA: 0x61DCCE4
	public bool CanShowDragon(float DLFPMANKBEN) { }

	// RVA: 0x61DAA94 Offset: 0x61DAA94 VA: 0x61DAA94
	public void CalcDragonParam() { }

	// RVA: 0x61DCDA4 Offset: 0x61DCDA4 VA: 0x61DCDA4
	public Vector3 GetDragonLocalPositionByRatio(float JFEFCECCPKN) { }

	// RVA: 0x61DCF20 Offset: 0x61DCF20 VA: 0x61DCF20
	public void Init(Vector3 KBCGOIADFAF, Vector3 KKHOIHAMJDL, Vector3 KLBPBMHDFAL, int LGJKPFJKCJD, float FHDDENJLEOM, float NDJJCGEBHFE, float HJBOJPKAGEA, bool JMOLAAJODBP, float HOMBGNJEOCE, float GIMDBFLPKGG, float FGGLNNAAECB, bool AGMLAHOKHPF, List<float> MIPGEIJNLJP, KGLKHJNDABM BIGEIFGMFOD, List<AJHMIJCAAJJ> ABOOKGAGEFE) { }

	// RVA: 0x61DD658 Offset: 0x61DD658 VA: 0x61DD658
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class PDPPDAHGEMG // TypeDefIndex: 35220
{

	// Fields
	public float BNMHNKEBDHE; // 0x10
	public float OBNBBKCEKOH; // 0x14

	// Methods

	// RVA: 0x61DC928 Offset: 0x61DC928 VA: 0x61DC928
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BJEACKFHKIH // TypeDefIndex: 35221
{

	// Fields
	public float JFMBPPMAKPP; // 0x10
	public float CCHBDHPMDGG; // 0x14

	// Methods

	// RVA: 0x61DC274 Offset: 0x61DC274 VA: 0x61DC274
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EPPPILNIPKF // TypeDefIndex: 35222
{

	// Fields
	public float JFMBPPMAKPP; // 0x10
	public ResourceID OFDPHCELFID; // 0x14

	// Methods

	// RVA: 0x61DC284 Offset: 0x61DC284 VA: 0x61DC284
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ONMCMLBBKDH // TypeDefIndex: 35223
{

	// Fields
	public int value__; // 0x0
	public const AirtransportParams.ONMCMLBBKDH RankedMatch = 0;
	public const AirtransportParams.ONMCMLBBKDH CasualMatchNormal = 1;
	public const AirtransportParams.ONMCMLBBKDH CasualMatchNewbie = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class JLJNEBNNMNO : IComparer<AirtransportParams.BJEACKFHKIH> // TypeDefIndex: 35224
{

	// Methods

	// RVA: 0x61DD82C Offset: 0x61DD82C VA: 0x61DD82C Slot: 4
	public int Compare(AirtransportParams.BJEACKFHKIH ELODGGGIDLK, AirtransportParams.BJEACKFHKIH DBDDKHDHPBO) { }

	// RVA: 0x61DC27C Offset: 0x61DC27C VA: 0x61DC27C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ADKPICCCMAN : IComparer<AirtransportParams.EPPPILNIPKF> // TypeDefIndex: 35225
{

	// Methods

	// RVA: 0x61DD8CC Offset: 0x61DD8CC VA: 0x61DD8CC Slot: 4
	public int Compare(AirtransportParams.EPPPILNIPKF ELODGGGIDLK, AirtransportParams.EPPPILNIPKF DBDDKHDHPBO) { }

	// RVA: 0x61DC28C Offset: 0x61DC28C VA: 0x61DC28C
	public void .ctor() { }
}
