// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
internal sealed class GUIScrollGroup : GUILayoutGroup // TypeDefIndex: 44003
{

	// Fields
	public float calcMinWidth; // 0x90
	public float calcMaxWidth; // 0x94
	public float calcMinHeight; // 0x98
	public float calcMaxHeight; // 0x9C
	public float clientWidth; // 0xA0
	public float clientHeight; // 0xA4
	public bool allowHorizontalScroll; // 0xA8
	public bool allowVerticalScroll; // 0xA9
	public bool needsHorizontalScrollbar; // 0xAA
	public bool needsVerticalScrollbar; // 0xAB
	public GUIStyle horizontalScrollbar; // 0xB0
	public GUIStyle verticalScrollbar; // 0xB8

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8DE7154 Offset: 0x8DE7154 VA: 0x8DE7154
	public void .ctor() { }

	// RVA: 0x8DE71E4 Offset: 0x8DE71E4 VA: 0x8DE71E4 Slot: 8
	public override void CalcWidth() { }

	// RVA: 0x8DE7268 Offset: 0x8DE7268 VA: 0x8DE7268 Slot: 10
	public override void SetHorizontal(float x, float width) { }

	// RVA: 0x8DE7410 Offset: 0x8DE7410 VA: 0x8DE7410 Slot: 9
	public override void CalcHeight() { }

	// RVA: 0x8DE75B0 Offset: 0x8DE75B0 VA: 0x8DE75B0 Slot: 11
	public override void SetVertical(float y, float height) { }
}
