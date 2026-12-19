// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHudPrefabRoot : UGCUIWidget // TypeDefIndex: 33545
{

	// Fields
	[SerializeField]
	private int m_ScreenWidth; // 0xF4
	[SerializeField]
	private int m_ScreenHeight; // 0xF8
	private uint m_MaxWidgetID; // 0xFC
	private const int START_DEPTH = 7;
	private int m_StartDepth; // 0x100
	private List<UGCHudWidget> m_WidgetList; // 0x108

	// Properties
	public int ScreenWidth { get; set; }
	public int ScreenHeight { get; set; }
	public uint MaxWidgetID { get; }
	public int StartDepth { get; set; }

	// Methods

	// RVA: 0x59BA2F4 Offset: 0x59BA2F4 VA: 0x59BA2F4
	public int get_ScreenWidth() { }

	// RVA: 0x59BA354 Offset: 0x59BA354 VA: 0x59BA354
	public void set_ScreenWidth(int value) { }

	// RVA: 0x59BA3E0 Offset: 0x59BA3E0 VA: 0x59BA3E0
	public int get_ScreenHeight() { }

	// RVA: 0x59BA440 Offset: 0x59BA440 VA: 0x59BA440
	public void set_ScreenHeight(int value) { }

	// RVA: 0x59BA4CC Offset: 0x59BA4CC VA: 0x59BA4CC
	public uint get_MaxWidgetID() { }

	// RVA: 0x59BA580 Offset: 0x59BA580 VA: 0x59BA580
	public int get_StartDepth() { }

	// RVA: 0x59BA5D8 Offset: 0x59BA5D8 VA: 0x59BA5D8
	public void set_StartDepth(int value) { }

	// RVA: 0x59BA640 Offset: 0x59BA640 VA: 0x59BA640
	public static UGCHudPrefabRoot GetOrAdd(GameObject go) { }

	// RVA: 0x59BA8B8 Offset: 0x59BA8B8 VA: 0x59BA8B8
	public void SetScreenSize(int width, int height) { }

	// RVA: 0x59BAB08 Offset: 0x59BAB08 VA: 0x59BAB08
	public void UpdateChildrenAlignment() { }

	// RVA: 0x59BAFA8 Offset: 0x59BAFA8 VA: 0x59BAFA8
	public void UpdateHierarchy() { }

	// RVA: 0x59BB018 Offset: 0x59BB018 VA: 0x59BB018
	public int GetWidgetCount() { }

	// RVA: 0x59BA808 Offset: 0x59BA808 VA: 0x59BA808
	protected internal void Init() { }

	// RVA: 0x59BB0C8 Offset: 0x59BB0C8 VA: 0x59BB0C8
	public void .ctor() { }
}
