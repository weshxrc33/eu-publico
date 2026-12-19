// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponGunFeelProfileData : CSVBaseData, IGetId // TypeDefIndex: 12031
{

	// Fields
	public float[] adsRecoilPitchCurve; // 0x10
	public float[] hipSoftAssistStrengthCurve; // 0x18
	public float[] hipSoftAssistRegionWeights; // 0x20
	public float[] adsSoftAssistStrengthCurve; // 0x28
	public float[] adsSoftAssistRegionWeights; // 0x30
	public float[] fireMoveRecoverCurve; // 0x38
	public float[] adsRecoilYawCurve; // 0x40
	public float[] recoilReturnCurve; // 0x48
	public float[] hipShotSpreadCurve; // 0x50
	public float[] hipSpreadRecoverCurve; // 0x58
	public float[] adsShotSpreadCurve; // 0x60
	public float[] hipRecoilPitchCurve; // 0x68
	public float[] adsSpreadRecoverCurve; // 0x70
	public float[] adsSettleCurve; // 0x78
	public float[] hipRecoilYawCurve; // 0x80
	public float visualPitchScale; // 0x88
	public float visualFollowRealRecoil; // 0x8C
	public float hipRecoilPitchNoise; // 0x90
	public float adsSoftAssistMaxCancelHorizontalRatio; // 0x94
	public float adsSoftAssistMaxCancelVerticalRatio; // 0x98
	public float adsSoftAssistBlendRatio; // 0x9C
	public float adsSoftAssistMaxYawPerShot; // 0xA0
	public uint fireMovePenaltyMode; // 0xA4
	public float adsSoftAssistOuterAngle; // 0xA8
	public float adsSoftAssistBestAngle; // 0xAC
	public float adsSoftAssistInnerAngle; // 0xB0
	public float adsSoftAssistSustainStrength; // 0xB4
	public float crouchRecoilScale; // 0xB8
	public float hipRecoilPitchMax; // 0xBC
	public float hipSoftAssistMaxCancelHorizontalRatio; // 0xC0
	public float hipSoftAssistMaxCancelVerticalRatio; // 0xC4
	public float hipSoftAssistBlendRatio; // 0xC8
	public float hipSoftAssistMaxYawPerShot; // 0xCC
	public float hipSoftAssistMaxPitchPerShot; // 0xD0
	public float hipSoftAssistOuterAngle; // 0xD4
	public float hipSoftAssistBestAngle; // 0xD8
	public float hipSoftAssistInnerAngle; // 0xDC
	public float sightUIActionRatio; // 0xE0
	public float hipRecoilYawScale; // 0xE4
	public float softAssistSequentialSmoothingTime; // 0xE8
	public float softAssistOpposeInputScale; // 0xEC
	public float softAssistInputOpposeThreshold; // 0xF0
	public float hipSoftAssistSustainStrength; // 0xF4
	public float softAssistInputThreshold; // 0xF8
	public float softAssistInputAttenuation; // 0xFC
	public float softAssistLostStrengthScale; // 0x100
	public float softAssistTargetKeepTime; // 0x104
	public float recoilReturnInputThreshold; // 0x108
	public uint adsSettleCurveType; // 0x10C
	public float adsSettleTime; // 0x110
	public float adsSettleSpreadEnd; // 0x114
	public float adsSettleSpreadStart; // 0x118
	public float adsSpreadRecoverTime; // 0x11C
	public uint adsSpreadRecoverCurveType; // 0x120
	public float hipRecoilPitchMin; // 0x124
	public float adsSpreadRecoverDelay; // 0x128
	public float adsSpreadClampMax; // 0x12C
	public float adsSpreadClampMin; // 0x130
	public float recoilReturnDelay; // 0x134
	public float adsSpreadStepPerSecond; // 0x138
	public float adsSpreadStepPerShot; // 0x13C
	public float adsSpreadLimit; // 0x140
	public float adsSpreadStart; // 0x144
	public float recoilReturnTime; // 0x148
	public uint hipSpreadRecoverCurveType; // 0x14C
	public float hipSpreadRecoverTime; // 0x150
	public float hipSpreadRecoverDelay; // 0x154
	public float hipSpreadClampMax; // 0x158
	public float hipSpreadClampMin; // 0x15C
	public float hipSpreadStepPerSecond; // 0x160
	public float sightUIActionRecoveryRatio; // 0x164
	public float hipSpreadStepPerShot; // 0x168
	public float hipSpreadLimit; // 0x16C
	public float hipSpreadStart; // 0x170
	public float adsRecoilStableYawNoise; // 0x174
	public float adsRecoilStablePitchNoise; // 0x178
	public float adsRecoilMaxYawOffset; // 0x17C
	public float adsRecoilMaxPitchOffset; // 0x180
	public float adsRecoilTrendChangeChance; // 0x184
	public float adsRecoilTrendYawStep; // 0x188
	public float adsRecoilYawNoise; // 0x18C
	public float adsRecoilPitchNoise; // 0x190
	public float hipRecoilYawMin; // 0x194
	public float adsRecoilYawMin; // 0x198
	public float adsRecoilPitchMax; // 0x19C
	public uint strongAimAssistShot; // 0x1A0
	public float adsSoftAssistMaxPitchPerShot; // 0x1A4
	public float adsRecoilPitchScale; // 0x1A8
	public uint profile_id; // 0x1AC
	public float hipRecoilStableYawNoise; // 0x1B0
	public float hipRecoilYawMax; // 0x1B4
	public float hipRecoilStablePitchNoise; // 0x1B8
	public float hipRecoilMaxYawOffset; // 0x1BC
	public float hipRecoilMaxPitchOffset; // 0x1C0
	public float hipRecoilTrendChangeChance; // 0x1C4
	public float hipRecoilYawNoise; // 0x1C8
	public float hipRecoilTrendYawStep; // 0x1CC
	public float fireMoveStackLimit; // 0x1D0
	public float fireMoveStackStep; // 0x1D4
	public float adsRecoilYawScale; // 0x1D8
	public float adsRecoilPitchMin; // 0x1DC
	public float adsRecoilYawMax; // 0x1E0
	public float recoilShotResetTime; // 0x1E4
	public float hipRecoilPitchScale; // 0x1E8
	public float visualMaxPitch; // 0x1EC
	public float visualMaxYaw; // 0x1F0
	public float visualSpringStiffness; // 0x1F4
	public float fireMoveHoldTime; // 0x1F8
	public uint recoilReturnCurveType; // 0x1FC
	public float fireMoveRecoverTime; // 0x200
	public uint fireMoveRecoverCurveType; // 0x204
	public float recoilReturnRatio; // 0x208
	public float visualSpringDamping; // 0x20C
	public float visualYawScale; // 0x210
	public bool enableRecoil; // 0x214
	public bool enableVisualRecoil; // 0x215
	public bool enableFireMoveCurve; // 0x216
	public bool enableLegacyCameraShake; // 0x217
	public bool enableGunFeel; // 0x218
	public bool softAssistRespectInputDirection; // 0x219
	public bool enableSpread; // 0x21A
	public bool enableSoftAssist; // 0x21B
	public bool enableAdsSettle; // 0x21C

	// Methods

	// RVA: 0x519B9E4 Offset: 0x519B9E4 VA: 0x519B9E4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x519BA40 Offset: 0x519BA40 VA: 0x519BA40 Slot: 14
	public uint GetId() { }

	// RVA: 0x519BA98 Offset: 0x519BA98 VA: 0x519BA98 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x519BAF0 Offset: 0x519BAF0 VA: 0x519BAF0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x519BB48 Offset: 0x519BB48 VA: 0x519BB48 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x519CAE4 Offset: 0x519CAE4 VA: 0x519CAE4
	public void .ctor() { }

	// RVA: 0x519CB6C Offset: 0x519CB6C VA: 0x519CB6C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x519CBB8 Offset: 0x519CBB8 VA: 0x519CBB8
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x519CBC0 Offset: 0x519CBC0 VA: 0x519CBC0
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x519CBC8 Offset: 0x519CBC8 VA: 0x519CBC8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
