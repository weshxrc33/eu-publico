// Dll : Assembly-CSharp.dll
// Namespace: 
public class InGameCutscene : MonoBehaviour // TypeDefIndex: 52
{

	// Fields
	public bool IsLoop; // 0x20
	public float m_TotalTime; // 0x24
	public Animator TimeLineAnimator; // 0x28
	public bool IsUseCutsceneCamera; // 0x30
	public bool m_IsHideHUD; // 0x31
	public GameObject m_AnimPrefab; // 0x38
	public bool m_IsFinishDestory; // 0x40
	public List<GameObject> m_GameObjectKeepInScene; // 0x48
	[Header("BlackMaskConfig-------------------")]
	public List<BlackMaskConfig> m_BlackMaskConfig; // 0x50
	[Header("DynaimcloadAnimPrefeb-------------------")]
	public string AnimPrefebResourceID; // 0x58
	[Header("DynaimcSoundResourceID-------------------")]
	public string SoundResourceID; // 0x60
	public InGameCutscene.OnFinished deleg_OnFinished; // 0x68
	private bool m_HasBegun; // 0x70
	private float m_BeginPlayTime; // 0x74
	private UICutsceneBlackMask m_BlackMaskUI; // 0x78
	private int curBlackMaskIndex; // 0x80

	// Methods

	// RVA: 0x1541BEC Offset: 0x1541BEC VA: 0x1541BEC
	private void Awake() { }

	// RVA: 0x1541C6C Offset: 0x1541C6C VA: 0x1541C6C
	public void LoadAnimPrefeb() { }

	// RVA: 0x1541F8C Offset: 0x1541F8C VA: 0x1541F8C
	public void PlaySound() { }

	// RVA: 0x154211C Offset: 0x154211C VA: 0x154211C
	public void UnLoadAnimPrefeb() { }

	// RVA: 0x154225C Offset: 0x154225C VA: 0x154225C
	private void OnDestroy() { }

	// RVA: 0x1542260 Offset: 0x1542260 VA: 0x1542260
	public void PlayCutscene() { }

	// RVA: 0x15422A4 Offset: 0x15422A4 VA: 0x15422A4
	private void ReCalculateCutsceneTime() { }

	// RVA: 0x154270C Offset: 0x154270C VA: 0x154270C
	public void OnCutsceneFinish() { }

	// RVA: 0x1542750 Offset: 0x1542750 VA: 0x1542750
	public void StopCutscene() { }

	// RVA: 0x1542AB8 Offset: 0x1542AB8 VA: 0x1542AB8
	private void Update() { }

	// RVA: 0x15424E0 Offset: 0x15424E0 VA: 0x15424E0
	private void OnCutsceneBegin() { }

	// RVA: 0x15429BC Offset: 0x15429BC VA: 0x15429BC
	private void NotifyLocalplayerInCutscene(bool isInCutscene) { }

	// RVA: 0x1542B40 Offset: 0x1542B40 VA: 0x1542B40 Slot: 4
	public virtual void UpdateBlackMask() { }

	// RVA: 0x1542D6C Offset: 0x1542D6C VA: 0x1542D6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnFinished : MulticastDelegate // TypeDefIndex: 51
{

	// Methods

	// RVA: 0x15430D4 Offset: 0x15430D4 VA: 0x15430D4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x15431F8 Offset: 0x15431F8 VA: 0x15431F8 Slot: 13
	public virtual void Invoke(InGameCutscene cutscene);

	// RVA: 0x154320C Offset: 0x154320C VA: 0x154320C Slot: 14
	public virtual IAsyncResult BeginInvoke(InGameCutscene cutscene, AsyncCallback callback, object object);

	// RVA: 0x154325C Offset: 0x154325C VA: 0x154325C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
