// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCrosshairsMountGrenadeProgressControllerBase : UIBaseController // TypeDefIndex: 21283
{

	// Fields
	protected float m_ProgressWidth; // 0xAC
	protected Vector3 m_ProgressItemOffset; // 0xB0
	protected int m_Count; // 0xBC
	protected int m_MaxCount; // 0xC0
	protected uint m_LastEffectTickCount; // 0xC4
	protected float m_CD; // 0xC8
	protected bool m_InCD; // 0xCC
	private uint m_DelayCall; // 0xD0
	private uint m_DelayCallMaxCount; // 0xD4
	private List<GameObject> m_ProgressSprites; // 0xD8
	private List<GameObject> m_ProgressSpritesFulfill; // 0xE0
	private List<GameObject> m_ProgressSpritesHighlight; // 0xE8
	private List<GameObject> m_ProgressSpritesPool; // 0xF0

	// Methods

	// RVA: 0x34A2F74 Offset: 0x34A2F74 VA: 0x34A2F74 Slot: 56
	public virtual GameObject GetTemplate() { }

	// RVA: 0x34A3034 Offset: 0x34A3034 VA: 0x34A3034 Slot: 57
	public virtual Transform GetRootNode() { }

	// RVA: 0x34A30F4 Offset: 0x34A30F4 VA: 0x34A30F4 Slot: 58
	public virtual int GetAmplifyRatio() { }

	// RVA: 0x34A3DBC Offset: 0x34A3DBC VA: 0x34A3DBC
	public void InitProgress(int count, float cd, uint lastEffectTimeTickCount) { }

	// RVA: 0x34A4700 Offset: 0x34A4700 VA: 0x34A4700
	public void SetProgress(int count, int interval) { }

	// RVA: 0x34A4C9C Offset: 0x34A4C9C VA: 0x34A4C9C
	private void Update() { }

	// RVA: 0x34A2DE0 Offset: 0x34A2DE0 VA: 0x34A2DE0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 21282
{

	// Fields
	public UIHudCrosshairsMountGrenadeProgressControllerBase <>4__this; // 0x10
	public int count; // 0x18
	public int interval; // 0x1C

	// Methods

	// RVA: 0x34A4C94 Offset: 0x34A4C94 VA: 0x34A4C94
	public void .ctor() { }

	// RVA: 0x34A4DE4 Offset: 0x34A4DE4 VA: 0x34A4DE4
	internal void <SetProgress>b__0() { }

	// RVA: 0x34A4F1C Offset: 0x34A4F1C VA: 0x34A4F1C
	internal void <SetProgress>b__1() { }
}
