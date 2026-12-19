// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UICommonCodeItem : MonoBehaviour // TypeDefIndex: 20176
{

	// Fields
	public UIToggleButton Toggle; // 0x20
	public UILabel Code; // 0x28
	public UISprite IconSprite; // 0x30
	public UISprite BgSprite; // 0x38
	private int m_Index; // 0x40
	public static int INPUT_DELETE_INDEX; // 0x0
	public static int INPUT_ZERO_INDEX; // 0x4
	public static int INPUT_CONFIRM_INDEX; // 0x8
	private const uint CODE_BG_COLOR = 285203417;
	private const uint ICON_BG_COLOR = 285147322;
	private const uint ICON_BG_COLOR_DISABLE = 285147242;

	// Methods

	// RVA: 0x2F7DB08 Offset: 0x2F7DB08 VA: 0x2F7DB08
	public void SetUIData(int index, Action<object> callback) { }

	// RVA: 0x2F7E8D4 Offset: 0x2F7E8D4 VA: 0x2F7E8D4
	public static string GetInputCodeString(int index) { }

	// RVA: 0x2F7EBE8 Offset: 0x2F7EBE8 VA: 0x2F7EBE8
	public void ButtonColorHL(bool v) { }

	// RVA: 0x2F7F58C Offset: 0x2F7F58C VA: 0x2F7F58C
	public void .ctor() { }

	// RVA: 0x2F7F594 Offset: 0x2F7F594 VA: 0x2F7F594
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 20175
{

	// Fields
	public Action<object> callback; // 0x10
	public UICommonCodeItem <>4__this; // 0x18

	// Methods

	// RVA: 0x2F7F584 Offset: 0x2F7F584 VA: 0x2F7F584
	public void .ctor() { }

	// RVA: 0x2F7F5F0 Offset: 0x2F7F5F0 VA: 0x2F7F5F0
	internal void <SetUIData>b__0() { }
}
