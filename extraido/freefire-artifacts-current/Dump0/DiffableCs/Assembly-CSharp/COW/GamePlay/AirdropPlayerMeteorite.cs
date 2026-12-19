// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class AirdropPlayerMeteorite : Airdrop // TypeDefIndex: 34110
{

	// Fields
	private static readonly int DIPDKJNKKNN; // 0x0
	private static readonly int DBMCHFAHNDK; // 0x4
	private static readonly int HLHCGIBHKPF; // 0x8
	private static readonly int HHHCIKJNIEK; // 0xC
	[SerializeField]
	private BoxCollider m_MarkCollider; // 0xB8
	[SerializeField]
	private Animator m_MeteoriteAnimation; // 0xC0
	private AirdropPlayerMeteorite.BEMOOJOLDBA ELGIKLHCLIA; // 0xC8

	// Methods

	// RVA: 0x5D512D0 Offset: 0x5D512D0 VA: 0x5D512D0 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x5D5134C Offset: 0x5D5134C VA: 0x5D5134C
	public void PlayAnimation(AirdropPlayerMeteorite.BEMOOJOLDBA HKFDKOHDDEG) { }

	// RVA: 0x5D516D0 Offset: 0x5D516D0 VA: 0x5D516D0
	public void SampleGroundDestroyAnimationLastFrame() { }

	// RVA: 0x5D5183C Offset: 0x5D5183C VA: 0x5D5183C Slot: 80
	public override void OnStable() { }

	// RVA: 0x5D518D4 Offset: 0x5D518D4 VA: 0x5D518D4 Slot: 81
	public override void SyncReEnter() { }

	// RVA: 0x5D519E8 Offset: 0x5D519E8 VA: 0x5D519E8 Slot: 82
	public override void OnPoolRecycle() { }

	// RVA: 0x5D51A58 Offset: 0x5D51A58 VA: 0x5D51A58
	public void DisableMark() { }

	// RVA: 0x5D515F8 Offset: 0x5D515F8 VA: 0x5D515F8
	private bool KGIPCCNEFGC() { }

	// RVA: 0x5D5150C Offset: 0x5D5150C VA: 0x5D5150C
	private void OOKDGJDMPAK(bool FDCDCCLENBC) { }

	// RVA: 0x5D51AB4 Offset: 0x5D51AB4 VA: 0x5D51AB4
	public void .ctor() { }

	// RVA: 0x5D51B3C Offset: 0x5D51B3C VA: 0x5D51B3C
	private static void .cctor() { }

	// RVA: 0x5D51C3C Offset: 0x5D51C3C VA: 0x5D51C3C
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x5D51C44 Offset: 0x5D51C44 VA: 0x5D51C44
	public void <>iFixBaseProxy_OnStable() { }

	// RVA: 0x5D51C4C Offset: 0x5D51C4C VA: 0x5D51C4C
	public void <>iFixBaseProxy_SyncReEnter() { }

	// RVA: 0x5D51C54 Offset: 0x5D51C54 VA: 0x5D51C54
	public void <>iFixBaseProxy_OnPoolRecycle() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BEMOOJOLDBA // TypeDefIndex: 34109
{

	// Fields
	public int value__; // 0x0
	public const AirdropPlayerMeteorite.BEMOOJOLDBA Fly = 0;
	public const AirdropPlayerMeteorite.BEMOOJOLDBA Explode = 1;
	public const AirdropPlayerMeteorite.BEMOOJOLDBA GroundLoop = 2;
	public const AirdropPlayerMeteorite.BEMOOJOLDBA GroundDestroy = 3;
}
