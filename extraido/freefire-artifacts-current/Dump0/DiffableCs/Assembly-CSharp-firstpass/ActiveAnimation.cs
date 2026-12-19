// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Internal/Active Animation")]
public class ActiveAnimation : MonoBehaviour // TypeDefIndex: 41604
{

	// Fields
	public static ActiveAnimation current; // 0x0
	public List<EventDelegate> onFinished; // 0x20
	[HideInInspector]
	public GameObject eventReceiver; // 0x28
	[HideInInspector]
	public string callWhenFinished; // 0x30
	private Animation mAnim; // 0x38
	private Direction mLastDirection; // 0x40
	private Direction mDisableDirection; // 0x44
	private bool mNotify; // 0x48
	private Animator mAnimator; // 0x50
	private string mClip; // 0x58

	// Properties
	private float playbackTime { get; }
	public bool isPlaying { get; }

	// Methods

	// RVA: 0x14AFE6C Offset: 0x14AFE6C VA: 0x14AFE6C
	private float get_playbackTime() { }

	// RVA: 0x14AFED8 Offset: 0x14AFED8 VA: 0x14AFED8
	public bool get_isPlaying() { }

	// RVA: 0x14ACA90 Offset: 0x14ACA90 VA: 0x14ACA90
	public void Finish() { }

	// RVA: 0x14B0484 Offset: 0x14B0484 VA: 0x14B0484
	public void Reset() { }

	// RVA: 0x14B088C Offset: 0x14B088C VA: 0x14B088C
	private void Start() { }

	// RVA: 0x14B099C Offset: 0x14B099C VA: 0x14B099C
	private void Update() { }

	// RVA: 0x14B1050 Offset: 0x14B1050 VA: 0x14B1050
	private void Play(string clipName, Direction playDirection) { }

	// RVA: 0x14ACEC0 Offset: 0x14ACEC0 VA: 0x14ACEC0
	public static ActiveAnimation Play(Animation anim, string clipName, Direction playDirection, EnableCondition enableBeforePlay, DisableCondition disableCondition) { }

	// RVA: 0x14B16F8 Offset: 0x14B16F8 VA: 0x14B16F8
	public static ActiveAnimation Play(Animation anim, string clipName, Direction playDirection) { }

	// RVA: 0x14B1704 Offset: 0x14B1704 VA: 0x14B1704
	public static ActiveAnimation Play(Animation anim, Direction playDirection) { }

	// RVA: 0x14AC6B4 Offset: 0x14AC6B4 VA: 0x14AC6B4
	public static ActiveAnimation Play(Animator anim, string clipName, Direction playDirection, EnableCondition enableBeforePlay, DisableCondition disableCondition) { }

	// RVA: 0x14B1718 Offset: 0x14B1718 VA: 0x14B1718
	public void .ctor() { }
}
