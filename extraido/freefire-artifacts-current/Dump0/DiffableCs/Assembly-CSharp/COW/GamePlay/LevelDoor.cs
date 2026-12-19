// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelDoor : BaseLevelObject // TypeDefIndex: 35469
{

	// Fields
	public LevelDoor.KEAIBBELIGF OpenAxis; // 0x138
	public Transform m_DoorObjectTF; // 0x140
	public float ANGLE; // 0x148
	public float RotAngleSpeed; // 0x14C
	public uint InitHealth; // 0x150
	[HideInInspector]
	public int CostCoin; // 0x154
	private Vector3 ODLHJNAOCND; // 0x158
	private bool CKDABINOBFB; // 0x164
	private Quaternion BONMFCFKMMC; // 0x168
	private Quaternion NHJHKJHJADK; // 0x178
	private Quaternion FJGODHBIJIG; // 0x188
	private float BFLNJLIJPAF; // 0x198
	private float JFNJLJIJGOK; // 0x19C
	private OMDOLGHHCIC DBAJKPFAMKG; // 0x1A0

	// Properties
	public bool IGPLJIMHENC { get; set; }
	public uint HEBBOALKDEH { get; set; }

	// Methods

	// RVA: 0x6390474 Offset: 0x6390474 VA: 0x6390474 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x63905EC Offset: 0x63905EC VA: 0x63905EC Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6390AA4 Offset: 0x6390AA4 VA: 0x6390AA4
	private void JAIOGLKDLJO(bool LMMICKKKMFH) { }

	// RVA: 0x6391250 Offset: 0x6391250 VA: 0x6391250 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6390CB8 Offset: 0x6390CB8 VA: 0x6390CB8
	private void MDBOPGPNLAE(float LFEABBGAGJF) { }

	// RVA: 0x6390FEC Offset: 0x6390FEC VA: 0x6390FEC
	private void EJOHMJGMENA() { }

	// RVA: 0x6390D6C Offset: 0x6390D6C VA: 0x6390D6C
	private void HDKHOANAPBJ() { }

	// RVA: 0x6391370 Offset: 0x6391370 VA: 0x6391370
	public bool IsMoving() { }

	// RVA: 0x63913C8 Offset: 0x63913C8 VA: 0x63913C8 Slot: 78
	public override void TakeDamage(int PFLFKDEKGKC) { }

	// RVA: 0x63917F4 Offset: 0x63917F4 VA: 0x63917F4
	private void BKKFOFEPAIF() { }

	// RVA: 0x6391B80 Offset: 0x6391B80 VA: 0x6391B80
	private void AIMFIABMPOG(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x6390810 Offset: 0x6390810 VA: 0x6390810
	public bool IsAlive() { }

	// RVA: 0x6391E8C Offset: 0x6391E8C VA: 0x6391E8C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x639087C Offset: 0x639087C VA: 0x639087C
	public bool get_IsOpened() { }

	// RVA: 0x6390988 Offset: 0x6390988 VA: 0x6390988
	public void set_IsOpened(bool JMBIHKHIHFF) { }

	// RVA: 0x63915C4 Offset: 0x63915C4 VA: 0x63915C4
	public uint get_Health() { }

	// RVA: 0x63916D8 Offset: 0x63916D8 VA: 0x63916D8
	public void set_Health(uint JMBIHKHIHFF) { }

	// RVA: 0x6391F14 Offset: 0x6391F14 VA: 0x6391F14 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x6392134 Offset: 0x6392134 VA: 0x6392134 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x6392194 Offset: 0x6392194 VA: 0x6392194 Slot: 89
	protected virtual void PKJFKOGMKKO(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x6392214 Offset: 0x6392214 VA: 0x6392214 Slot: 90
	protected virtual void HIPKBINIIFK(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x63922A4 Offset: 0x63922A4 VA: 0x63922A4
	public void .ctor() { }

	// RVA: 0x6392370 Offset: 0x6392370 VA: 0x6392370
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x6392378 Offset: 0x6392378 VA: 0x6392378
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x6392380 Offset: 0x6392380 VA: 0x6392380
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x6392388 Offset: 0x6392388 VA: 0x6392388
	public void <>iFixBaseProxy_TakeDamage(int P0) { }

	// RVA: 0x6392390 Offset: 0x6392390 VA: 0x6392390
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x6392398 Offset: 0x6392398 VA: 0x6392398
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum KEAIBBELIGF // TypeDefIndex: 35468
{

	// Fields
	public int value__; // 0x0
	public const LevelDoor.KEAIBBELIGF Door_X = 0;
	public const LevelDoor.KEAIBBELIGF Door_Y = 1;
	public const LevelDoor.KEAIBBELIGF Door_Z = 2;
}
