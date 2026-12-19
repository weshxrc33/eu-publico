// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[DisallowMultipleComponent]
public class SA_GPFlagSceneController : MonoBehaviour // TypeDefIndex: 34620
{

	// Fields
	private static readonly Quaternion APEGHKCNAJH; // 0x0
	[SerializeField]
	private float m_DistanceOffset; // 0x20
	[SerializeField]
	private float m_HeightOffset; // 0x24
	public Transform StageModelPoint; // 0x28
	private SA_GPFlagSpawnPoint[] HLMLAFCENHI; // 0x30
	private Vector3 IKAJEOAMNAP; // 0x38
	private bool COPDOOGBALE; // 0x44

	// Properties
	public SA_GPFlagSpawnPoint[] DENEICIIJGN { get; }

	// Methods

	// RVA: 0x5F52C90 Offset: 0x5F52C90 VA: 0x5F52C90
	public SA_GPFlagSpawnPoint[] get_SpawnPoints() { }

	// RVA: 0x5F52D48 Offset: 0x5F52D48 VA: 0x5F52D48
	public bool TryApplyAirlinePose(AirtransportParams LGDOKCAJLJC) { }

	// RVA: 0x5F538AC Offset: 0x5F538AC VA: 0x5F538AC
	public bool TryCacheOffBoardLayoutCenter() { }

	// RVA: 0x5F53B50 Offset: 0x5F53B50 VA: 0x5F53B50
	public void BeginOffBoardTransition() { }

	// RVA: 0x5F53DA4 Offset: 0x5F53DA4 VA: 0x5F53DA4
	public void TickOffBoardTransition(float JFNNEFJACOK) { }

	// RVA: 0x5F54080 Offset: 0x5F54080 VA: 0x5F54080
	public void ResetOffBoardTransition() { }

	// RVA: 0x5F54248 Offset: 0x5F54248 VA: 0x5F54248
	public void ApplyOffBoardPoseImmediately() { }

	// RVA: 0x5F543FC Offset: 0x5F543FC VA: 0x5F543FC
	public SA_GPFlagSpawnPoint GetStagePoint() { }

	// RVA: 0x5F54558 Offset: 0x5F54558 VA: 0x5F54558
	public SA_GPFlagSpawnPoint GetFlagPoint(int KPOPBJOJPNH) { }

	// RVA: 0x5F52F44 Offset: 0x5F52F44 VA: 0x5F52F44
	private bool HABPDOOHILA(AirtransportParams LGDOKCAJLJC, out Vector3 PODHBHDNABD, out Quaternion LOEANBIMECH) { }

	// RVA: 0x5F536C0 Offset: 0x5F536C0 VA: 0x5F536C0
	private Vector3 GLOANGDLGCC(Vector3 PODHBHDNABD, Quaternion ICIKCNBFMLM, SA_GPFlagSpawnPoint[] BCCNDEKAMEI) { }

	// RVA: 0x5F534A4 Offset: 0x5F534A4 VA: 0x5F534A4
	private Quaternion DFJHEGNPFBJ(Quaternion LOEANBIMECH, SA_GPFlagSpawnPoint[] BCCNDEKAMEI) { }

	// RVA: 0x5F547E8 Offset: 0x5F547E8 VA: 0x5F547E8
	public void .ctor() { }

	// RVA: 0x5F547F0 Offset: 0x5F547F0 VA: 0x5F547F0
	private static void .cctor() { }
}
