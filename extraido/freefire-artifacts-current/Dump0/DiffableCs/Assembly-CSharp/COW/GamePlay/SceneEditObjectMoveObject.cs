// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class SceneEditObjectMoveObject : SceneEditObjectAttrBase // TypeDefIndex: 37421
{

	// Fields
	private uint BGDCPFCJNOD; // 0x2C
	private UGCLevelMotionPlatform CFAKKGPEAOG; // 0x30
	private bool AMAJAIKKNGK; // 0x38
	[Obsolete]
	public bool MotionEditMode; // 0x39
	[Obsolete]
	public uint MotionValue; // 0x3C
	public int MotionType; // 0x40
	public int MotionValueX; // 0x44
	public int MotionValueY; // 0x48
	public int MotionValueZ; // 0x4C
	public int MotionTime; // 0x50
	public int StayTime; // 0x54
	public bool IsReset; // 0x58
	public bool MotionCustomized; // 0x59

	// Properties
	public uint FHMHEIPBJLB { get; set; }
	private UGCLevelMotionPlatform BGMHDIIAEIK { get; }

	// Methods

	// RVA: 0x6BE2B90 Offset: 0x6BE2B90 VA: 0x6BE2B90
	public uint get_MoveCSVCoinfigID() { }

	// RVA: 0x6BE2BF0 Offset: 0x6BE2BF0 VA: 0x6BE2BF0
	public void set_MoveCSVCoinfigID(uint JMBIHKHIHFF) { }

	// RVA: 0x6BE2E9C Offset: 0x6BE2E9C VA: 0x6BE2E9C
	private UGCLevelMotionPlatform NNGPDLKPLIF() { }

	// RVA: 0x6BE2FB4 Offset: 0x6BE2FB4 VA: 0x6BE2FB4 Slot: 4
	public override void OnAddCrosshair() { }

	// RVA: 0x6BE3188 Offset: 0x6BE3188 VA: 0x6BE3188 Slot: 6
	public override void OnPutDown() { }

	// RVA: 0x6BE304C Offset: 0x6BE304C VA: 0x6BE304C
	private UGCMoveObjectMoveTemplateData LDAEDCFDJLO() { }

	// RVA: 0x6BE3288 Offset: 0x6BE3288 VA: 0x6BE3288 Slot: 5
	public override void OnSelected(bool GPMPIPIJMBG) { }

	// RVA: 0x6BE3360 Offset: 0x6BE3360 VA: 0x6BE3360 Slot: 8
	public override void ApplyDataStoreToSceneEditObj(long EDMONDBALIM, UGCSimpleValue JMBIHKHIHFF, bool PPPFLLJKPLL = true) { }

	// RVA: 0x6BE3524 Offset: 0x6BE3524 VA: 0x6BE3524
	public void .ctor() { }

	// RVA: 0x6BE3538 Offset: 0x6BE3538 VA: 0x6BE3538
	public void <>iFixBaseProxy_OnAddCrosshair() { }

	// RVA: 0x6BE3540 Offset: 0x6BE3540 VA: 0x6BE3540
	public void <>iFixBaseProxy_OnPutDown() { }

	// RVA: 0x6BE3548 Offset: 0x6BE3548 VA: 0x6BE3548
	public void <>iFixBaseProxy_OnSelected(bool P0) { }

	// RVA: 0x6BE3550 Offset: 0x6BE3550 VA: 0x6BE3550
	public void <>iFixBaseProxy_ApplyDataStoreToSceneEditObj(long P0, UGCSimpleValue P1, bool P2) { }
}
