// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILoginButton : MonoBehaviour // TypeDefIndex: 22632
{

	// Fields
	public UIButton button; // 0x20
	public UILabel platformName; // 0x28
	public UISprite platformIcon; // 0x30
	public UISprite light; // 0x38

	// Methods

	// RVA: 0x3BD5DBC Offset: 0x3BD5DBC VA: 0x3BD5DBC
	public void SetData(UILoginButton.LoginButtionData data) { }

	// RVA: 0x3BD61FC Offset: 0x3BD61FC VA: 0x3BD61FC
	public void SetEnable(bool enable) { }

	// RVA: 0x3BD6280 Offset: 0x3BD6280 VA: 0x3BD6280
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LoginButtionData // TypeDefIndex: 22630
{

	// Fields
	public string name; // 0x10
	public Action callback; // 0x18
	public uint normalColor; // 0x20
	public uint hoverColor; // 0x24
	public uint pressedColor; // 0x28
	public string platformName; // 0x30
	public uint nameTint; // 0x38
	public string icon; // 0x40
	public Vector2 iconSize; // 0x48
	public uint iconTint; // 0x50
	public uint lightTint; // 0x54

	// Methods

	// RVA: 0x3BD6288 Offset: 0x3BD6288 VA: 0x3BD6288
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 22631
{

	// Fields
	public UILoginButton.LoginButtionData data; // 0x10

	// Methods

	// RVA: 0x3BD61F4 Offset: 0x3BD61F4 VA: 0x3BD61F4
	public void .ctor() { }

	// RVA: 0x3BD62AC Offset: 0x3BD62AC VA: 0x3BD62AC
	internal void <SetData>b__0() { }
}
