// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMapBomberMakerRangeController : UIBaseController // TypeDefIndex: 17387
{

	// Fields
	private UIHudMapBomberMakerRangeView m_View; // 0xB0
	private const float PREFAB_RANGE_RADIUS = 50;
	private Vector3 m_TeamIdentityLocalPosition; // 0xB8
	private uint m_LoadedTeamHeadPicID; // 0xC4

	// Methods

	// RVA: 0x2231604 Offset: 0x2231604 VA: 0x2231604
	public static ResourceID GetResourceID() { }

	// RVA: 0x22316B8 Offset: 0x22316B8 VA: 0x22316B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2231914 Offset: 0x2231914 VA: 0x2231914 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2231978 Offset: 0x2231978 VA: 0x2231978
	public void SetData(bool isFriend, bool isLocalPlayer, float radius, bool isBigMap = false, uint eventOwnerID = 0) { }

	// RVA: 0x2231C80 Offset: 0x2231C80 VA: 0x2231C80
	public void .ctor() { }

	// RVA: 0x2231D08 Offset: 0x2231D08 VA: 0x2231D08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2231D10 Offset: 0x2231D10 VA: 0x2231D10
	public void <>iFixBaseProxy_OnUIDestory() { }
}
