// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class EngineSwitchManager // TypeDefIndex: 12161
{

	// Fields
	private static uint m_CurrentShaderKeyword; // 0x0

	// Methods

	// RVA: 0x53482A4 Offset: 0x53482A4 VA: 0x53482A4
	public static void ApplyCustomInterface() { }

	// RVA: 0x5348350 Offset: 0x5348350 VA: 0x5348350
	public static void ApplyEngineSwitch() { }

	// RVA: 0x5348590 Offset: 0x5348590 VA: 0x5348590
	public static void CloseEngineSwitch(uint flag) { }

	// RVA: 0x5348630 Offset: 0x5348630 VA: 0x5348630
	public static void ApplyEngineAction(EngineActionFlag action_flag, uint external_value = 0) { }

	// RVA: 0x53487C0 Offset: 0x53487C0 VA: 0x53487C0
	public static void ApplyEngineAction2(EngineActionFlag2 action_flag) { }

	// RVA: 0x53488C8 Offset: 0x53488C8 VA: 0x53488C8
	public static void EnableShaderKeyword(uint[] flags) { }

	// RVA: 0x5348A80 Offset: 0x5348A80 VA: 0x5348A80
	public static void DisableShaderKeyword(uint[] flags) { }

	// RVA: 0x5348C38 Offset: 0x5348C38 VA: 0x5348C38
	public static void EnableParticleMemOpt(bool enable) { }

	// RVA: 0x5348E5C Offset: 0x5348E5C VA: 0x5348E5C
	public static int MakeIl2CppSwitch(bool open, bool forceOpen32Bit, int divisor, int memoryThreshold) { }

	// RVA: 0x5348EF4 Offset: 0x5348EF4 VA: 0x5348EF4
	private static void .cctor() { }
}
