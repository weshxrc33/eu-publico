// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISparkPetDyeColorBtnController : UIBaseController // TypeDefIndex: 19184
{

	// Fields
	private UISparkPetDyeColorBtnView m_View; // 0xB0
	private uint m_ColorID; // 0xB8
	private Action<uint> m_ClickCallback; // 0xC0
	private bool m_Unlocked; // 0xC8
	private bool m_IsOutside; // 0xC9
	private static Mesh s_SharedSectorMesh; // 0x0
	private static float s_SharedRadius; // 0x8
	private static float s_SharedInnerRadius; // 0xC
	private static float s_SharedAngleDegree; // 0x10
	private static float s_SharedAngleStart; // 0x14
	private static float s_SharedOffsetX; // 0x18
	private static float s_SharedOffsetY; // 0x1C
	private static uint s_SharedSegments; // 0x20

	// Methods

	// RVA: 0x2A8FB1C Offset: 0x2A8FB1C VA: 0x2A8FB1C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A8FBD0 Offset: 0x2A8FBD0 VA: 0x2A8FBD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A8FD6C Offset: 0x2A8FD6C VA: 0x2A8FD6C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2A8FE8C Offset: 0x2A8FE8C VA: 0x2A8FE8C
	public void SetData(uint colorID, string colorStr, bool unlocked, Action<uint> clickCallback, bool isOutside = false) { }

	// RVA: 0x2A90130 Offset: 0x2A90130 VA: 0x2A90130
	private void ApplyExclusiveRingNodes() { }

	// RVA: 0x2A90688 Offset: 0x2A90688 VA: 0x2A90688
	public void ClearData() { }

	[IDTag(1)]
	// RVA: 0x2A907E0 Offset: 0x2A907E0 VA: 0x2A907E0
	public void SetSelected(uint selectedColorID) { }

	[IDTag(0)]
	// RVA: 0x2A90558 Offset: 0x2A90558 VA: 0x2A90558
	public void SetSelected(bool selected) { }

	// RVA: 0x2A908A4 Offset: 0x2A908A4 VA: 0x2A908A4
	public float ApplySectorLayout(float angleDegree) { }

	// RVA: 0x2A90B4C Offset: 0x2A90B4C VA: 0x2A90B4C
	public void ApplyLockedCounterRotation() { }

	// RVA: 0x2A909C4 Offset: 0x2A909C4 VA: 0x2A909C4
	private static void ApplySharedSectorMesh(UICustomMeshCollider customMeshCollider) { }

	// RVA: 0x2A90C08 Offset: 0x2A90C08 VA: 0x2A90C08
	private static Mesh GetSharedSectorMesh(float radius, float innerRadius, float angleDegree, uint segments, float angleStart, float offsetX, float offsetY) { }

	// RVA: 0x2A90E50 Offset: 0x2A90E50 VA: 0x2A90E50
	private static bool NeedRebuildSharedSectorMesh(float radius, float innerRadius, float angleDegree, uint segments, float angleStart, float offsetX, float offsetY) { }

	// RVA: 0x2A910E0 Offset: 0x2A910E0 VA: 0x2A910E0
	private static void RebuildSharedSectorMesh(Mesh mesh, float radius, float innerRadius, float angleDegree, uint segments, float angleStart, float offsetX, float offsetY) { }

	// RVA: 0x2A90410 Offset: 0x2A90410 VA: 0x2A90410
	private void SetLocked(bool locked) { }

	// RVA: 0x2A902EC Offset: 0x2A902EC VA: 0x2A902EC
	private void SetColor(Color color) { }

	// RVA: 0x2A913AC Offset: 0x2A913AC VA: 0x2A913AC
	private void OnClick() { }

	// RVA: 0x2A914CC Offset: 0x2A914CC VA: 0x2A914CC
	public void .ctor() { }

	// RVA: 0x2A9156C Offset: 0x2A9156C VA: 0x2A9156C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A91574 Offset: 0x2A91574 VA: 0x2A91574
	public void <>iFixBaseProxy_OnUIDestory() { }
}
