// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudJSGhostChatBoxController : UIHudNameBaseController // TypeDefIndex: 17227
{

	// Fields
	private const float kStickerWorldYOffset = 0.2;
	private UIHudChatboxView m_View; // 0x108
	private LevelObjectJSGhost m_Ghost; // 0x110
	private uint m_DelayCallID; // 0x118
	private int m_StickWidth; // 0x11C
	private int m_StickHeight; // 0x120

	// Methods

	// RVA: 0x214FD90 Offset: 0x214FD90 VA: 0x214FD90
	public static ResourceID GetResourceID() { }

	// RVA: 0x214FE3C Offset: 0x214FE3C VA: 0x214FE3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x215004C Offset: 0x215004C VA: 0x215004C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x215016C Offset: 0x215016C VA: 0x215016C
	public void BindGhost(LevelObjectJSGhost ghost, string msg) { }

	// RVA: 0x2150B94 Offset: 0x2150B94 VA: 0x2150B94
	public void UnBindGhost() { }

	// RVA: 0x2150CAC Offset: 0x2150CAC VA: 0x2150CAC
	public bool IsValid() { }

	// RVA: 0x2150D68 Offset: 0x2150D68 VA: 0x2150D68 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x2150EC4 Offset: 0x2150EC4 VA: 0x2150EC4 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x21505FC Offset: 0x21505FC VA: 0x21505FC
	private float GetStickerScale(LevelObjectJSGhost ghost) { }

	// RVA: 0x21500B8 Offset: 0x21500B8 VA: 0x21500B8
	private void CancelDelayCall() { }

	// RVA: 0x2150FD4 Offset: 0x2150FD4 VA: 0x2150FD4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2150FDC Offset: 0x2150FDC VA: 0x2150FDC
	private void <BindGhost>b__9_0() { }

	// RVA: 0x2151100 Offset: 0x2151100 VA: 0x2151100
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2151108 Offset: 0x2151108 VA: 0x2151108
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2151110 Offset: 0x2151110 VA: 0x2151110
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x2151118 Offset: 0x2151118 VA: 0x2151118
	public Vector3 <>iFixBaseProxy_TargetPosition() { }
}
