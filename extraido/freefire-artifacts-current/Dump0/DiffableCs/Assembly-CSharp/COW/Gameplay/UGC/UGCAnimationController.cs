// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class UGCAnimationController : IUGCAnimationController // TypeDefIndex: 32857
{

	// Fields
	private UGCAnimationControllerSingle m_singlePlayer; // 0x10
	private UGCAnimationControllerComplex m_complexPlayer; // 0x18
	private UGCResAnimationController m_curRes; // 0x20
	private bool m_curResOwnedRef; // 0x28
	private bool m_useSingleController; // 0x29
	private Animation m_cacheAnimation; // 0x30
	private Animator m_cacheAnimator; // 0x38
	private GameObject m_animOwnerObjSelByRes; // 0x40
	private UGCPlayerBridge m_playerBridge; // 0x48
	private bool m_isInited; // 0x50
	private string m_cacheEntityID; // 0x58
	private string m_cacheACResUUID; // 0x60
	private UGCAnimationController.CachePlayStateInfo m_cachePlayState; // 0x68

	// Properties
	public UGCAnimationControllerComplex ComplexPlayer { get; }

	// Methods

	// RVA: 0x576F614 Offset: 0x576F614 VA: 0x576F614
	public UGCAnimationControllerComplex get_ComplexPlayer() { }

	// RVA: 0x576F66C Offset: 0x576F66C VA: 0x576F66C
	public void SetPlayerBridge(UGCPlayerBridge playerBridge) { }

	// RVA: 0x576F6DC Offset: 0x576F6DC VA: 0x576F6DC
	private void onComplexPlayerInited() { }

	// RVA: 0x576F748 Offset: 0x576F748 VA: 0x576F748
	private bool validAnimObject(GameObject animObj, out Animator animator, out Animation animation) { }

	// RVA: 0x576FA28 Offset: 0x576FA28 VA: 0x576FA28
	private void switchAnimationOrAnimator(GameObject animObj, bool isUseAnimator) { }

	// RVA: 0x576FBD0 Offset: 0x576FBD0 VA: 0x576FBD0
	private void tryInitImplController(bool canUseEmptyRes = false) { }

	// RVA: 0x5770750 Offset: 0x5770750 VA: 0x5770750
	public Animation tryGetAnimation(GameObject obj) { }

	// RVA: 0x5770898 Offset: 0x5770898 VA: 0x5770898
	public Animator tryGetAnimator(GameObject obj) { }

	// RVA: 0x5770490 Offset: 0x5770490 VA: 0x5770490 Slot: 4
	public void SetAttachEntityID(string entityID) { }

	// RVA: 0x5770A48 Offset: 0x5770A48 VA: 0x5770A48 Slot: 5
	public void LoadControllerByResUUID(string resUUID) { }

	// RVA: 0x5770D00 Offset: 0x5770D00 VA: 0x5770D00
	public void Clean() { }

	// RVA: 0x5770D98 Offset: 0x5770D98 VA: 0x5770D98
	private void ReleaseCurrentRes() { }

	// RVA: 0x5770EA0 Offset: 0x5770EA0 VA: 0x5770EA0
	private void onACResChanged(UGCResource res) { }

	// RVA: 0x5770C2C Offset: 0x5770C2C VA: 0x5770C2C
	public void LoadEmptyController() { }

	// RVA: 0x5770FDC Offset: 0x5770FDC VA: 0x5770FDC Slot: 6
	public void AttachAnimation(Animation ani) { }

	// RVA: 0x5771060 Offset: 0x5771060 VA: 0x5771060
	public void InitWithAnimatorOrAnimation(GameObject obj) { }

	// RVA: 0x57711C0 Offset: 0x57711C0 VA: 0x57711C0
	public bool InitWithAnimation(Animation ani) { }

	// RVA: 0x577124C Offset: 0x577124C VA: 0x577124C
	public bool InitWithAnimator(Animator ani) { }

	// RVA: 0x57712D0 Offset: 0x57712D0 VA: 0x57712D0
	public void InitWithResourceAndGameObject(GameObject aniObj, bool canUseEmptyRes = false) { }

	// RVA: 0x57713DC Offset: 0x57713DC VA: 0x57713DC
	public void InitOrReattachAnimObject(GameObject aniObj, bool canUseEmptyRes = false) { }

	// RVA: 0x577171C Offset: 0x577171C VA: 0x577171C
	public bool IsAnimationStateOriginLoop(string stateName) { }

	// RVA: 0x5770570 Offset: 0x5770570 VA: 0x5770570 Slot: 7
	public void SyncAnimationState(string stateName, float currentStateSpeed, bool isStateLoop, string currentClipName, float currentClipProgress, bool isClipLoop, float currentClipSpeed) { }

	// RVA: 0x5771A38 Offset: 0x5771A38 VA: 0x5771A38 Slot: 8
	public void SyncClipSpeed(string stateName, string currentClipName, float currentClipProgress, float currentClipSpeed, float currentStateSpeed) { }

	// RVA: 0x5771C88 Offset: 0x5771C88 VA: 0x5771C88 Slot: 9
	public void SyncClipLoop(string stateName, float currentStateSpeed, bool isStateLoop, string currentClipName, float currentClipProgress, bool isClipLoop, float currentClipSpeed) { }

	// RVA: 0x5771F2C Offset: 0x5771F2C VA: 0x5771F2C Slot: 10
	public void SyncStateLoop(string stateName, float currentStateSpeed, bool isStateLoop, string currentClipName, float currentClipProgress, bool isClipLoop, float currentClipSpeed) { }

	// RVA: 0x57721D0 Offset: 0x57721D0 VA: 0x57721D0 Slot: 11
	public void Update(float deltaTime) { }

	// RVA: 0x57722E8 Offset: 0x57722E8 VA: 0x57722E8
	public void PlayClientCustomClip(AnimationClip clip, bool isLoop) { }

	// RVA: 0x5772778 Offset: 0x5772778 VA: 0x5772778
	public void PlayClientCustomRes(UGCResAnimationClip resObj, bool isLoop) { }

	// RVA: 0x57728E0 Offset: 0x57728E0 VA: 0x57728E0
	public void StopClientCustomClip() { }

	// RVA: 0x57729FC Offset: 0x57729FC VA: 0x57729FC
	public void PauseClientCustomClip() { }

	// RVA: 0x5772BB0 Offset: 0x5772BB0 VA: 0x5772BB0
	public void ResumeClientCustomClip() { }

	// RVA: 0x5772D64 Offset: 0x5772D64 VA: 0x5772D64
	public void ResetClientCustomClip() { }

	// RVA: 0x5772F18 Offset: 0x5772F18 VA: 0x5772F18
	public void PauseCurrentAnimation(bool isPause) { }

	// RVA: 0x577308C Offset: 0x577308C VA: 0x577308C
	public void StopAnimation(List<int> bodyIndexes) { }

	// RVA: 0x577328C Offset: 0x577328C VA: 0x577328C
	public void PauseAnimation(List<int> bodyIndexes) { }

	// RVA: 0x57734A0 Offset: 0x57734A0 VA: 0x57734A0
	public void ResumeAnimation(List<int> bodyIndexes) { }

	// RVA: 0x57736B4 Offset: 0x57736B4 VA: 0x57736B4
	public void ResetAnimation(List<int> bodyIndexes) { }

	// RVA: 0x57738C8 Offset: 0x57738C8 VA: 0x57738C8
	public void SetBodyPartWeight(string partName, float weight) { }

	// RVA: 0x5773BD0 Offset: 0x5773BD0 VA: 0x5773BD0
	public void StopAnimationState(string stateName) { }

	// RVA: 0x5773F24 Offset: 0x5773F24 VA: 0x5773F24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CachePlayStateInfo // TypeDefIndex: 32855
{

	// Fields
	public int cacheType; // 0x10
	public string stateName; // 0x18
	public float speed; // 0x20
	public bool overrideLoop; // 0x24
	public bool isLoop; // 0x25
	public float currentStateSpeed; // 0x28
	public bool isStateLoop; // 0x2C
	public string currentClipName; // 0x30
	public float currentClipProgress; // 0x38
	public bool isClipLoop; // 0x3C
	public float currentClipSpeed; // 0x40

	// Methods

	// RVA: 0x5771A30 Offset: 0x5771A30 VA: 0x5771A30
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 32856
{

	// Fields
	public UGCAnimationController <>4__this; // 0x10
	public string resUUID; // 0x18

	// Methods

	// RVA: 0x5770C24 Offset: 0x5770C24 VA: 0x5770C24
	public void .ctor() { }

	// RVA: 0x5773F2C Offset: 0x5773F2C VA: 0x5773F2C
	internal void <LoadControllerByResUUID>b__0(bool succ, UGCResAnimationController resObj) { }
}
