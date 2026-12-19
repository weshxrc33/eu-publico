// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCTimeLinePropTrack : UGCTimeLineTrackBase // TypeDefIndex: 38497
{

	// Fields
	private const int INTERP_MODE_UNSET = -1;
	private const int INTERP_MODE_STEP = 0;
	private const int INTERP_MODE_LINEAR = 1;
	private int m_PropID; // 0x54
	private string m_OwnerEntityID; // 0x58
	private DCJIINBALOC m_PropType; // 0x60
	private int m_InterpMode; // 0x68
	private bool m_Interpolatable; // 0x6C
	private bool m_ReapplyCurrentKeyFrame; // 0x6D
	private IUGCValue m_UGCSimpleValue; // 0x70

	// Methods

	// RVA: 0x700D018 Offset: 0x700D018 VA: 0x700D018
	public int GetPropID() { }

	// RVA: 0x700D078 Offset: 0x700D078 VA: 0x700D078
	public void .ctor() { }

	// RVA: 0x700D124 Offset: 0x700D124 VA: 0x700D124 Slot: 27
	public override bool Init(IUGCTimeLine timeLine, FKJIPCNKEHP res) { }

	// RVA: 0x700D350 Offset: 0x700D350 VA: 0x700D350 Slot: 28
	public override void Destroy() { }

	// RVA: 0x700D470 Offset: 0x700D470 VA: 0x700D470 Slot: 38
	public override void OnStart() { }

	// RVA: 0x700D534 Offset: 0x700D534 VA: 0x700D534
	private bool TryResolveOwner() { }

	// RVA: 0x700D8A8 Offset: 0x700D8A8 VA: 0x700D8A8 Slot: 39
	public override void OnEnd() { }

	// RVA: 0x700D908 Offset: 0x700D908 VA: 0x700D908 Slot: 41
	public override void Update() { }

	// RVA: 0x700DCD8 Offset: 0x700DCD8 VA: 0x700DCD8
	private void SetPropValue(IUGCValue ugcValue) { }

	// RVA: 0x700DAF8 Offset: 0x700DAF8 VA: 0x700DAF8
	private void SlowGoToTime() { }

	// RVA: 0x700E4E8 Offset: 0x700E4E8 VA: 0x700E4E8 Slot: 42
	protected override void OnKeyFrameEnter(KIBACJOLFED keyFrameData) { }

	// RVA: 0x700D9EC Offset: 0x700D9EC VA: 0x700D9EC
	private void ApplyKeyFrameValue(KIBACJOLFED keyFrameData) { }

	// RVA: 0x700E608 Offset: 0x700E608 VA: 0x700E608
	public bool <>iFixBaseProxy_Init(IUGCTimeLine P0, FKJIPCNKEHP P1) { }

	// RVA: 0x700E60C Offset: 0x700E60C VA: 0x700E60C
	public void <>iFixBaseProxy_Destroy() { }

	// RVA: 0x700E610 Offset: 0x700E610 VA: 0x700E610
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x700E680 Offset: 0x700E680 VA: 0x700E680
	public void <>iFixBaseProxy_OnEnd() { }

	// RVA: 0x700E684 Offset: 0x700E684 VA: 0x700E684
	public void <>iFixBaseProxy_Update() { }

	// RVA: 0x700E688 Offset: 0x700E688 VA: 0x700E688
	public void <>iFixBaseProxy_OnKeyFrameEnter(KIBACJOLFED P0) { }
}
