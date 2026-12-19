// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[RequireComponent]
[AddComponentMenu("NGUI/UI/Sprite Animation")]
public class UISpriteAnimation : MonoBehaviour // TypeDefIndex: 41809
{

	// Fields
	public int frameIndex; // 0x20
	[HideInInspector]
	[SerializeField]
	protected int mFPS; // 0x24
	[SerializeField]
	[HideInInspector]
	protected string mPrefix; // 0x28
	[HideInInspector]
	[SerializeField]
	protected bool mLoop; // 0x30
	[HideInInspector]
	[SerializeField]
	protected bool mSnap; // 0x31
	protected UISprite mSprite; // 0x38
	protected float mDelta; // 0x40
	protected bool mActive; // 0x44
	protected List<string> mSpriteNames; // 0x48

	// Properties
	public int frames { get; }
	public int framesPerSecond { get; set; }
	public string namePrefix { get; set; }
	public bool loop { get; set; }
	public bool snap { get; set; }
	public bool isPlaying { get; }

	// Methods

	// RVA: 0x13F7F44 Offset: 0x13F7F44 VA: 0x13F7F44
	public int get_frames() { }

	// RVA: 0x13F7F90 Offset: 0x13F7F90 VA: 0x13F7F90
	public int get_framesPerSecond() { }

	// RVA: 0x13F7F98 Offset: 0x13F7F98 VA: 0x13F7F98
	public void set_framesPerSecond(int value) { }

	// RVA: 0x13F7FA0 Offset: 0x13F7FA0 VA: 0x13F7FA0
	public string get_namePrefix() { }

	// RVA: 0x13F7FA8 Offset: 0x13F7FA8 VA: 0x13F7FA8
	public void set_namePrefix(string value) { }

	// RVA: 0x13F8324 Offset: 0x13F8324 VA: 0x13F8324
	public bool get_loop() { }

	// RVA: 0x13F832C Offset: 0x13F832C VA: 0x13F832C
	public void set_loop(bool value) { }

	// RVA: 0x13F8334 Offset: 0x13F8334 VA: 0x13F8334
	public bool get_snap() { }

	// RVA: 0x13F833C Offset: 0x13F833C VA: 0x13F833C
	public void set_snap(bool value) { }

	// RVA: 0x13F8344 Offset: 0x13F8344 VA: 0x13F8344
	public bool get_isPlaying() { }

	// RVA: 0x13F834C Offset: 0x13F834C VA: 0x13F834C Slot: 4
	protected virtual void Start() { }

	// RVA: 0x13F8350 Offset: 0x13F8350 VA: 0x13F8350 Slot: 5
	protected virtual void Update() { }

	// RVA: 0x13F8008 Offset: 0x13F8008 VA: 0x13F8008
	public void RebuildSpriteList() { }

	// RVA: 0x13F8508 Offset: 0x13F8508 VA: 0x13F8508
	public void Play() { }

	// RVA: 0x13F8514 Offset: 0x13F8514 VA: 0x13F8514
	public void Pause() { }

	// RVA: 0x13F851C Offset: 0x13F851C VA: 0x13F851C
	public void ResetToBeginning() { }

	// RVA: 0x13F8648 Offset: 0x13F8648 VA: 0x13F8648
	public void .ctor() { }
}
