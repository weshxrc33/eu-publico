// Dll : Assembly-CSharp.dll
// Namespace: COW
[Extension]
public static class SceneEditItemAdjust // TypeDefIndex: 18726
{

	// Fields
	public static readonly Color HIGHLIGHT_COLOR; // 0x0
	public static readonly Color NORMAL_COLOR; // 0x10
	public static readonly Color DISABLE_COLOR; // 0x20

	// Methods

	[Extension]
	// RVA: 0x28B1664 Offset: 0x28B1664 VA: 0x28B1664
	public static SceneEditItemAdjust.ButtonState SetStateActive(SceneEditItemAdjust.ButtonState state, SceneEditItemAdjust.ButtonState flag, bool enabled) { }

	[Extension]
	// RVA: 0x28B16EC Offset: 0x28B16EC VA: 0x28B16EC
	public static bool IsStateActive(SceneEditItemAdjust.ButtonState state, SceneEditItemAdjust.ButtonState flag) { }

	// RVA: 0x28B1758 Offset: 0x28B1758 VA: 0x28B1758
	internal static int GetButtonIndex(EAdjustType adjustType) { }

	// RVA: 0x28B17DC Offset: 0x28B17DC VA: 0x28B17DC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Flags]
public enum ButtonState // TypeDefIndex: 18724
{

	// Fields
	public ulong value__; // 0x0
	public const SceneEditItemAdjust.ButtonState None = 0;
	public const SceneEditItemAdjust.ButtonState Attribute = 1;
	public const SceneEditItemAdjust.ButtonState Move = 2;
	public const SceneEditItemAdjust.ButtonState Tangent = 4;
	public const SceneEditItemAdjust.ButtonState Scale = 8;
	public const SceneEditItemAdjust.ButtonState Rotate = 16;
	public const SceneEditItemAdjust.ButtonState Copy = 32;
	public const SceneEditItemAdjust.ButtonState Delete = 64;
	public const SceneEditItemAdjust.ButtonState Save = 128;
	public const SceneEditItemAdjust.ButtonState FPV = 256;
	public const SceneEditItemAdjust.ButtonState AddSubTrack = 512;
	public const SceneEditItemAdjust.ButtonState AddTrack = 1024;
	public const SceneEditItemAdjust.ButtonState AddKeyFrame = 2048;
	public const SceneEditItemAdjust.ButtonState DeleteTrack = 4096;
	public const SceneEditItemAdjust.ButtonState DelKeyFrame = 8192;
	public const SceneEditItemAdjust.ButtonState TimelineSetting = 16384;
	public const SceneEditItemAdjust.ButtonState AddKeyClip = 32768;
	public const SceneEditItemAdjust.ButtonState DelKeyClip = 65536;
	public const SceneEditItemAdjust.ButtonState Group = 131072;
	public const SceneEditItemAdjust.ButtonState Ungroup = 262144;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum State // TypeDefIndex: 18725
{

	// Fields
	public int value__; // 0x0
	public const SceneEditItemAdjust.State Normal = 0;
	public const SceneEditItemAdjust.State Highlight = 1;
	public const SceneEditItemAdjust.State Disable = 2;
}
