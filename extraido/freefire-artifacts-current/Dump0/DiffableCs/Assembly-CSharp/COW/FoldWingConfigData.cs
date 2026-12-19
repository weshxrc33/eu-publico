// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FoldWingConfigData : CSVBaseData, IGetId // TypeDefIndex: 11476
{

	// Fields
	[CompilerGenerated]
	private uint <ItemID>k__BackingField; // 0x10
	[CompilerGenerated]
	private float <MinFlyHeight>k__BackingField; // 0x14
	[CompilerGenerated]
	private float <MinEndHeight>k__BackingField; // 0x18
	[CompilerGenerated]
	private float <FlySpeedHorizontal>k__BackingField; // 0x1C
	[CompilerGenerated]
	private float <FlySpeedVertical>k__BackingField; // 0x20
	[CompilerGenerated]
	private float <FallSpeed>k__BackingField; // 0x24
	[CompilerGenerated]
	private float <TurnSpeed>k__BackingField; // 0x28
	[CompilerGenerated]
	private float <FlyMaxHeight>k__BackingField; // 0x2C
	[CompilerGenerated]
	private float <OverheightFallSpeed>k__BackingField; // 0x30
	[CompilerGenerated]
	private float <AcceleratedSpeed>k__BackingField; // 0x34
	[CompilerGenerated]
	private bool <CanAimassist>k__BackingField; // 0x38
	[CompilerGenerated]
	private uint <SpecialFlightType>k__BackingField; // 0x3C
	[CompilerGenerated]
	private float <TurnFollowDelaySec>k__BackingField; // 0x40
	[CompilerGenerated]
	private float <StaminaMax>k__BackingField; // 0x44
	[CompilerGenerated]
	private float <StaminaCostPerSec>k__BackingField; // 0x48
	[CompilerGenerated]
	private float <RollStaminaCost>k__BackingField; // 0x4C
	[CompilerGenerated]
	private float <RollDrainPauseSec>k__BackingField; // 0x50
	[CompilerGenerated]
	private float <RollCdSec>k__BackingField; // 0x54
	[CompilerGenerated]
	private float <ReleaseBreakIceWallMinHeight>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <ReleaseBreakIceWallRadius>k__BackingField; // 0x5C
	[CompilerGenerated]
	private float <AirVortexRiseSpeed>k__BackingField; // 0x60
	[CompilerGenerated]
	private float <TerrainFollowHeight>k__BackingField; // 0x64
	[CompilerGenerated]
	private float <TerrainCheckIntervalSec>k__BackingField; // 0x68
	[CompilerGenerated]
	private float <TerrainHeightFollowTimeSec>k__BackingField; // 0x6C
	[CompilerGenerated]
	private float <TerrainHeightMaxSpeed>k__BackingField; // 0x70
	[CompilerGenerated]
	private float <ExhaustedFlySpeedHorizontal>k__BackingField; // 0x74
	[CompilerGenerated]
	private float <ExhaustedFlySpeedVertical>k__BackingField; // 0x78
	[CompilerGenerated]
	private float <RollHorizontalSpeed>k__BackingField; // 0x7C
	[CompilerGenerated]
	private float <RollDurationSec>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <StaminaTickPeriodMS>k__BackingField; // 0x84
	[CompilerGenerated]
	private string <ReleaseFallSpeedSteps>k__BackingField; // 0x88
	[CompilerGenerated]
	private float <BeAimAssistRangeScale>k__BackingField; // 0x90
	[CompilerGenerated]
	private float <BeAimAssistSightRangeScale>k__BackingField; // 0x94
	[CompilerGenerated]
	private float <ExhaustedBeAimAssistRangeScale>k__BackingField; // 0x98
	[CompilerGenerated]
	private float <ExhaustedBeAimAssistSightRangeScale>k__BackingField; // 0x9C
	[CompilerGenerated]
	private bool <RollReleaseInterrupt>k__BackingField; // 0xA0
	private float[] m_ReleaseFallMaxHeights; // 0xA8
	private float[] m_ReleaseFallVSpeeds; // 0xB0

	// Properties
	public uint ItemID { get; set; }
	public float MinFlyHeight { get; set; }
	public float MinEndHeight { get; set; }
	public float FlySpeedHorizontal { get; set; }
	public float FlySpeedVertical { get; set; }
	public float FallSpeed { get; set; }
	public float TurnSpeed { get; set; }
	public float FlyMaxHeight { get; set; }
	public float OverheightFallSpeed { get; set; }
	public float AcceleratedSpeed { get; set; }
	public bool CanAimassist { get; set; }
	public uint SpecialFlightType { get; set; }
	public float TurnFollowDelaySec { get; set; }
	public float StaminaMax { get; set; }
	public float StaminaCostPerSec { get; set; }
	public float RollStaminaCost { get; set; }
	public float RollDrainPauseSec { get; set; }
	public float RollCdSec { get; set; }
	public float ReleaseBreakIceWallMinHeight { get; set; }
	public float ReleaseBreakIceWallRadius { get; set; }
	public float AirVortexRiseSpeed { get; set; }
	public float TerrainFollowHeight { get; set; }
	public float TerrainCheckIntervalSec { get; set; }
	public float TerrainHeightFollowTimeSec { get; set; }
	public float TerrainHeightMaxSpeed { get; set; }
	public float ExhaustedFlySpeedHorizontal { get; set; }
	public float ExhaustedFlySpeedVertical { get; set; }
	public float RollHorizontalSpeed { get; set; }
	public float RollDurationSec { get; set; }
	public int StaminaTickPeriodMS { get; set; }
	public string ReleaseFallSpeedSteps { get; set; }
	public float BeAimAssistRangeScale { get; set; }
	public float BeAimAssistSightRangeScale { get; set; }
	public float ExhaustedBeAimAssistRangeScale { get; set; }
	public float ExhaustedBeAimAssistSightRangeScale { get; set; }
	public bool RollReleaseInterrupt { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4889C18 Offset: 0x4889C18 VA: 0x4889C18
	public uint get_ItemID() { }

	[CompilerGenerated]
	// RVA: 0x4889C20 Offset: 0x4889C20 VA: 0x4889C20
	private void set_ItemID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4889C28 Offset: 0x4889C28 VA: 0x4889C28
	public float get_MinFlyHeight() { }

	[CompilerGenerated]
	// RVA: 0x4889C30 Offset: 0x4889C30 VA: 0x4889C30
	public void set_MinFlyHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889C38 Offset: 0x4889C38 VA: 0x4889C38
	public float get_MinEndHeight() { }

	[CompilerGenerated]
	// RVA: 0x4889C40 Offset: 0x4889C40 VA: 0x4889C40
	public void set_MinEndHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889C48 Offset: 0x4889C48 VA: 0x4889C48
	public float get_FlySpeedHorizontal() { }

	[CompilerGenerated]
	// RVA: 0x4889C50 Offset: 0x4889C50 VA: 0x4889C50
	public void set_FlySpeedHorizontal(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889C58 Offset: 0x4889C58 VA: 0x4889C58
	public float get_FlySpeedVertical() { }

	[CompilerGenerated]
	// RVA: 0x4889C60 Offset: 0x4889C60 VA: 0x4889C60
	public void set_FlySpeedVertical(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889C68 Offset: 0x4889C68 VA: 0x4889C68
	public float get_FallSpeed() { }

	[CompilerGenerated]
	// RVA: 0x4889C70 Offset: 0x4889C70 VA: 0x4889C70
	public void set_FallSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889C78 Offset: 0x4889C78 VA: 0x4889C78
	public float get_TurnSpeed() { }

	[CompilerGenerated]
	// RVA: 0x4889C80 Offset: 0x4889C80 VA: 0x4889C80
	public void set_TurnSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889C88 Offset: 0x4889C88 VA: 0x4889C88
	public float get_FlyMaxHeight() { }

	[CompilerGenerated]
	// RVA: 0x4889C90 Offset: 0x4889C90 VA: 0x4889C90
	public void set_FlyMaxHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889C98 Offset: 0x4889C98 VA: 0x4889C98
	public float get_OverheightFallSpeed() { }

	[CompilerGenerated]
	// RVA: 0x4889CA0 Offset: 0x4889CA0 VA: 0x4889CA0
	public void set_OverheightFallSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889CA8 Offset: 0x4889CA8 VA: 0x4889CA8
	public float get_AcceleratedSpeed() { }

	[CompilerGenerated]
	// RVA: 0x4889CB0 Offset: 0x4889CB0 VA: 0x4889CB0
	public void set_AcceleratedSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889CB8 Offset: 0x4889CB8 VA: 0x4889CB8
	public bool get_CanAimassist() { }

	[CompilerGenerated]
	// RVA: 0x4889CC0 Offset: 0x4889CC0 VA: 0x4889CC0
	private void set_CanAimassist(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4889CC8 Offset: 0x4889CC8 VA: 0x4889CC8
	public uint get_SpecialFlightType() { }

	[CompilerGenerated]
	// RVA: 0x4889CD0 Offset: 0x4889CD0 VA: 0x4889CD0
	private void set_SpecialFlightType(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4889CD8 Offset: 0x4889CD8 VA: 0x4889CD8
	public float get_TurnFollowDelaySec() { }

	[CompilerGenerated]
	// RVA: 0x4889CE0 Offset: 0x4889CE0 VA: 0x4889CE0
	private void set_TurnFollowDelaySec(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889CE8 Offset: 0x4889CE8 VA: 0x4889CE8
	public float get_StaminaMax() { }

	[CompilerGenerated]
	// RVA: 0x4889CF0 Offset: 0x4889CF0 VA: 0x4889CF0
	private void set_StaminaMax(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889CF8 Offset: 0x4889CF8 VA: 0x4889CF8
	public float get_StaminaCostPerSec() { }

	[CompilerGenerated]
	// RVA: 0x4889D00 Offset: 0x4889D00 VA: 0x4889D00
	private void set_StaminaCostPerSec(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889D08 Offset: 0x4889D08 VA: 0x4889D08
	public float get_RollStaminaCost() { }

	[CompilerGenerated]
	// RVA: 0x4889D10 Offset: 0x4889D10 VA: 0x4889D10
	private void set_RollStaminaCost(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889D18 Offset: 0x4889D18 VA: 0x4889D18
	public float get_RollDrainPauseSec() { }

	[CompilerGenerated]
	// RVA: 0x4889D20 Offset: 0x4889D20 VA: 0x4889D20
	private void set_RollDrainPauseSec(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889D28 Offset: 0x4889D28 VA: 0x4889D28
	public float get_RollCdSec() { }

	[CompilerGenerated]
	// RVA: 0x4889D30 Offset: 0x4889D30 VA: 0x4889D30
	private void set_RollCdSec(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889D38 Offset: 0x4889D38 VA: 0x4889D38
	public float get_ReleaseBreakIceWallMinHeight() { }

	[CompilerGenerated]
	// RVA: 0x4889D40 Offset: 0x4889D40 VA: 0x4889D40
	private void set_ReleaseBreakIceWallMinHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889D48 Offset: 0x4889D48 VA: 0x4889D48
	public float get_ReleaseBreakIceWallRadius() { }

	[CompilerGenerated]
	// RVA: 0x4889D50 Offset: 0x4889D50 VA: 0x4889D50
	private void set_ReleaseBreakIceWallRadius(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889D58 Offset: 0x4889D58 VA: 0x4889D58
	public float get_AirVortexRiseSpeed() { }

	[CompilerGenerated]
	// RVA: 0x4889D60 Offset: 0x4889D60 VA: 0x4889D60
	private void set_AirVortexRiseSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889D68 Offset: 0x4889D68 VA: 0x4889D68
	public float get_TerrainFollowHeight() { }

	[CompilerGenerated]
	// RVA: 0x4889D70 Offset: 0x4889D70 VA: 0x4889D70
	private void set_TerrainFollowHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889D78 Offset: 0x4889D78 VA: 0x4889D78
	public float get_TerrainCheckIntervalSec() { }

	[CompilerGenerated]
	// RVA: 0x4889D80 Offset: 0x4889D80 VA: 0x4889D80
	private void set_TerrainCheckIntervalSec(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889D88 Offset: 0x4889D88 VA: 0x4889D88
	public float get_TerrainHeightFollowTimeSec() { }

	[CompilerGenerated]
	// RVA: 0x4889D90 Offset: 0x4889D90 VA: 0x4889D90
	private void set_TerrainHeightFollowTimeSec(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889D98 Offset: 0x4889D98 VA: 0x4889D98
	public float get_TerrainHeightMaxSpeed() { }

	[CompilerGenerated]
	// RVA: 0x4889DA0 Offset: 0x4889DA0 VA: 0x4889DA0
	private void set_TerrainHeightMaxSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889DA8 Offset: 0x4889DA8 VA: 0x4889DA8
	public float get_ExhaustedFlySpeedHorizontal() { }

	[CompilerGenerated]
	// RVA: 0x4889DB0 Offset: 0x4889DB0 VA: 0x4889DB0
	private void set_ExhaustedFlySpeedHorizontal(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889DB8 Offset: 0x4889DB8 VA: 0x4889DB8
	public float get_ExhaustedFlySpeedVertical() { }

	[CompilerGenerated]
	// RVA: 0x4889DC0 Offset: 0x4889DC0 VA: 0x4889DC0
	private void set_ExhaustedFlySpeedVertical(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889DC8 Offset: 0x4889DC8 VA: 0x4889DC8
	public float get_RollHorizontalSpeed() { }

	[CompilerGenerated]
	// RVA: 0x4889DD0 Offset: 0x4889DD0 VA: 0x4889DD0
	private void set_RollHorizontalSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889DD8 Offset: 0x4889DD8 VA: 0x4889DD8
	public float get_RollDurationSec() { }

	[CompilerGenerated]
	// RVA: 0x4889DE0 Offset: 0x4889DE0 VA: 0x4889DE0
	private void set_RollDurationSec(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889DE8 Offset: 0x4889DE8 VA: 0x4889DE8
	public int get_StaminaTickPeriodMS() { }

	[CompilerGenerated]
	// RVA: 0x4889DF0 Offset: 0x4889DF0 VA: 0x4889DF0
	private void set_StaminaTickPeriodMS(int value) { }

	[CompilerGenerated]
	// RVA: 0x4889DF8 Offset: 0x4889DF8 VA: 0x4889DF8
	public string get_ReleaseFallSpeedSteps() { }

	[CompilerGenerated]
	// RVA: 0x4889E00 Offset: 0x4889E00 VA: 0x4889E00
	private void set_ReleaseFallSpeedSteps(string value) { }

	[CompilerGenerated]
	// RVA: 0x4889E08 Offset: 0x4889E08 VA: 0x4889E08
	public float get_BeAimAssistRangeScale() { }

	[CompilerGenerated]
	// RVA: 0x4889E10 Offset: 0x4889E10 VA: 0x4889E10
	private void set_BeAimAssistRangeScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889E18 Offset: 0x4889E18 VA: 0x4889E18
	public float get_BeAimAssistSightRangeScale() { }

	[CompilerGenerated]
	// RVA: 0x4889E20 Offset: 0x4889E20 VA: 0x4889E20
	private void set_BeAimAssistSightRangeScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889E28 Offset: 0x4889E28 VA: 0x4889E28
	public float get_ExhaustedBeAimAssistRangeScale() { }

	[CompilerGenerated]
	// RVA: 0x4889E30 Offset: 0x4889E30 VA: 0x4889E30
	private void set_ExhaustedBeAimAssistRangeScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889E38 Offset: 0x4889E38 VA: 0x4889E38
	public float get_ExhaustedBeAimAssistSightRangeScale() { }

	[CompilerGenerated]
	// RVA: 0x4889E40 Offset: 0x4889E40 VA: 0x4889E40
	private void set_ExhaustedBeAimAssistSightRangeScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x4889E48 Offset: 0x4889E48 VA: 0x4889E48
	public bool get_RollReleaseInterrupt() { }

	[CompilerGenerated]
	// RVA: 0x4889E50 Offset: 0x4889E50 VA: 0x4889E50
	private void set_RollReleaseInterrupt(bool value) { }

	// RVA: 0x4889E58 Offset: 0x4889E58 VA: 0x4889E58 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4889ECC Offset: 0x4889ECC VA: 0x4889ECC Slot: 14
	public uint GetId() { }

	// RVA: 0x4889F24 Offset: 0x4889F24 VA: 0x4889F24 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x488A6F8 Offset: 0x488A6F8 VA: 0x488A6F8
	private float ReadNonNegativeTerrainFloat(string field, string[] headers, string[] values) { }

	// RVA: 0x488AC00 Offset: 0x488AC00 VA: 0x488AC00
	public bool TryGetReleaseFallVSpeedByHeight(float height, out float vSpeed) { }

	// RVA: 0x488A7FC Offset: 0x488A7FC VA: 0x488A7FC
	private void ParseReleaseFallSpeedSteps() { }

	// RVA: 0x488AD18 Offset: 0x488AD18 VA: 0x488AD18
	public FoldWingConfigData Clone() { }

	// RVA: 0x488AE4C Offset: 0x488AE4C VA: 0x488AE4C
	public void .ctor() { }

	// RVA: 0x488AF14 Offset: 0x488AF14 VA: 0x488AF14
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x488AF60 Offset: 0x488AF60 VA: 0x488AF60
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
