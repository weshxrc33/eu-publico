// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCClientTickDriver // TypeDefIndex: 38257
{

	// Fields
	public const int DEFAULT_LOGIC_TICK_INTERVAL_MS = 33;
	private const string CONFIG_LOGIC_TICK_INTERVAL_MS = "UGCLogicTickIntervalMs";
	private const int ENERGY_SAVING_LOGIC_TICK_INTERVAL_MULTIPLIER = 2;
	private UGCRuntime runtime; // 0x10
	private int logicTickIntervalMs; // 0x18
	private int currentLogicTickIntervalMs; // 0x1C
	private double nextLogicTickTimeMs; // 0x20
	private double lastLogicTickActualTimeMs; // 0x28
	[CompilerGenerated]
	private uint <TickCount>k__BackingField; // 0x30
	[CompilerGenerated]
	private uint <GameTimeMs>k__BackingField; // 0x34
	[CompilerGenerated]
	private float <DeltaTime>k__BackingField; // 0x38
	[CompilerGenerated]
	private float <FixedDeltaTime>k__BackingField; // 0x3C

	// Properties
	public uint TickCount { get; set; }
	public uint GameTimeMs { get; set; }
	public float DeltaTime { get; set; }
	public float FixedDeltaTime { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EF5700 Offset: 0x6EF5700 VA: 0x6EF5700
	public uint get_TickCount() { }

	[CompilerGenerated]
	// RVA: 0x6EF5708 Offset: 0x6EF5708 VA: 0x6EF5708
	private void set_TickCount(uint value) { }

	[CompilerGenerated]
	// RVA: 0x6EF5710 Offset: 0x6EF5710 VA: 0x6EF5710
	public uint get_GameTimeMs() { }

	[CompilerGenerated]
	// RVA: 0x6EF5718 Offset: 0x6EF5718 VA: 0x6EF5718
	private void set_GameTimeMs(uint value) { }

	[CompilerGenerated]
	// RVA: 0x6EF5720 Offset: 0x6EF5720 VA: 0x6EF5720
	public float get_DeltaTime() { }

	[CompilerGenerated]
	// RVA: 0x6EF5728 Offset: 0x6EF5728 VA: 0x6EF5728
	private void set_DeltaTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EF5730 Offset: 0x6EF5730 VA: 0x6EF5730
	public float get_FixedDeltaTime() { }

	[CompilerGenerated]
	// RVA: 0x6EF5738 Offset: 0x6EF5738 VA: 0x6EF5738
	private void set_FixedDeltaTime(float value) { }

	// RVA: 0x6EF5740 Offset: 0x6EF5740 VA: 0x6EF5740
	public UGCClientTickDriver Create(UGCRuntime runtime, IModeConfig modeConfig, float fixedDeltaTime) { }

	// RVA: 0x6EF5A3C Offset: 0x6EF5A3C VA: 0x6EF5A3C
	public void Destroy() { }

	// RVA: 0x6EF5AA4 Offset: 0x6EF5AA4 VA: 0x6EF5AA4
	public void OnUpdate() { }

	// RVA: 0x6EF5D44 Offset: 0x6EF5D44 VA: 0x6EF5D44
	public void OnLateUpdate() { }

	// RVA: 0x6EF5DB8 Offset: 0x6EF5DB8 VA: 0x6EF5DB8
	public void OnFixedUpdate() { }

	// RVA: 0x6EF58FC Offset: 0x6EF58FC VA: 0x6EF58FC
	private void ResetLogicTime() { }

	// RVA: 0x6EF5BE8 Offset: 0x6EF5BE8 VA: 0x6EF5BE8
	private bool TryAdvanceLogicTime(double nowMs) { }

	// RVA: 0x6EF5EAC Offset: 0x6EF5EAC VA: 0x6EF5EAC
	private void RefreshLogicTickInterval() { }

	// RVA: 0x6EF5E2C Offset: 0x6EF5E2C VA: 0x6EF5E2C
	private int GetCurrentLogicTickIntervalMs() { }

	// RVA: 0x6EF5B7C Offset: 0x6EF5B7C VA: 0x6EF5B7C
	private double GetRealtimeMs() { }

	// RVA: 0x6EF5F74 Offset: 0x6EF5F74 VA: 0x6EF5F74
	public void .ctor() { }
}
