// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IconTextData // TypeDefIndex: 20356
{

	// Fields
	public IconTextData.IconSourceType SourceType; // 0x10
	public Type ControllerType; // 0x18
	public object ControllerData; // 0x20
	public ResourceID IconRes; // 0x28
	public string SpriteName; // 0x30
	public float IconScale; // 0x38
	public Vector3 IconOffset; // 0x3C
	public string Text; // 0x48

	// Methods

	// RVA: 0x3048C90 Offset: 0x3048C90 VA: 0x3048C90
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum IconSourceType // TypeDefIndex: 20355
{

	// Fields
	public int value__; // 0x0
	public const IconTextData.IconSourceType Controller = 0;
	public const IconTextData.IconSourceType Sprite = 1;
}
