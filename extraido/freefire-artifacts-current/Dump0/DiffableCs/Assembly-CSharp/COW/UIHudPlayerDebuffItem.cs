// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudPlayerDebuffItem : MonoBehaviour // TypeDefIndex: 21789
{

	// Fields
	public UISprite Icon; // 0x20
	public UISprite CD; // 0x28
	public UILabel BuffLevel; // 0x30
	public UILabel AfterNum; // 0x38
	private ulong m_DeBuffID; // 0x40
	private uint m_CDDelayCall; // 0x48
	private const uint MAX_DEBUFF_DURATION = 99999999;

	// Methods

	// RVA: 0x37B5058 Offset: 0x37B5058 VA: 0x37B5058
	public void SetData(ulong deBuffID, OCCCKFDGNDJ deBuffType, uint level, float startTime, float endTime) { }

	// RVA: 0x37B5610 Offset: 0x37B5610 VA: 0x37B5610
	public void SetNum(int num) { }

	// RVA: 0x37B6DC0 Offset: 0x37B6DC0 VA: 0x37B6DC0
	private void OnDestroy() { }

	// RVA: 0x37B6E7C Offset: 0x37B6E7C VA: 0x37B6E7C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 21788
{

	// Fields
	public UIHudPlayerDebuffItem <>4__this; // 0x10
	public OCCCKFDGNDJ deBuffType; // 0x18
	public uint level; // 0x1C
	public float leftTime; // 0x20
	public float totalTime; // 0x24

	// Methods

	// RVA: 0x37B6DB8 Offset: 0x37B6DB8 VA: 0x37B6DB8
	public void .ctor() { }

	// RVA: 0x37B6E84 Offset: 0x37B6E84 VA: 0x37B6E84
	internal void <SetData>b__0() { }
}
