// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_IconFlyController // TypeDefIndex: 19596
{

	// Fields
	private Queue<UIHUDUGC_IconFlyCell> m_CacheFlyObjectPool; // 0x10
	private List<UIHUDUGC_IconFlyCell> m_RunFlyObject; // 0x18
	private List<UIHUDUGC_IconFlyCell> m_WaitCacheFlyObject; // 0x20
	private Transform mParent; // 0x28
	private uint mRunTimeKey; // 0x30
	private uint mCacheTimeKey; // 0x34
	private const int CacheMax = 10;

	// Methods

	// RVA: 0x2C5A988 Offset: 0x2C5A988 VA: 0x2C5A988
	public void Init(Transform parent) { }

	// RVA: 0x2C5A9F8 Offset: 0x2C5A9F8 VA: 0x2C5A9F8
	private void Update() { }

	// RVA: 0x2C5AE98 Offset: 0x2C5AE98 VA: 0x2C5AE98
	public void PlayFly(string icon, Color color, Vector3 scale, Vector3 startPos, Vector3 endPos, float flySpeed = 1) { }

	// RVA: 0x2C5B214 Offset: 0x2C5B214 VA: 0x2C5B214
	private void OnFlyObjEnd(UIHUDUGC_IconFlyCell flyObj) { }

	// RVA: 0x2C5B338 Offset: 0x2C5B338 VA: 0x2C5B338
	private void CheckExcessCache() { }

	// RVA: 0x2C5B54C Offset: 0x2C5B54C VA: 0x2C5B54C
	public void Destory() { }

	// RVA: 0x2C5BA3C Offset: 0x2C5BA3C VA: 0x2C5BA3C
	public void .ctor() { }
}
