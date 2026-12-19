// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[Serializable]
public class TimelineClip : ICurvesOwner, ISerializationCallbackReceiver // TypeDefIndex: 43599
{

	// Fields
	private const int k_LatestVersion = 1;
	[SerializeField]
	[HideInInspector]
	private int m_Version; // 0x10
	public static readonly ClipCaps kDefaultClipCaps; // 0x0
	public static readonly float kDefaultClipDurationInSeconds; // 0x4
	public static readonly double kTimeScaleMin; // 0x8
	public static readonly double kTimeScaleMax; // 0x10
	internal static readonly string kDefaultCurvesName; // 0x18
	internal static readonly double kMinDuration; // 0x20
	internal static readonly double kMaxTimeValue; // 0x28
	[SerializeField]
	private double m_Start; // 0x18
	[SerializeField]
	private double m_ClipIn; // 0x20
	[SerializeField]
	private Object m_Asset; // 0x28
	[FormerlySerializedAs("m_HackDuration")]
	[SerializeField]
	private double m_Duration; // 0x30
	[SerializeField]
	private double m_TimeScale; // 0x38
	[SerializeField]
	private TrackAsset m_ParentTrack; // 0x40
	[SerializeField]
	private double m_EaseInDuration; // 0x48
	[SerializeField]
	private double m_EaseOutDuration; // 0x50
	[SerializeField]
	private double m_BlendInDuration; // 0x58
	[SerializeField]
	private double m_BlendOutDuration; // 0x60
	[SerializeField]
	private AnimationCurve m_MixInCurve; // 0x68
	[SerializeField]
	private AnimationCurve m_MixOutCurve; // 0x70
	[SerializeField]
	private TimelineClip.BlendCurveMode m_BlendInCurveMode; // 0x78
	[SerializeField]
	private TimelineClip.BlendCurveMode m_BlendOutCurveMode; // 0x7C
	[SerializeField]
	private List<string> m_ExposedParameterNames; // 0x80
	[SerializeField]
	private AnimationClip m_AnimationCurves; // 0x88
	[SerializeField]
	private bool m_Recordable; // 0x90
	[SerializeField]
	private TimelineClip.ClipExtrapolation m_PostExtrapolationMode; // 0x94
	[SerializeField]
	private TimelineClip.ClipExtrapolation m_PreExtrapolationMode; // 0x98
	[SerializeField]
	private double m_PostExtrapolationTime; // 0xA0
	[SerializeField]
	private double m_PreExtrapolationTime; // 0xA8
	[SerializeField]
	private string m_DisplayName; // 0xB0

	// Properties
	public bool hasPreExtrapolation { get; }
	public bool hasPostExtrapolation { get; }
	public double timeScale { get; set; }
	public double start { get; set; }
	public double duration { get; set; }
	public double end { get; }
	public double clipIn { get; set; }
	public string displayName { get; set; }
	public double clipAssetDuration { get; }
	public AnimationClip curves { get; set; }
	private string UnityEngine.Timeline.ICurvesOwner.defaultCurvesName { get; }
	public bool hasCurves { get; }
	public Object asset { get; set; }
	private Object UnityEngine.Timeline.ICurvesOwner.assetOwner { get; }
	private TrackAsset UnityEngine.Timeline.ICurvesOwner.targetTrack { get; }
	[Obsolete("underlyingAsset property is obsolete. Use asset property instead", true)]
	public Object underlyingAsset { get; set; }
	[Obsolete("parentTrack is deprecated and will be removed in a future release. Use GetParentTrack() and TimelineClipExtensions::MoveToTrack() or TimelineClipExtensions::TryMoveToTrack() instead.", false)]
	public TrackAsset parentTrack { get; set; }
	public double easeInDuration { get; set; }
	public double easeOutDuration { get; set; }
	[Obsolete("Use easeOutTime instead (UnityUpgradable) -> easeOutTime", true)]
	public double eastOutTime { get; }
	public double easeOutTime { get; }
	public double blendInDuration { get; set; }
	public double blendOutDuration { get; set; }
	public TimelineClip.BlendCurveMode blendInCurveMode { get; set; }
	public TimelineClip.BlendCurveMode blendOutCurveMode { get; set; }
	public bool hasBlendIn { get; }
	public bool hasBlendOut { get; }
	public AnimationCurve mixInCurve { get; set; }
	public float mixInPercentage { get; }
	public double mixInDuration { get; }
	public AnimationCurve mixOutCurve { get; set; }
	public double mixOutTime { get; }
	public double mixOutDuration { get; }
	public float mixOutPercentage { get; }
	public bool recordable { get; set; }
	[Obsolete("exposedParameter is deprecated and will be removed in a future release", true)]
	public List<string> exposedParameters { get; }
	public ClipCaps clipCaps { get; }
	public AnimationClip animationClip { get; }
	public TimelineClip.ClipExtrapolation postExtrapolationMode { get; set; }
	public TimelineClip.ClipExtrapolation preExtrapolationMode { get; set; }
	public double extrapolatedStart { get; }
	public double extrapolatedDuration { get; }

	// Methods

	// RVA: 0x8CE23F8 Offset: 0x8CE23F8 VA: 0x8CE23F8
	private void UpgradeToLatestVersion() { }

	// RVA: 0x8CE2470 Offset: 0x8CE2470 VA: 0x8CE2470
	internal void .ctor(TrackAsset parent) { }

	// RVA: 0x8CE2664 Offset: 0x8CE2664 VA: 0x8CE2664
	public bool get_hasPreExtrapolation() { }

	// RVA: 0x8CE2684 Offset: 0x8CE2684 VA: 0x8CE2684
	public bool get_hasPostExtrapolation() { }

	// RVA: 0x8CE26A4 Offset: 0x8CE26A4 VA: 0x8CE26A4
	public double get_timeScale() { }

	// RVA: 0x8CE28DC Offset: 0x8CE28DC VA: 0x8CE28DC
	public void set_timeScale(double value) { }

	// RVA: 0x8CE29E8 Offset: 0x8CE29E8 VA: 0x8CE29E8
	public double get_start() { }

	// RVA: 0x8CDDE08 Offset: 0x8CDDE08 VA: 0x8CDDE08
	public void set_start(double value) { }

	// RVA: 0x8CE2B38 Offset: 0x8CE2B38 VA: 0x8CE2B38 Slot: 6
	public double get_duration() { }

	// RVA: 0x8CDDF44 Offset: 0x8CDDF44 VA: 0x8CDDF44
	public void set_duration(double value) { }

	// RVA: 0x8CE2B40 Offset: 0x8CE2B40 VA: 0x8CE2B40
	public double get_end() { }

	// RVA: 0x8CE2B50 Offset: 0x8CE2B50 VA: 0x8CE2B50
	public double get_clipIn() { }

	// RVA: 0x8CE2B7C Offset: 0x8CE2B7C VA: 0x8CE2B7C
	public void set_clipIn(double value) { }

	// RVA: 0x8CE2C78 Offset: 0x8CE2C78 VA: 0x8CE2C78
	public string get_displayName() { }

	// RVA: 0x8CE2C80 Offset: 0x8CE2C80 VA: 0x8CE2C80
	public void set_displayName(string value) { }

	// RVA: 0x8CE2C88 Offset: 0x8CE2C88 VA: 0x8CE2C88
	public double get_clipAssetDuration() { }

	// RVA: 0x8CE2D78 Offset: 0x8CE2D78 VA: 0x8CE2D78 Slot: 4
	public AnimationClip get_curves() { }

	// RVA: 0x8CE2D80 Offset: 0x8CE2D80 VA: 0x8CE2D80
	internal void set_curves(AnimationClip value) { }

	// RVA: 0x8CE2D88 Offset: 0x8CE2D88 VA: 0x8CE2D88 Slot: 8
	private string UnityEngine.Timeline.ICurvesOwner.get_defaultCurvesName() { }

	// RVA: 0x8CE2E04 Offset: 0x8CE2E04 VA: 0x8CE2E04 Slot: 5
	public bool get_hasCurves() { }

	// RVA: 0x8CE2EC4 Offset: 0x8CE2EC4 VA: 0x8CE2EC4 Slot: 9
	public Object get_asset() { }

	// RVA: 0x8CE2ECC Offset: 0x8CE2ECC VA: 0x8CE2ECC
	public void set_asset(Object value) { }

	// RVA: 0x8CE2ED4 Offset: 0x8CE2ED4 VA: 0x8CE2ED4 Slot: 10
	private Object UnityEngine.Timeline.ICurvesOwner.get_assetOwner() { }

	// RVA: 0x8CE2EDC Offset: 0x8CE2EDC VA: 0x8CE2EDC Slot: 11
	private TrackAsset UnityEngine.Timeline.ICurvesOwner.get_targetTrack() { }

	// RVA: 0x8CE2EE4 Offset: 0x8CE2EE4 VA: 0x8CE2EE4
	public Object get_underlyingAsset() { }

	// RVA: 0x8CE2EEC Offset: 0x8CE2EEC VA: 0x8CE2EEC
	public void set_underlyingAsset(Object value) { }

	// RVA: 0x8CE2EF0 Offset: 0x8CE2EF0 VA: 0x8CE2EF0
	public TrackAsset get_parentTrack() { }

	// RVA: 0x8CE2EF8 Offset: 0x8CE2EF8 VA: 0x8CE2EF8
	public void set_parentTrack(TrackAsset value) { }

	// RVA: 0x8CE2EFC Offset: 0x8CE2EFC VA: 0x8CE2EFC
	public TrackAsset GetParentTrack() { }

	// RVA: 0x8CE24B0 Offset: 0x8CE24B0 VA: 0x8CE24B0
	internal void SetParentTrack_Internal(TrackAsset newParentTrack) { }

	// RVA: 0x8CE3088 Offset: 0x8CE3088 VA: 0x8CE3088
	public double get_easeInDuration() { }

	// RVA: 0x8CE3190 Offset: 0x8CE3190 VA: 0x8CE3190
	public void set_easeInDuration(double value) { }

	// RVA: 0x8CE32CC Offset: 0x8CE32CC VA: 0x8CE32CC
	public double get_easeOutDuration() { }

	// RVA: 0x8CE33D4 Offset: 0x8CE33D4 VA: 0x8CE33D4
	public void set_easeOutDuration(double value) { }

	// RVA: 0x8CE3510 Offset: 0x8CE3510 VA: 0x8CE3510
	public double get_eastOutTime() { }

	// RVA: 0x8CE3548 Offset: 0x8CE3548 VA: 0x8CE3548
	public double get_easeOutTime() { }

	// RVA: 0x8CE3580 Offset: 0x8CE3580 VA: 0x8CE3580
	public double get_blendInDuration() { }

	// RVA: 0x8CE35AC Offset: 0x8CE35AC VA: 0x8CE35AC
	public void set_blendInDuration(double value) { }

	// RVA: 0x8CE364C Offset: 0x8CE364C VA: 0x8CE364C
	public double get_blendOutDuration() { }

	// RVA: 0x8CE3678 Offset: 0x8CE3678 VA: 0x8CE3678
	public void set_blendOutDuration(double value) { }

	// RVA: 0x8CE3718 Offset: 0x8CE3718 VA: 0x8CE3718
	public TimelineClip.BlendCurveMode get_blendInCurveMode() { }

	// RVA: 0x8CE3720 Offset: 0x8CE3720 VA: 0x8CE3720
	public void set_blendInCurveMode(TimelineClip.BlendCurveMode value) { }

	// RVA: 0x8CE3728 Offset: 0x8CE3728 VA: 0x8CE3728
	public TimelineClip.BlendCurveMode get_blendOutCurveMode() { }

	// RVA: 0x8CE3730 Offset: 0x8CE3730 VA: 0x8CE3730
	public void set_blendOutCurveMode(TimelineClip.BlendCurveMode value) { }

	// RVA: 0x8CE3394 Offset: 0x8CE3394 VA: 0x8CE3394
	public bool get_hasBlendIn() { }

	// RVA: 0x8CE3150 Offset: 0x8CE3150 VA: 0x8CE3150
	public bool get_hasBlendOut() { }

	// RVA: 0x8CE3738 Offset: 0x8CE3738 VA: 0x8CE3738
	public AnimationCurve get_mixInCurve() { }

	// RVA: 0x8CE37E8 Offset: 0x8CE37E8 VA: 0x8CE37E8
	public void set_mixInCurve(AnimationCurve value) { }

	// RVA: 0x8CE37F0 Offset: 0x8CE37F0 VA: 0x8CE37F0
	public float get_mixInPercentage() { }

	// RVA: 0x8CE3860 Offset: 0x8CE3860 VA: 0x8CE3860
	public double get_mixInDuration() { }

	// RVA: 0x8CE38B4 Offset: 0x8CE38B4 VA: 0x8CE38B4
	public AnimationCurve get_mixOutCurve() { }

	// RVA: 0x8CE3964 Offset: 0x8CE3964 VA: 0x8CE3964
	public void set_mixOutCurve(AnimationCurve value) { }

	// RVA: 0x8CE396C Offset: 0x8CE396C VA: 0x8CE396C
	public double get_mixOutTime() { }

	// RVA: 0x8CE39D4 Offset: 0x8CE39D4 VA: 0x8CE39D4
	public double get_mixOutDuration() { }

	// RVA: 0x8CE3A28 Offset: 0x8CE3A28 VA: 0x8CE3A28
	public float get_mixOutPercentage() { }

	// RVA: 0x8CE3A98 Offset: 0x8CE3A98 VA: 0x8CE3A98
	public bool get_recordable() { }

	// RVA: 0x8CE3AA0 Offset: 0x8CE3AA0 VA: 0x8CE3AA0
	internal void set_recordable(bool value) { }

	// RVA: 0x8CE3AA8 Offset: 0x8CE3AA8 VA: 0x8CE3AA8
	public List<string> get_exposedParameters() { }

	// RVA: 0x8CE27A4 Offset: 0x8CE27A4 VA: 0x8CE27A4
	public ClipCaps get_clipCaps() { }

	// RVA: 0x8CE3B44 Offset: 0x8CE3B44 VA: 0x8CE3B44
	internal int Hash() { }

	// RVA: 0x8CE3C2C Offset: 0x8CE3C2C VA: 0x8CE3C2C
	public float EvaluateMixOut(double time) { }

	// RVA: 0x8CE3E78 Offset: 0x8CE3E78 VA: 0x8CE3E78
	public float EvaluateMixIn(double time) { }

	// RVA: 0x8CE37D0 Offset: 0x8CE37D0 VA: 0x8CE37D0
	private static AnimationCurve GetDefaultMixInCurve() { }

	// RVA: 0x8CE394C Offset: 0x8CE394C VA: 0x8CE394C
	private static AnimationCurve GetDefaultMixOutCurve() { }

	// RVA: 0x8CE4078 Offset: 0x8CE4078 VA: 0x8CE4078
	public double ToLocalTime(double time) { }

	// RVA: 0x8CE43FC Offset: 0x8CE43FC VA: 0x8CE43FC
	public double ToLocalTimeUnbound(double time) { }

	// RVA: 0x8CE4458 Offset: 0x8CE4458 VA: 0x8CE4458
	internal double FromLocalTimeUnbound(double time) { }

	// RVA: 0x8CE44A8 Offset: 0x8CE44A8 VA: 0x8CE44A8
	public AnimationClip get_animationClip() { }

	// RVA: 0x8CE29F0 Offset: 0x8CE29F0 VA: 0x8CE29F0
	private static double SanitizeTimeValue(double value, double defaultValue) { }

	// RVA: 0x8CE4604 Offset: 0x8CE4604 VA: 0x8CE4604
	public TimelineClip.ClipExtrapolation get_postExtrapolationMode() { }

	// RVA: 0x8CDE204 Offset: 0x8CDE204 VA: 0x8CDE204
	internal void set_postExtrapolationMode(TimelineClip.ClipExtrapolation value) { }

	// RVA: 0x8CE463C Offset: 0x8CE463C VA: 0x8CE463C
	public TimelineClip.ClipExtrapolation get_preExtrapolationMode() { }

	// RVA: 0x8CDE1CC Offset: 0x8CDE1CC VA: 0x8CDE1CC
	internal void set_preExtrapolationMode(TimelineClip.ClipExtrapolation value) { }

	// RVA: 0x8CE4674 Offset: 0x8CE4674 VA: 0x8CE4674
	internal void SetPostExtrapolationTime(double time) { }

	// RVA: 0x8CE467C Offset: 0x8CE467C VA: 0x8CE467C
	internal void SetPreExtrapolationTime(double time) { }

	// RVA: 0x8CE4684 Offset: 0x8CE4684 VA: 0x8CE4684
	public bool IsExtrapolatedTime(double sequenceTime) { }

	// RVA: 0x8CE41BC Offset: 0x8CE41BC VA: 0x8CE41BC
	public bool IsPreExtrapolatedTime(double sequenceTime) { }

	// RVA: 0x8CE438C Offset: 0x8CE438C VA: 0x8CE438C
	public bool IsPostExtrapolatedTime(double sequenceTime) { }

	// RVA: 0x8CE4738 Offset: 0x8CE4738 VA: 0x8CE4738
	public double get_extrapolatedStart() { }

	// RVA: 0x8CE4750 Offset: 0x8CE4750 VA: 0x8CE4750
	public double get_extrapolatedDuration() { }

	// RVA: 0x8CE4224 Offset: 0x8CE4224 VA: 0x8CE4224
	private static double GetExtrapolatedTime(double time, TimelineClip.ClipExtrapolation mode, double duration) { }

	// RVA: 0x8CE483C Offset: 0x8CE483C VA: 0x8CE483C Slot: 7
	public void CreateCurves(string curvesClipName) { }

	// RVA: 0x8CE495C Offset: 0x8CE495C VA: 0x8CE495C Slot: 12
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x8CE4968 Offset: 0x8CE4968 VA: 0x8CE4968 Slot: 13
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: 0x8CE49A4 Offset: 0x8CE49A4 VA: 0x8CE49A4 Slot: 3
	public override string ToString() { }

	// RVA: 0x8CE4BC0 Offset: 0x8CE4BC0 VA: 0x8CE4BC0
	public void ConformEaseValues() { }

	// RVA: 0x8CE4D68 Offset: 0x8CE4D68 VA: 0x8CE4D68
	private static double CalculateEasingRatio(double easeIn, double easeOut) { }

	// RVA: 0x8CE29E4 Offset: 0x8CE29E4 VA: 0x8CE29E4
	private void UpdateDirty(double oldValue, double newValue) { }

	// RVA: 0x8CE4E7C Offset: 0x8CE4E7C VA: 0x8CE4E7C
	private static void .cctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
private enum Versions // TypeDefIndex: 43595
{

	// Fields
	public int value__; // 0x0
	public const TimelineClip.Versions Initial = 0;
	public const TimelineClip.Versions ClipInFromGlobalToLocal = 1;
}

// Dll : Unity.Timeline.dll
// Namespace: 
private static class TimelineClipUpgrade // TypeDefIndex: 43596
{

	// Methods

	// RVA: 0x8CE2434 Offset: 0x8CE2434 VA: 0x8CE2434
	public static void UpgradeClipInFromGlobalToLocal(TimelineClip clip) { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
public enum ClipExtrapolation // TypeDefIndex: 43597
{

	// Fields
	public int value__; // 0x0
	public const TimelineClip.ClipExtrapolation None = 0;
	public const TimelineClip.ClipExtrapolation Hold = 1;
	public const TimelineClip.ClipExtrapolation Loop = 2;
	public const TimelineClip.ClipExtrapolation PingPong = 3;
	public const TimelineClip.ClipExtrapolation Continue = 4;
}

// Dll : Unity.Timeline.dll
// Namespace: 
public enum BlendCurveMode // TypeDefIndex: 43598
{

	// Fields
	public int value__; // 0x0
	public const TimelineClip.BlendCurveMode Auto = 0;
	public const TimelineClip.BlendCurveMode Manual = 1;
}
