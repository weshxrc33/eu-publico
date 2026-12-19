// Dll : Assembly-CSharp.dll
// Namespace: 
public class AnimatorsRandomAnimController : MonoBehaviour // TypeDefIndex: 38
{

	// Fields
	[HideInInspector]
	public bool bEnableRamdomAnim; // 0x20
	[HideInInspector]
	public string endAnimKey; // 0x28
	public List<Animator> animators; // 0x30
	private int animatorsCount; // 0x38
	public List<string> keyNames; // 0x40
	private int keyNamesCout; // 0x48
	public List<float> animTimes; // 0x50
	private List<float> animTimers; // 0x58
	private bool isPlayingAnim; // 0x60
	private int animIDPlaying; // 0x64
	[HideInInspector]
	public float idleTimeMin; // 0x68
	[HideInInspector]
	public float idleTimeMax; // 0x6C
	private List<float> idleTimes; // 0x70
	private List<float> idleTimers; // 0x78
	[HideInInspector]
	public bool foldAnims; // 0x80

	// Methods

	// RVA: 0x153D7FC Offset: 0x153D7FC VA: 0x153D7FC
	private void Start() { }

	// RVA: 0x153DAD8 Offset: 0x153DAD8 VA: 0x153DAD8
	public void Update() { }

	// RVA: 0x153DF94 Offset: 0x153DF94 VA: 0x153DF94
	public void .ctor() { }
}
