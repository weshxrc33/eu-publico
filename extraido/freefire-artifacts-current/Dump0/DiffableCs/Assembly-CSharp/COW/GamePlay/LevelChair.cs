// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelChair : BaseLevelObject // TypeDefIndex: 35413
{

	// Fields
	public Transform OnSeatPosition; // 0x138
	public Transform JumpOffPosition; // 0x140
	public AnimRef SittingAnimation; // 0x148
	public AnimRef SittingAnimationFemale; // 0x150
	public uint ChairModelID; // 0x158
	public LevelChair.DIIAAJMPMNN LevelChairType; // 0x15C
	protected HMGPJFPFGNN ECPPOCKABPH; // 0x160
	protected HMGPJFPFGNN ELBCEEHEDJG; // 0x178
	private const float FOPICHOGGML = 0.8;
	private const float KFGIICAALJD = 1.8;
	private static readonly Collider[] NLOBHDPOELF; // 0x0

	// Methods

	// RVA: 0x627744C Offset: 0x627744C VA: 0x627744C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x62774D4 Offset: 0x62774D4 VA: 0x62774D4 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x6277690 Offset: 0x6277690 VA: 0x6277690
	public bool HasPlayerOnSeat() { }

	// RVA: 0x6277778 Offset: 0x6277778 VA: 0x6277778
	public bool CanGetOn() { }

	// RVA: 0x6277B1C Offset: 0x6277B1C VA: 0x6277B1C
	public Vector3 GetOnSeatPosition() { }

	// RVA: 0x6277BF4 Offset: 0x6277BF4 VA: 0x6277BF4
	public Vector3 GetOnSeatForward() { }

	// RVA: 0x6277CD4 Offset: 0x6277CD4 VA: 0x6277CD4
	public Vector3 GetOffPosition() { }

	// RVA: 0x6277DFC Offset: 0x6277DFC VA: 0x6277DFC Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x627880C Offset: 0x627880C VA: 0x627880C Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6278170 Offset: 0x6278170 VA: 0x6278170
	private bool BFIBIKHGELM(Player EBJFCDMDKEM) { }

	// RVA: 0x62777F4 Offset: 0x62777F4 VA: 0x62777F4
	private bool IILAJOBPFFC() { }

	// RVA: 0x6278A78 Offset: 0x6278A78 VA: 0x6278A78
	internal void JEPHGLNFLNA(Player EBJFCDMDKEM) { }

	// RVA: 0x6278350 Offset: 0x6278350 VA: 0x6278350
	private void JDIMOJFPHPM(Player EBJFCDMDKEM, bool FLNAOCMEAMO) { }

	// RVA: 0x6278D08 Offset: 0x6278D08 VA: 0x6278D08
	internal void CFLEMNBICDL(Player EBJFCDMDKEM, bool IBMGBFJHMAH) { }

	// RVA: 0x6278AE8 Offset: 0x6278AE8 VA: 0x6278AE8
	private void OIOEHMDGIKC(Player EBJFCDMDKEM, bool FLNAOCMEAMO) { }

	// RVA: 0x6278E10 Offset: 0x6278E10 VA: 0x6278E10 Slot: 64
	public override bool CreateDynamicallyForUGC(string GFHCKJJNHMI) { }

	// RVA: 0x6278E88 Offset: 0x6278E88 VA: 0x6278E88
	public void .ctor() { }

	// RVA: 0x6278F1C Offset: 0x6278F1C VA: 0x6278F1C
	private static void .cctor() { }

	// RVA: 0x6278F94 Offset: 0x6278F94 VA: 0x6278F94
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x6278F9C Offset: 0x6278F9C VA: 0x6278F9C
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x6278FA4 Offset: 0x6278FA4 VA: 0x6278FA4
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x6278FAC Offset: 0x6278FAC VA: 0x6278FAC
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DIIAAJMPMNN // TypeDefIndex: 35411
{

	// Fields
	public int value__; // 0x0
	public const LevelChair.DIIAAJMPMNN Chair = 0;
	public const LevelChair.DIIAAJMPMNN Horse = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DCPBCHOHCBL // TypeDefIndex: 35412
{

	// Fields
	public int value__; // 0x0
	public const LevelChair.DCPBCHOHCBL CREATE = 0;
	public const LevelChair.DCPBCHOHCBL GET_ON = 1;
	public const LevelChair.DCPBCHOHCBL GET_OFF = 2;
}
