// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class CommonMeshEffect : ReusableObject, IPausable, IInGameReloadSelfControlledEntity // TypeDefIndex: 13821
{

	// Fields
	public float DelayDestoryTime; // 0x48
	private bool m_Paused; // 0x4C
	private float m_GivenDelayDestoryTime; // 0x50
	private float m_StartTime; // 0x54
	private float m_UpdateTime; // 0x58
	private Animation[] m_Animations; // 0x60
	private Animator[] m_Animators; // 0x68

	// Methods

	// RVA: 0x6A2F75C Offset: 0x6A2F75C VA: 0x6A2F75C
	private void Start() { }

	// RVA: 0x6A2F844 Offset: 0x6A2F844 VA: 0x6A2F844 Slot: 4
	public override void Prepare() { }

	// RVA: 0x6A2F944 Offset: 0x6A2F944 VA: 0x6A2F944
	public void SetDelayDestoryTime(float t) { }

	// RVA: 0x6A2F9B0 Offset: 0x6A2F9B0 VA: 0x6A2F9B0
	private void OnEnable() { }

	// RVA: 0x6A2FA40 Offset: 0x6A2FA40 VA: 0x6A2FA40
	private void OnDisable() { }

	// RVA: 0x6A2FAD0 Offset: 0x6A2FAD0 VA: 0x6A2FAD0
	private void Update() { }

	// RVA: 0x6A2FB8C Offset: 0x6A2FB8C VA: 0x6A2FB8C Slot: 5
	protected override void DoRecycle() { }

	// RVA: 0x6A2FBF0 Offset: 0x6A2FBF0 VA: 0x6A2FBF0 Slot: 6
	public void Pause() { }

	// RVA: 0x6A2FC4C Offset: 0x6A2FC4C VA: 0x6A2FC4C Slot: 7
	public void Resume() { }

	// RVA: 0x6A2FCA4 Offset: 0x6A2FCA4 VA: 0x6A2FCA4 Slot: 8
	public void OnUnInitInGameReload() { }

	// RVA: 0x6A2FD04 Offset: 0x6A2FD04 VA: 0x6A2FD04
	public void .ctor() { }

	// RVA: 0x6A2FD14 Offset: 0x6A2FD14 VA: 0x6A2FD14
	public void <>iFixBaseProxy_Prepare() { }

	// RVA: 0x6A2FD1C Offset: 0x6A2FD1C VA: 0x6A2FD1C
	public void <>iFixBaseProxy_DoRecycle() { }
}
