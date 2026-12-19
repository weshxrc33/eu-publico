// Dll : UnityEngine.InputLegacyModule.dll
// Namespace: UnityEngine.Internal
[NativeHeader("Runtime/Input/InputBindings.h")]
internal static class InputUnsafeUtility // TypeDefIndex: 44388
{

	// Methods

	[NativeThrows]
	// RVA: 0x8DE9A10 Offset: 0x8DE9A10 VA: 0x8DE9A10
	internal static bool GetKeyString(string name) { }

	[NativeThrows]
	// RVA: 0x8DEBA28 Offset: 0x8DEBA28 VA: 0x8DEBA28
	internal static bool GetKeyString__Unmanaged(byte* name, int nameLen) { }

	[NativeThrows]
	// RVA: 0x8DEBA8C Offset: 0x8DEBA8C VA: 0x8DEBA8C
	internal static bool GetKeyUpString__Unmanaged(byte* name, int nameLen) { }

	[NativeThrows]
	// RVA: 0x8DEBAF0 Offset: 0x8DEBAF0 VA: 0x8DEBAF0
	internal static bool GetKeyDownString__Unmanaged(byte* name, int nameLen) { }

	[NativeThrows]
	// RVA: 0x8DE93D4 Offset: 0x8DE93D4 VA: 0x8DE93D4
	internal static float GetAxis(string axisName) { }

	[NativeThrows]
	// RVA: 0x8DEBB54 Offset: 0x8DEBB54 VA: 0x8DEBB54
	internal static float GetAxis__Unmanaged(byte* axisName, int axisNameLen) { }

	[NativeThrows]
	// RVA: 0x8DE9474 Offset: 0x8DE9474 VA: 0x8DE9474
	internal static float GetAxisRaw(string axisName) { }

	[NativeThrows]
	// RVA: 0x8DEBBB8 Offset: 0x8DEBBB8 VA: 0x8DEBBB8
	internal static float GetAxisRaw__Unmanaged(byte* axisName, int axisNameLen) { }

	[NativeThrows]
	// RVA: 0x8DE9514 Offset: 0x8DE9514 VA: 0x8DE9514
	internal static bool GetButton(string buttonName) { }

	[NativeThrows]
	// RVA: 0x8DEBC1C Offset: 0x8DEBC1C VA: 0x8DEBC1C
	internal static bool GetButton__Unmanaged(byte* buttonName, int buttonNameLen) { }

	[NativeThrows]
	// RVA: 0x8DE95B4 Offset: 0x8DE95B4 VA: 0x8DE95B4
	internal static bool GetButtonDown(string buttonName) { }

	[NativeThrows]
	// RVA: 0x8DEBC80 Offset: 0x8DEBC80 VA: 0x8DEBC80
	internal static byte GetButtonDown__Unmanaged(byte* buttonName, int buttonNameLen) { }

	[NativeThrows]
	// RVA: 0x8DE9654 Offset: 0x8DE9654 VA: 0x8DE9654
	internal static bool GetButtonUp(string buttonName) { }

	[NativeThrows]
	// RVA: 0x8DEBCE4 Offset: 0x8DEBCE4 VA: 0x8DEBCE4
	internal static bool GetButtonUp__Unmanaged(byte* buttonName, int buttonNameLen) { }
}
