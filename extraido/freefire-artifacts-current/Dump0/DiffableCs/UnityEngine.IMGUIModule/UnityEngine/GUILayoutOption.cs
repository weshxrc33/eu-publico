// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
public sealed class GUILayoutOption // TypeDefIndex: 43990
{

	// Fields
	internal GUILayoutOption.Type type; // 0x10
	internal object value; // 0x18

	// Methods

	// RVA: 0x8DDBF1C Offset: 0x8DDBF1C VA: 0x8DDBF1C
	internal void .ctor(GUILayoutOption.Type type, object value) { }
}

// Dll : UnityEngine.IMGUIModule.dll
// Namespace: 
internal enum Type // TypeDefIndex: 43989
{

	// Fields
	public int value__; // 0x0
	public const GUILayoutOption.Type fixedWidth = 0;
	public const GUILayoutOption.Type fixedHeight = 1;
	public const GUILayoutOption.Type minWidth = 2;
	public const GUILayoutOption.Type maxWidth = 3;
	public const GUILayoutOption.Type minHeight = 4;
	public const GUILayoutOption.Type maxHeight = 5;
	public const GUILayoutOption.Type stretchWidth = 6;
	public const GUILayoutOption.Type stretchHeight = 7;
	public const GUILayoutOption.Type alignStart = 8;
	public const GUILayoutOption.Type alignMiddle = 9;
	public const GUILayoutOption.Type alignEnd = 10;
	public const GUILayoutOption.Type alignJustify = 11;
	public const GUILayoutOption.Type equalSize = 12;
	public const GUILayoutOption.Type spacing = 13;
}
