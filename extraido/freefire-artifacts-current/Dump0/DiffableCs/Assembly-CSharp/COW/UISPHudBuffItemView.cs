// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISPHudBuffItemView : MonoBehaviour // TypeDefIndex: 18172
{

	// Fields
	public UISprite BuffIcon; // 0x20
	public UISprite BuffBg; // 0x28
	public UILabel NumLabel; // 0x30
	public UILabel LevelLabel; // 0x38
	public UISprite BuffCD; // 0x40
	public Color[] Colors; // 0x48
	public UILabel ChildBuffCountLabel; // 0x50
	private Color m_BuffColor; // 0x58
	private Color m_DeBuffColor; // 0x68
	private bool m_IsBuff; // 0x78
	private bool m_IsNum; // 0x79
	private uint m_CDDelayCall; // 0x7C
	private const uint MAX_DEBUFF_DURATION = 99999999;
	[CompilerGenerated]
	private HLLNCFBFMKG <BuffBevTypeID>k__BackingField; // 0x80
	private float m_TotalLife; // 0x84
	private float m_CurrentLife; // 0x88

	// Properties
	public HLLNCFBFMKG BuffBevTypeID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x266E334 Offset: 0x266E334 VA: 0x266E334
	public HLLNCFBFMKG get_BuffBevTypeID() { }

	[CompilerGenerated]
	// RVA: 0x266E33C Offset: 0x266E33C VA: 0x266E33C
	public void set_BuffBevTypeID(HLLNCFBFMKG value) { }

	// RVA: 0x266E344 Offset: 0x266E344 VA: 0x266E344
	private void OnDestroy() { }

	// RVA: 0x266E400 Offset: 0x266E400 VA: 0x266E400
	public void SetBuffData(ResourceID buffIcon) { }

	// RVA: 0x266E590 Offset: 0x266E590 VA: 0x266E590
	public void SetBuffBevTypeID(HLLNCFBFMKG buffBevTypeID) { }

	// RVA: 0x266E5F8 Offset: 0x266E5F8 VA: 0x266E5F8
	public void UpdateBuffLifeTime(float duration) { }

	// RVA: 0x266E7BC Offset: 0x266E7BC VA: 0x266E7BC
	public void UpdateCDTime(float leftTime, float durationTime = 0) { }

	// RVA: 0x266E83C Offset: 0x266E83C VA: 0x266E83C
	public void UpdateLayers(uint level) { }

	// RVA: 0x266E918 Offset: 0x266E918 VA: 0x266E918
	public void UpdateChildCount(int count) { }

	// RVA: 0x266E670 Offset: 0x266E670 VA: 0x266E670
	private void UpdateCDProgress() { }

	// RVA: 0x266EA24 Offset: 0x266EA24 VA: 0x266EA24
	private void Update() { }

	// RVA: 0x266EADC Offset: 0x266EADC VA: 0x266EADC
	public void SetDebuffData(ulong deBuffID, OCCCKFDGNDJ deBuffType, uint level, HMGPJFPFGNN playerID, float startTime, float endTime) { }

	// RVA: 0x266F06C Offset: 0x266F06C VA: 0x266F06C
	public void SetDebuffNum(int num) { }

	// RVA: 0x266F258 Offset: 0x266F258 VA: 0x266F258
	public void SetBuffNum(int num) { }

	// RVA: 0x266F404 Offset: 0x266F404 VA: 0x266F404
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 18171
{

	// Fields
	public UISPHudBuffItemView <>4__this; // 0x10
	public OCCCKFDGNDJ deBuffType; // 0x18
	public uint level; // 0x1C
	public float leftTime; // 0x20
	public float totalTime; // 0x24

	// Methods

	// RVA: 0x266F064 Offset: 0x266F064 VA: 0x266F064
	public void .ctor() { }

	// RVA: 0x266F460 Offset: 0x266F460 VA: 0x266F460
	internal void <SetDebuffData>b__0() { }
}
