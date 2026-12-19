// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSparkDescRes // TypeDefIndex: 9838
{

	// Fields
	[ProtoMember(1)]
	public List<SparkActiveDesc> spark_active_descs; // 0x10
	[ProtoMember(2)]
	public List<SparkLevelAwardDesc> spark_level_award_descs; // 0x18
	[ProtoMember(3)]
	public List<SparkColorWheelDesc> spark_color_wheel_descs; // 0x20
	[ProtoMember(4)]
	public SparkExpSettingDesc spark_exp_setting_desc; // 0x28
	[ProtoMember(5)]
	public List<SparkGradientConfigDesc> spark_gradient_config_descs; // 0x30

	// Methods

	// RVA: 0x3DB4224 Offset: 0x3DB4224 VA: 0x3DB4224
	public void .ctor() { }
}
