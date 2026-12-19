// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelStrop : BaseLevelObject // TypeDefIndex: 35869
{

	// Fields
	public static float DashCameraLerpTime; // 0x0
	public Transform StartPoint; // 0x138
	public Transform EndPoint; // 0x140
	public LineRenderer StropLine; // 0x148
	public float Speed; // 0x150
	private bool MCHKFEJPNHK; // 0x154
	private bool FMPIBHAEHJN; // 0x155
	protected Collider HKBIKDJLIND; // 0x158
	private LevelStropShelf KLIPAMDIGHL; // 0x160
	private LevelStropShelf OLPOCMOLBNA; // 0x168
	private float NNGDFEADIBG; // 0x170

	// Properties
	public bool JHEIHGLAOMJ { get; set; }
	public Vector3 DBLKHBPJNBJ { get; }
	public Vector3 LLPNDBNKAGO { get; }
	public virtual int LMBNLJIDMCH { get; }
	private bool KECBLBBFKOH { get; }

	// Methods

	// RVA: 0x656C154 Offset: 0x656C154 VA: 0x656C154
	public bool get_IsUGCCreate() { }

	// RVA: 0x656C1AC Offset: 0x656C1AC VA: 0x656C1AC
	public void set_IsUGCCreate(bool JMBIHKHIHFF) { }

	// RVA: 0x656C4F8 Offset: 0x656C4F8 VA: 0x656C4F8
	public Vector3 get_StartPosition() { }

	// RVA: 0x656C558 Offset: 0x656C558 VA: 0x656C558
	public Vector3 get_EndPosition() { }

	// RVA: 0x656C5B8 Offset: 0x656C5B8 VA: 0x656C5B8 Slot: 89
	public virtual int get_NodeCount() { }

	// RVA: 0x656C610 Offset: 0x656C610 VA: 0x656C610 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x656C698 Offset: 0x656C698 VA: 0x656C698 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x656C7EC Offset: 0x656C7EC VA: 0x656C7EC Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x656C84C Offset: 0x656C84C VA: 0x656C84C
	private bool MNDEGHIGKEL() { }

	// RVA: 0x656C960 Offset: 0x656C960 VA: 0x656C960 Slot: 90
	protected virtual void HPBKMLGBFMH(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x656C9D8 Offset: 0x656C9D8 VA: 0x656C9D8 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x656C218 Offset: 0x656C218 VA: 0x656C218
	protected void MLDCCNGDFPH() { }

	// RVA: 0x656CA44 Offset: 0x656CA44 VA: 0x656CA44
	public void DisableSelf() { }

	// RVA: 0x656CAA4 Offset: 0x656CAA4 VA: 0x656CAA4
	public void UpdateLine() { }

	// RVA: 0x656CC44 Offset: 0x656CC44 VA: 0x656CC44 Slot: 91
	public virtual Vector3 GetMoveDir(int JCJINEBJOCL = 0, bool NJLFNGOPKAG = true) { }

	// RVA: 0x656CDB4 Offset: 0x656CDB4 VA: 0x656CDB4 Slot: 92
	public virtual LevelStropShelf GetStartShelf() { }

	// RVA: 0x656CFB4 Offset: 0x656CFB4 VA: 0x656CFB4 Slot: 93
	public virtual LevelStropShelf GetEndShelf() { }

	// RVA: 0x656D1B4 Offset: 0x656D1B4 VA: 0x656D1B4
	public uint GetSwtichStropId(bool NNPEINDGEGP = false) { }

	// RVA: 0x656D3E4 Offset: 0x656D3E4 VA: 0x656D3E4
	public void SetLineVisible(bool LMMICKKKMFH) { }

	// RVA: 0x656D4F4 Offset: 0x656D4F4 VA: 0x656D4F4 Slot: 94
	public virtual float GetLength(int JCJINEBJOCL = 0, bool NJLFNGOPKAG = true) { }

	// RVA: 0x656D62C Offset: 0x656D62C VA: 0x656D62C Slot: 95
	public virtual bool IsLastSegment(int JCJINEBJOCL) { }

	// RVA: 0x656D68C Offset: 0x656D68C VA: 0x656D68C Slot: 96
	public virtual Vector3 GetCurrentSegmentEnd(int JCJINEBJOCL, bool NJLFNGOPKAG) { }

	// RVA: 0x656D740 Offset: 0x656D740 VA: 0x656D740 Slot: 97
	public virtual Vector3 GetCurrentSegmentStartPosition(int JCJINEBJOCL, bool NJLFNGOPKAG, float LHLGBJPNHLI = 0) { }

	// RVA: 0x656D80C Offset: 0x656D80C VA: 0x656D80C Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x656DB48 Offset: 0x656DB48 VA: 0x656DB48
	public void SetColliderState(bool NKJBGGDEANL) { }

	// RVA: 0x656DC58 Offset: 0x656DC58 VA: 0x656DC58 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x656E54C Offset: 0x656E54C VA: 0x656E54C
	public void .ctor() { }

	// RVA: 0x656E55C Offset: 0x656E55C VA: 0x656E55C
	private static void .cctor() { }

	// RVA: 0x656E5AC Offset: 0x656E5AC VA: 0x656E5AC
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x656E5B4 Offset: 0x656E5B4 VA: 0x656E5B4
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x656E5BC Offset: 0x656E5BC VA: 0x656E5BC
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x656E5C4 Offset: 0x656E5C4 VA: 0x656E5C4
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x656E5CC Offset: 0x656E5CC VA: 0x656E5CC
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum NJKCHPEKMNH // TypeDefIndex: 35868
{

	// Fields
	public int value__; // 0x0
	public const LevelStrop.NJKCHPEKMNH GET_ON = 0;
	public const LevelStrop.NJKCHPEKMNH GET_OFF = 1;
	public const LevelStrop.NJKCHPEKMNH CREATE = 2;
	public const LevelStrop.NJKCHPEKMNH DELETE = 3;
	public const LevelStrop.NJKCHPEKMNH SWITCH = 4;
}
