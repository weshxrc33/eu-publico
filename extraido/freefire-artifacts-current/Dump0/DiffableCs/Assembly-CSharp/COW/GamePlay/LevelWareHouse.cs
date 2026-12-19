// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelWareHouse : BaseLevelObject // TypeDefIndex: 35977
{

	// Fields
	private Warehouse DIJNDOBCDPG; // 0x138
	public uint m_TeamIndex; // 0x140
	private float OPAKDEEPFAO; // 0x144
	private const float OPJAELCGKHD = 5;
	public GameObject m_NormalEffect; // 0x148
	public GameObject m_DamagedEffect; // 0x150
	public GameObject m_BrokenEffect; // 0x158
	private GameObject BJMBMIMFJMB; // 0x160
	private LevelWareHouse.DFJCDGINCGE HEMMKPDFHPP; // 0x168

	// Properties
	public int KPHGGGLKECP { get; }
	public int NHPCKJECEIP { get; }

	// Methods

	// RVA: 0x65F0B88 Offset: 0x65F0B88 VA: 0x65F0B88 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x65F0C10 Offset: 0x65F0C10 VA: 0x65F0C10 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x65F0C70 Offset: 0x65F0C70 VA: 0x65F0C70
	public int get_MaxHP() { }

	// RVA: 0x65F0D88 Offset: 0x65F0D88 VA: 0x65F0D88
	public int get_CurHP() { }

	// RVA: 0x65F0EA0 Offset: 0x65F0EA0 VA: 0x65F0EA0
	public bool IsMyTeam(int HGOMLGLLBMG) { }

	// RVA: 0x65F0F0C Offset: 0x65F0F0C VA: 0x65F0F0C Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x65F1128 Offset: 0x65F1128 VA: 0x65F1128
	protected void NMAOJIFFCHK(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x65F14D0 Offset: 0x65F14D0 VA: 0x65F14D0
	private void PBOPHMPMHCG() { }

	// RVA: 0x65F1D94 Offset: 0x65F1D94 VA: 0x65F1D94
	protected void GANDEICHIED(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x65F1FE0 Offset: 0x65F1FE0 VA: 0x65F1FE0 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x65F2044 Offset: 0x65F2044 VA: 0x65F2044 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x65F214C Offset: 0x65F214C VA: 0x65F214C Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x65F2378 Offset: 0x65F2378 VA: 0x65F2378
	public void ShowInMap(bool CLKMBPNNMPL) { }

	// RVA: 0x65F24E8 Offset: 0x65F24E8 VA: 0x65F24E8 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x65F25F0 Offset: 0x65F25F0 VA: 0x65F25F0
	public void .ctor() { }

	// RVA: 0x65F25F8 Offset: 0x65F25F8 VA: 0x65F25F8
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x65F2600 Offset: 0x65F2600 VA: 0x65F2600
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x65F2608 Offset: 0x65F2608 VA: 0x65F2608
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x65F2610 Offset: 0x65F2610 VA: 0x65F2610
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x65F2618 Offset: 0x65F2618 VA: 0x65F2618
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x65F2620 Offset: 0x65F2620 VA: 0x65F2620
	public void <>iFixBaseProxy_RecycleForInGameReload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DFJCDGINCGE // TypeDefIndex: 35975
{

	// Fields
	public int value__; // 0x0
	public const LevelWareHouse.DFJCDGINCGE Warehouse_None = 0;
	public const LevelWareHouse.DFJCDGINCGE Warehouse_Normal = 1;
	public const LevelWareHouse.DFJCDGINCGE Warehouse_Damaged = 2;
	public const LevelWareHouse.DFJCDGINCGE Warehouse_Broken = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DPMPMHHOLCE // TypeDefIndex: 35976
{

	// Fields
	public int value__; // 0x0
	public const LevelWareHouse.DPMPMHHOLCE Add = 0;
	public const LevelWareHouse.DPMPMHHOLCE Destroy = 1;
}
