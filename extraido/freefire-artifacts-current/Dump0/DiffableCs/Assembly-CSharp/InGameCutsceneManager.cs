// Dll : Assembly-CSharp.dll
// Namespace: 
public class InGameCutsceneManager : MonoBehaviour // TypeDefIndex: 53
{

	// Fields
	public List<InGameCutscene> m_CutsceneList; // 0x20
	private Transform KeepInSceneRoot; // 0x28
	public Action m_CurFinishCallBack; // 0x30
	public int m_CurCutsceneIndex; // 0x38

	// Methods

	// RVA: 0x1543268 Offset: 0x1543268 VA: 0x1543268
	protected void Awake() { }

	// RVA: 0x1543534 Offset: 0x1543534 VA: 0x1543534
	public void Start() { }

	// RVA: 0x15435BC Offset: 0x15435BC VA: 0x15435BC
	private void RegisterToMatchGame() { }

	// RVA: 0x1543644 Offset: 0x1543644 VA: 0x1543644 Slot: 4
	public virtual bool PlayCutscene(int index, Action OnCutsceneFinished) { }

	// RVA: 0x15437F0 Offset: 0x15437F0 VA: 0x15437F0
	public bool PlayCutscene(int index, Vector3 pos, Quaternion rot, Action OnCutsceneFinished) { }

	// RVA: 0x15439E4 Offset: 0x15439E4 VA: 0x15439E4
	public void StopCutscene(bool isCallFinishCallback = true) { }

	// RVA: 0x1543B44 Offset: 0x1543B44 VA: 0x1543B44 Slot: 5
	public virtual void ProcessCustsceneFinishOrStoped(InGameCutscene FinishedCutscene) { }

	// RVA: 0x1543E38 Offset: 0x1543E38 VA: 0x1543E38 Slot: 6
	public virtual void OnCutsceneFinish(InGameCutscene FinishedCutscene) { }

	// RVA: 0x1543F6C Offset: 0x1543F6C VA: 0x1543F6C
	public InGameCutscene LoadCutsceneAnimPrfeb(int beginIndex, int endIndex) { }

	// RVA: 0x15440B0 Offset: 0x15440B0 VA: 0x15440B0
	public void PlayCutsceneSound(int beginIndex, int endIndex) { }

	// RVA: 0x15441E4 Offset: 0x15441E4 VA: 0x15441E4
	public void .ctor() { }
}
