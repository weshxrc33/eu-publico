// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelReviveTower : BaseLevelObject // TypeDefIndex: 35820
{

	// Fields
	private float JMAFJEPBAIB; // 0x138
	private bool FBOOKPBNPDB; // 0x13C
	public GameObject m_LigthenEffect; // 0x140
	public GameObject m_BannedEffect; // 0x148
	public GameObject m_Shield; // 0x150
	public Collider m_PlayerTrigger; // 0x158
	public Vector3 m_LineStartOffset; // 0x160
	public Vector3 m_LineEndOffset; // 0x16C
	public LineRenderer[] m_LinkLineRenders; // 0x178

	// Properties
	public bool HFEPOLKGOOC { get; }
	public bool DODKJFNMACM { get; }

	// Methods

	// RVA: 0x6540958 Offset: 0x6540958 VA: 0x6540958
	public bool get_IsBanned() { }

	// RVA: 0x6540A5C Offset: 0x6540A5C VA: 0x6540A5C
	public bool get_IsLighten() { }

	// RVA: 0x6540BBC Offset: 0x6540BBC VA: 0x6540BBC Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6540C44 Offset: 0x6540C44 VA: 0x6540C44 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x6540D3C Offset: 0x6540D3C VA: 0x6540D3C Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x6541020 Offset: 0x6541020 VA: 0x6541020 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x6541080 Offset: 0x6541080 VA: 0x6541080
	protected void KGJLOKKKJCL(uint EPFIBCFCEIM, uint MIGJDKNOKIF) { }

	// RVA: 0x65413BC Offset: 0x65413BC VA: 0x65413BC
	protected void AFJKHJNPOKM(int DHIFAMDEDEO, int LNHFAINNBNC) { }

	// RVA: 0x65414BC Offset: 0x65414BC VA: 0x65414BC
	private void DNKMJPCJCAJ(bool GMNELJMAGLE, bool PPOMOKLLNJA) { }

	// RVA: 0x65415B0 Offset: 0x65415B0 VA: 0x65415B0 Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x65416A8 Offset: 0x65416A8 VA: 0x65416A8 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6541868 Offset: 0x6541868 VA: 0x6541868
	private void HNADBEDCIFI(Vector3 MOJEKDFLCNF, bool OBPJKDAPJGF) { }

	// RVA: 0x6541A18 Offset: 0x6541A18 VA: 0x6541A18
	private void Update() { }

	// RVA: 0x6541AB0 Offset: 0x6541AB0 VA: 0x6541AB0
	public void .ctor() { }

	// RVA: 0x6541AB8 Offset: 0x6541AB8 VA: 0x6541AB8
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x6541AC0 Offset: 0x6541AC0 VA: 0x6541AC0
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x6541AC8 Offset: 0x6541AC8 VA: 0x6541AC8
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x6541AD0 Offset: 0x6541AD0 VA: 0x6541AD0
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x6541AD8 Offset: 0x6541AD8 VA: 0x6541AD8
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ICOIEGOLEJH // TypeDefIndex: 35819
{

	// Fields
	public int value__; // 0x0
	public const LevelReviveTower.ICOIEGOLEJH UpdateLinkInfo = 0;
}
