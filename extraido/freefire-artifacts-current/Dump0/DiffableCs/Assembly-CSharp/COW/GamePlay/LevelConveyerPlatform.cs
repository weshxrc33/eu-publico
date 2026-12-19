// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelConveyerPlatform : LevelMovePlatform // TypeDefIndex: 35449
{

	// Fields
	[Header("Debug Only")]
	public int CurPointIndex; // 0x174
	public float NextMoveTime; // 0x178
	public int CentreIndex; // 0x17C
	public float PerRoundTime; // 0x180
	[Header("Game Server Config")]
	public float StartMoment; // 0x184
	public float DirectSpeed; // 0x188
	public float EdgeSpeed; // 0x18C
	public List<Vector3> EdgePoints; // 0x190
	public Vector3[] CentrePoints; // 0x198
	public float[] MoveTimeArray; // 0x1A0
	public bool IsDebug; // 0x1A8
	private float AACEAHJOJGL; // 0x1AC
	public LevelConveyerPlatform.KGEPCDFJDEB State; // 0x1B0
	public bool IsInit; // 0x1B4

	// Methods

	// RVA: 0x629928C Offset: 0x629928C VA: 0x629928C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6299314 Offset: 0x6299314 VA: 0x6299314
	public uint GetPlatformId() { }

	// RVA: 0x62993D0 Offset: 0x62993D0 VA: 0x62993D0 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x6299610 Offset: 0x6299610 VA: 0x6299610 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x629966C Offset: 0x629966C VA: 0x629966C
	protected void Start() { }

	// RVA: 0x62996CC Offset: 0x62996CC VA: 0x62996CC
	protected void OINLGGIEAJN() { }

	// RVA: 0x6299864 Offset: 0x6299864 VA: 0x6299864
	public void RegisterPlatformIfNeed() { }

	// RVA: 0x6299980 Offset: 0x6299980 VA: 0x6299980
	private void OnApplicationPause(bool JLDHKHLPBEH) { }

	// RVA: 0x62999E8 Offset: 0x62999E8 VA: 0x62999E8
	public void UpdateTransformByTime() { }

	// RVA: 0x629A440 Offset: 0x629A440 VA: 0x629A440 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x629A530 Offset: 0x629A530 VA: 0x629A530
	private void FixedUpdate() { }

	// RVA: 0x629AB48 Offset: 0x629AB48 VA: 0x629AB48
	public void FillPlatformPara(float NIIGLCDAHJL, float FDDMKBMKCFI, float OMLCMFFEOGI, List<Vector3> PJAMICAHEGL, Vector3[] JFHFNCBDOEI, float[] ICLNJOJFDGA, float MMNGIMGLIJD) { }

	// RVA: 0x629A330 Offset: 0x629A330 VA: 0x629A330
	private Vector3 MOIEIDDIOGD(Vector3 KLILILHGAMD, float NGIDOGAOBPK, Vector3 OCNLEDJNJAE) { }

	// RVA: 0x629A67C Offset: 0x629A67C VA: 0x629A67C
	protected void ELJHEMCMPED(float ENJPIBJAPML) { }

	// RVA: 0x629AC58 Offset: 0x629AC58 VA: 0x629AC58
	public void .ctor() { }

	// RVA: 0x629AC68 Offset: 0x629AC68 VA: 0x629AC68
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x629AC70 Offset: 0x629AC70 VA: 0x629AC70
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x629AC78 Offset: 0x629AC78 VA: 0x629AC78
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x629AC80 Offset: 0x629AC80 VA: 0x629AC80
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum KGEPCDFJDEB // TypeDefIndex: 35448
{

	// Fields
	public int value__; // 0x0
	public const LevelConveyerPlatform.KGEPCDFJDEB Direct = 0;
	public const LevelConveyerPlatform.KGEPCDFJDEB Rotate = 1;
}
