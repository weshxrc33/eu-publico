// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_IconFlyCell // TypeDefIndex: 19595
{

	// Fields
	private GameObject gameObject; // 0x10
	private UISprite sprite; // 0x18
	private Transform transform; // 0x20
	protected string mIconName; // 0x28
	protected Vector3 mStartPos; // 0x30
	protected Vector3 mEndPos; // 0x3C
	protected float mSpeed; // 0x48
	protected Vector3 mMiddlePoint; // 0x4C
	protected float mTime; // 0x58
	protected int mMinTryMove; // 0x5C
	protected bool mPlayAnimation; // 0x60
	protected ulong mEndTimeStamp; // 0x68
	private Action<UIHUDUGC_IconFlyCell> m_PlayEndCall; // 0x70

	// Properties
	public ulong EndTimeStamp { get; }

	// Methods

	// RVA: 0x2C59CDC Offset: 0x2C59CDC VA: 0x2C59CDC
	public ulong get_EndTimeStamp() { }

	// RVA: 0x2C59D3C Offset: 0x2C59D3C VA: 0x2C59D3C
	public void .ctor(int depth = 0) { }

	// RVA: 0x2C59E50 Offset: 0x2C59E50 VA: 0x2C59E50
	public void Destroy() { }

	// RVA: 0x2C59F68 Offset: 0x2C59F68 VA: 0x2C59F68
	public void SetEndCallBack(Action<UIHUDUGC_IconFlyCell> endCall) { }

	// RVA: 0x2C5A02C Offset: 0x2C5A02C VA: 0x2C5A02C
	public void SetIconId(string cur, Color color, Vector3 scale) { }

	// RVA: 0x2C5A228 Offset: 0x2C5A228 VA: 0x2C5A228
	public void SetParent(Transform parent) { }

	// RVA: 0x2C5A338 Offset: 0x2C5A338 VA: 0x2C5A338
	public void StartAnimation(Vector3 startPos, Vector3 endPos, float speed = 1) { }

	// RVA: 0x2C5A50C Offset: 0x2C5A50C VA: 0x2C5A50C Slot: 4
	protected virtual void StopAnimation() { }

	// RVA: 0x2C5A5C0 Offset: 0x2C5A5C0 VA: 0x2C5A5C0
	public void Update() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 19594
{

	// Fields
	public UIHUDUGC_IconFlyCell <>4__this; // 0x10
	public Color color; // 0x18
	public Vector3 scale; // 0x28

	// Methods

	// RVA: 0x2C5A220 Offset: 0x2C5A220 VA: 0x2C5A220
	public void .ctor() { }

	// RVA: 0x2C5A814 Offset: 0x2C5A814 VA: 0x2C5A814
	internal void <SetIconId>b__0(UIAtlas atlas, string spriteName) { }
}
