// Dll : mscorlib.dll
// Namespace: System
[NonVersionable]
[Serializable]
public struct Nullable<T> // TypeDefIndex: 40040
{

	// Fields
	private readonly bool hasValue; // 0x0
	internal T value; // 0x0

	// Properties
	public bool HasValue { get; }
	public T Value { get; }

	// Methods

	[NonVersionable]
	// RVA: -1 Offset: -1
	public void .ctor(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8454DC0 Offset: 0x8454DC0 VA: 0x8454DC0
	|-Nullable<bool>..ctor
	|
	|-RVA: 0x84555E8 Offset: 0x84555E8 VA: 0x84555E8
	|-Nullable<Bounds>..ctor
	|
	|-RVA: 0x8455F10 Offset: 0x8455F10 VA: 0x8455F10
	|-Nullable<char>..ctor
	|
	|-RVA: 0x8456738 Offset: 0x8456738 VA: 0x8456738
	|-Nullable<Color>..ctor
	|
	|-RVA: 0x8457D44 Offset: 0x8457D44 VA: 0x8457D44
	|-Nullable<Color32>..ctor
	|
	|-RVA: 0x8458588 Offset: 0x8458588 VA: 0x8458588
	|-Nullable<DateTime>..ctor
	|
	|-RVA: 0x8458D94 Offset: 0x8458D94 VA: 0x8458D94
	|-Nullable<DateTimeOffset>..ctor
	|
	|-RVA: 0x8459604 Offset: 0x8459604 VA: 0x8459604
	|-Nullable<Decimal>..ctor
	|
	|-RVA: 0x8459F00 Offset: 0x8459F00 VA: 0x8459F00
	|-Nullable<double>..ctor
	|
	|-RVA: 0x845A658 Offset: 0x845A658 VA: 0x845A658
	|-Nullable<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x845AF50 Offset: 0x845AF50 VA: 0x845AF50
	|-Nullable<int>..ctor
	|
	|-RVA: 0x845B700 Offset: 0x845B700 VA: 0x845B700
	|-Nullable<Int32Enum>..ctor
	|
	|-RVA: 0x845BE14 Offset: 0x845BE14 VA: 0x845BE14
	|-Nullable<long>..ctor
	|
	|-RVA: 0x845C5A8 Offset: 0x845C5A8 VA: 0x845C5A8
	|-Nullable<PrivilegeKey>..ctor
	|
	|-RVA: 0x845CD2C Offset: 0x845CD2C VA: 0x845CD2C
	|-Nullable<Quaternion>..ctor
	|
	|-RVA: 0x845D4EC Offset: 0x845D4EC VA: 0x845D4EC
	|-Nullable<RegexPrefix>..ctor
	|
	|-RVA: 0x845DEF8 Offset: 0x845DEF8 VA: 0x845DEF8
	|-Nullable<ResourceID>..ctor
	|
	|-RVA: 0x845E720 Offset: 0x845E720 VA: 0x845E720
	|-Nullable<float>..ctor
	|
	|-RVA: 0x845EECC Offset: 0x845EECC VA: 0x845EECC
	|-Nullable<TimeSpan>..ctor
	|
	|-RVA: 0x845F6D8 Offset: 0x845F6D8 VA: 0x845F6D8
	|-Nullable<uint>..ctor
	|
	|-RVA: 0x845FE88 Offset: 0x845FE88 VA: 0x845FE88
	|-Nullable<ulong>..ctor
	|
	|-RVA: 0x846061C Offset: 0x846061C VA: 0x846061C
	|-Nullable<Vector2>..ctor
	|
	|-RVA: 0x8460DEC Offset: 0x8460DEC VA: 0x8460DEC
	|-Nullable<Vector2Int>..ctor
	|
	|-RVA: 0x846160C Offset: 0x846160C VA: 0x846160C
	|-Nullable<Vector3>..ctor
	|
	|-RVA: 0x8461E5C Offset: 0x8461E5C VA: 0x8461E5C
	|-Nullable<Vector4>..ctor
	|
	|-RVA: 0x846268C Offset: 0x846268C VA: 0x846268C
	|-Nullable<__Il2CppFullySharedGenericStructType>..ctor
	|
	|-RVA: 0x8464CF0 Offset: 0x8464CF0 VA: 0x8464CF0
	|-Nullable<UIModelCloseFriendSharedSkill.RequestParams>..ctor
	*/

	[NonVersionable]
	// RVA: -1 Offset: -1
	public bool get_HasValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8454DD8 Offset: 0x8454DD8 VA: 0x8454DD8
	|-Nullable<bool>.get_HasValue
	|
	|-RVA: 0x8455618 Offset: 0x8455618 VA: 0x8455618
	|-Nullable<Bounds>.get_HasValue
	|
	|-RVA: 0x8455F28 Offset: 0x8455F28 VA: 0x8455F28
	|-Nullable<char>.get_HasValue
	|
	|-RVA: 0x8456758 Offset: 0x8456758 VA: 0x8456758
	|-Nullable<Color>.get_HasValue
	|
	|-RVA: 0x8457D5C Offset: 0x8457D5C VA: 0x8457D5C
	|-Nullable<Color32>.get_HasValue
	|
	|-RVA: 0x84585A0 Offset: 0x84585A0 VA: 0x84585A0
	|-Nullable<DateTime>.get_HasValue
	|
	|-RVA: 0x8458DAC Offset: 0x8458DAC VA: 0x8458DAC
	|-Nullable<DateTimeOffset>.get_HasValue
	|
	|-RVA: 0x845961C Offset: 0x845961C VA: 0x845961C
	|-Nullable<Decimal>.get_HasValue
	|
	|-RVA: 0x8459F18 Offset: 0x8459F18 VA: 0x8459F18
	|-Nullable<double>.get_HasValue
	|
	|-RVA: 0x845A688 Offset: 0x845A688 VA: 0x845A688
	|-Nullable<HMGPJFPFGNN>.get_HasValue
	|
	|-RVA: 0x845AF68 Offset: 0x845AF68 VA: 0x845AF68
	|-Nullable<int>.get_HasValue
	|
	|-RVA: 0x845B718 Offset: 0x845B718 VA: 0x845B718
	|-Nullable<Int32Enum>.get_HasValue
	|
	|-RVA: 0x845BE2C Offset: 0x845BE2C VA: 0x845BE2C
	|-Nullable<long>.get_HasValue
	|
	|-RVA: 0x845C5C0 Offset: 0x845C5C0 VA: 0x845C5C0
	|-Nullable<PrivilegeKey>.get_HasValue
	|
	|-RVA: 0x845CD4C Offset: 0x845CD4C VA: 0x845CD4C
	|-Nullable<Quaternion>.get_HasValue
	|
	|-RVA: 0x845D58C Offset: 0x845D58C VA: 0x845D58C
	|-Nullable<RegexPrefix>.get_HasValue
	|
	|-RVA: 0x845DF10 Offset: 0x845DF10 VA: 0x845DF10
	|-Nullable<ResourceID>.get_HasValue
	|
	|-RVA: 0x845E738 Offset: 0x845E738 VA: 0x845E738
	|-Nullable<float>.get_HasValue
	|
	|-RVA: 0x845EEE4 Offset: 0x845EEE4 VA: 0x845EEE4
	|-Nullable<TimeSpan>.get_HasValue
	|
	|-RVA: 0x845F6F0 Offset: 0x845F6F0 VA: 0x845F6F0
	|-Nullable<uint>.get_HasValue
	|
	|-RVA: 0x845FEA0 Offset: 0x845FEA0 VA: 0x845FEA0
	|-Nullable<ulong>.get_HasValue
	|
	|-RVA: 0x8460634 Offset: 0x8460634 VA: 0x8460634
	|-Nullable<Vector2>.get_HasValue
	|
	|-RVA: 0x8460E04 Offset: 0x8460E04 VA: 0x8460E04
	|-Nullable<Vector2Int>.get_HasValue
	|
	|-RVA: 0x846162C Offset: 0x846162C VA: 0x846162C
	|-Nullable<Vector3>.get_HasValue
	|
	|-RVA: 0x8461E7C Offset: 0x8461E7C VA: 0x8461E7C
	|-Nullable<Vector4>.get_HasValue
	|
	|-RVA: 0x8462A58 Offset: 0x8462A58 VA: 0x8462A58
	|-Nullable<__Il2CppFullySharedGenericStructType>.get_HasValue
	|
	|-RVA: 0x8464D08 Offset: 0x8464D08 VA: 0x8464D08
	|-Nullable<UIModelCloseFriendSharedSkill.RequestParams>.get_HasValue
	*/

	// RVA: -1 Offset: -1
	public T get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8454DE8 Offset: 0x8454DE8 VA: 0x8454DE8
	|-Nullable<bool>.get_Value
	|
	|-RVA: 0x8455628 Offset: 0x8455628 VA: 0x8455628
	|-Nullable<Bounds>.get_Value
	|
	|-RVA: 0x8455F38 Offset: 0x8455F38 VA: 0x8455F38
	|-Nullable<char>.get_Value
	|
	|-RVA: 0x8456768 Offset: 0x8456768 VA: 0x8456768
	|-Nullable<Color>.get_Value
	|
	|-RVA: 0x8457D6C Offset: 0x8457D6C VA: 0x8457D6C
	|-Nullable<Color32>.get_Value
	|
	|-RVA: 0x84585B0 Offset: 0x84585B0 VA: 0x84585B0
	|-Nullable<DateTime>.get_Value
	|
	|-RVA: 0x8458DBC Offset: 0x8458DBC VA: 0x8458DBC
	|-Nullable<DateTimeOffset>.get_Value
	|
	|-RVA: 0x845962C Offset: 0x845962C VA: 0x845962C
	|-Nullable<Decimal>.get_Value
	|
	|-RVA: 0x8459F28 Offset: 0x8459F28 VA: 0x8459F28
	|-Nullable<double>.get_Value
	|
	|-RVA: 0x845A698 Offset: 0x845A698 VA: 0x845A698
	|-Nullable<HMGPJFPFGNN>.get_Value
	|
	|-RVA: 0x845AF78 Offset: 0x845AF78 VA: 0x845AF78
	|-Nullable<int>.get_Value
	|
	|-RVA: 0x845B728 Offset: 0x845B728 VA: 0x845B728
	|-Nullable<Int32Enum>.get_Value
	|
	|-RVA: 0x845BE3C Offset: 0x845BE3C VA: 0x845BE3C
	|-Nullable<long>.get_Value
	|
	|-RVA: 0x845C5D0 Offset: 0x845C5D0 VA: 0x845C5D0
	|-Nullable<PrivilegeKey>.get_Value
	|
	|-RVA: 0x845CD5C Offset: 0x845CD5C VA: 0x845CD5C
	|-Nullable<Quaternion>.get_Value
	|
	|-RVA: 0x845D5C8 Offset: 0x845D5C8 VA: 0x845D5C8
	|-Nullable<RegexPrefix>.get_Value
	|
	|-RVA: 0x845DF20 Offset: 0x845DF20 VA: 0x845DF20
	|-Nullable<ResourceID>.get_Value
	|
	|-RVA: 0x845E748 Offset: 0x845E748 VA: 0x845E748
	|-Nullable<float>.get_Value
	|
	|-RVA: 0x845EEF4 Offset: 0x845EEF4 VA: 0x845EEF4
	|-Nullable<TimeSpan>.get_Value
	|
	|-RVA: 0x845F700 Offset: 0x845F700 VA: 0x845F700
	|-Nullable<uint>.get_Value
	|
	|-RVA: 0x845FEB0 Offset: 0x845FEB0 VA: 0x845FEB0
	|-Nullable<ulong>.get_Value
	|
	|-RVA: 0x8460644 Offset: 0x8460644 VA: 0x8460644
	|-Nullable<Vector2>.get_Value
	|
	|-RVA: 0x8460E14 Offset: 0x8460E14 VA: 0x8460E14
	|-Nullable<Vector2Int>.get_Value
	|
	|-RVA: 0x846163C Offset: 0x846163C VA: 0x846163C
	|-Nullable<Vector3>.get_Value
	|
	|-RVA: 0x8461E8C Offset: 0x8461E8C VA: 0x8461E8C
	|-Nullable<Vector4>.get_Value
	|
	|-RVA: 0x8462CE8 Offset: 0x8462CE8 VA: 0x8462CE8
	|-Nullable<__Il2CppFullySharedGenericStructType>.get_Value
	|
	|-RVA: 0x8464D18 Offset: 0x8464D18 VA: 0x8464D18
	|-Nullable<UIModelCloseFriendSharedSkill.RequestParams>.get_Value
	*/

	[NonVersionable]
	// RVA: -1 Offset: -1
	public T GetValueOrDefault() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8454E20 Offset: 0x8454E20 VA: 0x8454E20
	|-Nullable<bool>.GetValueOrDefault
	|
	|-RVA: 0x845567C Offset: 0x845567C VA: 0x845567C
	|-Nullable<Bounds>.GetValueOrDefault
	|
	|-RVA: 0x8455F70 Offset: 0x8455F70 VA: 0x8455F70
	|-Nullable<char>.GetValueOrDefault
	|
	|-RVA: 0x84567A8 Offset: 0x84567A8 VA: 0x84567A8
	|-Nullable<Color>.GetValueOrDefault
	|
	|-RVA: 0x8457DA4 Offset: 0x8457DA4 VA: 0x8457DA4
	|-Nullable<Color32>.GetValueOrDefault
	|
	|-RVA: 0x84585E8 Offset: 0x84585E8 VA: 0x84585E8
	|-Nullable<DateTime>.GetValueOrDefault
	|
	|-RVA: 0x8458DF8 Offset: 0x8458DF8 VA: 0x8458DF8
	|-Nullable<DateTimeOffset>.GetValueOrDefault
	|
	|-RVA: 0x8459668 Offset: 0x8459668 VA: 0x8459668
	|-Nullable<Decimal>.GetValueOrDefault
	|
	|-RVA: 0x8459F60 Offset: 0x8459F60 VA: 0x8459F60
	|-Nullable<double>.GetValueOrDefault
	|
	|-RVA: 0x845A6EC Offset: 0x845A6EC VA: 0x845A6EC
	|-Nullable<HMGPJFPFGNN>.GetValueOrDefault
	|
	|-RVA: 0x845AFB0 Offset: 0x845AFB0 VA: 0x845AFB0
	|-Nullable<int>.GetValueOrDefault
	|
	|-RVA: 0x845B760 Offset: 0x845B760 VA: 0x845B760
	|-Nullable<Int32Enum>.GetValueOrDefault
	|
	|-RVA: 0x845BE74 Offset: 0x845BE74 VA: 0x845BE74
	|-Nullable<long>.GetValueOrDefault
	|
	|-RVA: 0x845C608 Offset: 0x845C608 VA: 0x845C608
	|-Nullable<PrivilegeKey>.GetValueOrDefault
	|
	|-RVA: 0x845CD9C Offset: 0x845CD9C VA: 0x845CD9C
	|-Nullable<Quaternion>.GetValueOrDefault
	|
	|-RVA: 0x845D62C Offset: 0x845D62C VA: 0x845D62C
	|-Nullable<RegexPrefix>.GetValueOrDefault
	|
	|-RVA: 0x845DF58 Offset: 0x845DF58 VA: 0x845DF58
	|-Nullable<ResourceID>.GetValueOrDefault
	|
	|-RVA: 0x845E780 Offset: 0x845E780 VA: 0x845E780
	|-Nullable<float>.GetValueOrDefault
	|
	|-RVA: 0x845EF2C Offset: 0x845EF2C VA: 0x845EF2C
	|-Nullable<TimeSpan>.GetValueOrDefault
	|
	|-RVA: 0x845F738 Offset: 0x845F738 VA: 0x845F738
	|-Nullable<uint>.GetValueOrDefault
	|
	|-RVA: 0x845FEE8 Offset: 0x845FEE8 VA: 0x845FEE8
	|-Nullable<ulong>.GetValueOrDefault
	|
	|-RVA: 0x846067C Offset: 0x846067C VA: 0x846067C
	|-Nullable<Vector2>.GetValueOrDefault
	|
	|-RVA: 0x8460E4C Offset: 0x8460E4C VA: 0x8460E4C
	|-Nullable<Vector2Int>.GetValueOrDefault
	|
	|-RVA: 0x846167C Offset: 0x846167C VA: 0x846167C
	|-Nullable<Vector3>.GetValueOrDefault
	|
	|-RVA: 0x8461ECC Offset: 0x8461ECC VA: 0x8461ECC
	|-Nullable<Vector4>.GetValueOrDefault
	|
	|-RVA: 0x8463050 Offset: 0x8463050 VA: 0x8463050
	|-Nullable<__Il2CppFullySharedGenericStructType>.GetValueOrDefault
	|
	|-RVA: 0x8464D50 Offset: 0x8464D50 VA: 0x8464D50
	|-Nullable<UIModelCloseFriendSharedSkill.RequestParams>.GetValueOrDefault
	*/

	[NonVersionable]
	// RVA: -1 Offset: -1
	public T GetValueOrDefault(T defaultValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8454E30 Offset: 0x8454E30 VA: 0x8454E30
	|-Nullable<bool>.GetValueOrDefault
	|
	|-RVA: 0x84556A4 Offset: 0x84556A4 VA: 0x84556A4
	|-Nullable<Bounds>.GetValueOrDefault
	|
	|-RVA: 0x8455F80 Offset: 0x8455F80 VA: 0x8455F80
	|-Nullable<char>.GetValueOrDefault
	|
	|-RVA: 0x84567C0 Offset: 0x84567C0 VA: 0x84567C0
	|-Nullable<Color>.GetValueOrDefault
	|
	|-RVA: 0x8457DB4 Offset: 0x8457DB4 VA: 0x8457DB4
	|-Nullable<Color32>.GetValueOrDefault
	|
	|-RVA: 0x84585F8 Offset: 0x84585F8 VA: 0x84585F8
	|-Nullable<DateTime>.GetValueOrDefault
	|
	|-RVA: 0x8458E10 Offset: 0x8458E10 VA: 0x8458E10
	|-Nullable<DateTimeOffset>.GetValueOrDefault
	|
	|-RVA: 0x8459680 Offset: 0x8459680 VA: 0x8459680
	|-Nullable<Decimal>.GetValueOrDefault
	|
	|-RVA: 0x8459F70 Offset: 0x8459F70 VA: 0x8459F70
	|-Nullable<double>.GetValueOrDefault
	|
	|-RVA: 0x845A714 Offset: 0x845A714 VA: 0x845A714
	|-Nullable<HMGPJFPFGNN>.GetValueOrDefault
	|
	|-RVA: 0x845AFC0 Offset: 0x845AFC0 VA: 0x845AFC0
	|-Nullable<int>.GetValueOrDefault
	|
	|-RVA: 0x845B770 Offset: 0x845B770 VA: 0x845B770
	|-Nullable<Int32Enum>.GetValueOrDefault
	|
	|-RVA: 0x845BE84 Offset: 0x845BE84 VA: 0x845BE84
	|-Nullable<long>.GetValueOrDefault
	|
	|-RVA: 0x845C618 Offset: 0x845C618 VA: 0x845C618
	|-Nullable<PrivilegeKey>.GetValueOrDefault
	|
	|-RVA: 0x845CDB4 Offset: 0x845CDB4 VA: 0x845CDB4
	|-Nullable<Quaternion>.GetValueOrDefault
	|
	|-RVA: 0x845D66C Offset: 0x845D66C VA: 0x845D66C
	|-Nullable<RegexPrefix>.GetValueOrDefault
	|
	|-RVA: 0x845DF68 Offset: 0x845DF68 VA: 0x845DF68
	|-Nullable<ResourceID>.GetValueOrDefault
	|
	|-RVA: 0x845E790 Offset: 0x845E790 VA: 0x845E790
	|-Nullable<float>.GetValueOrDefault
	|
	|-RVA: 0x845EF3C Offset: 0x845EF3C VA: 0x845EF3C
	|-Nullable<TimeSpan>.GetValueOrDefault
	|
	|-RVA: 0x845F748 Offset: 0x845F748 VA: 0x845F748
	|-Nullable<uint>.GetValueOrDefault
	|
	|-RVA: 0x845FEF8 Offset: 0x845FEF8 VA: 0x845FEF8
	|-Nullable<ulong>.GetValueOrDefault
	|
	|-RVA: 0x846068C Offset: 0x846068C VA: 0x846068C
	|-Nullable<Vector2>.GetValueOrDefault
	|
	|-RVA: 0x8460E5C Offset: 0x8460E5C VA: 0x8460E5C
	|-Nullable<Vector2Int>.GetValueOrDefault
	|
	|-RVA: 0x8461694 Offset: 0x8461694 VA: 0x8461694
	|-Nullable<Vector3>.GetValueOrDefault
	|
	|-RVA: 0x8461EE4 Offset: 0x8461EE4 VA: 0x8461EE4
	|-Nullable<Vector4>.GetValueOrDefault
	|
	|-RVA: 0x84633D8 Offset: 0x84633D8 VA: 0x84633D8
	|-Nullable<__Il2CppFullySharedGenericStructType>.GetValueOrDefault
	|
	|-RVA: 0x8464D60 Offset: 0x8464D60 VA: 0x8464D60
	|-Nullable<UIModelCloseFriendSharedSkill.RequestParams>.GetValueOrDefault
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8454E50 Offset: 0x8454E50 VA: 0x8454E50
	|-Nullable<bool>.Equals
	|
	|-RVA: 0x84556D8 Offset: 0x84556D8 VA: 0x84556D8
	|-Nullable<Bounds>.Equals
	|
	|-RVA: 0x8455FA0 Offset: 0x8455FA0 VA: 0x8455FA0
	|-Nullable<char>.Equals
	|
	|-RVA: 0x84567E4 Offset: 0x84567E4 VA: 0x84567E4
	|-Nullable<Color>.Equals
	|
	|-RVA: 0x8457DD4 Offset: 0x8457DD4 VA: 0x8457DD4
	|-Nullable<Color32>.Equals
	|
	|-RVA: 0x8458618 Offset: 0x8458618 VA: 0x8458618
	|-Nullable<DateTime>.Equals
	|
	|-RVA: 0x8458E38 Offset: 0x8458E38 VA: 0x8458E38
	|-Nullable<DateTimeOffset>.Equals
	|
	|-RVA: 0x84596A8 Offset: 0x84596A8 VA: 0x84596A8
	|-Nullable<Decimal>.Equals
	|
	|-RVA: 0x8459F8C Offset: 0x8459F8C VA: 0x8459F8C
	|-Nullable<double>.Equals
	|
	|-RVA: 0x845A748 Offset: 0x845A748 VA: 0x845A748
	|-Nullable<HMGPJFPFGNN>.Equals
	|
	|-RVA: 0x845AFE0 Offset: 0x845AFE0 VA: 0x845AFE0
	|-Nullable<int>.Equals
	|
	|-RVA: 0x845B790 Offset: 0x845B790 VA: 0x845B790
	|-Nullable<Int32Enum>.Equals
	|
	|-RVA: 0x845BEA4 Offset: 0x845BEA4 VA: 0x845BEA4
	|-Nullable<long>.Equals
	|
	|-RVA: 0x845C638 Offset: 0x845C638 VA: 0x845C638
	|-Nullable<PrivilegeKey>.Equals
	|
	|-RVA: 0x845CDD8 Offset: 0x845CDD8 VA: 0x845CDD8
	|-Nullable<Quaternion>.Equals
	|
	|-RVA: 0x845D6BC Offset: 0x845D6BC VA: 0x845D6BC
	|-Nullable<RegexPrefix>.Equals
	|
	|-RVA: 0x845DF88 Offset: 0x845DF88 VA: 0x845DF88
	|-Nullable<ResourceID>.Equals
	|
	|-RVA: 0x845E7AC Offset: 0x845E7AC VA: 0x845E7AC
	|-Nullable<float>.Equals
	|
	|-RVA: 0x845EF5C Offset: 0x845EF5C VA: 0x845EF5C
	|-Nullable<TimeSpan>.Equals
	|
	|-RVA: 0x845F768 Offset: 0x845F768 VA: 0x845F768
	|-Nullable<uint>.Equals
	|
	|-RVA: 0x845FF18 Offset: 0x845FF18 VA: 0x845FF18
	|-Nullable<ulong>.Equals
	|
	|-RVA: 0x84606A8 Offset: 0x84606A8 VA: 0x84606A8
	|-Nullable<Vector2>.Equals
	|
	|-RVA: 0x8460E7C Offset: 0x8460E7C VA: 0x8460E7C
	|-Nullable<Vector2Int>.Equals
	|
	|-RVA: 0x84616B8 Offset: 0x84616B8 VA: 0x84616B8
	|-Nullable<Vector3>.Equals
	|
	|-RVA: 0x8461F08 Offset: 0x8461F08 VA: 0x8461F08
	|-Nullable<Vector4>.Equals
	|
	|-RVA: 0x846373C Offset: 0x846373C VA: 0x846373C
	|-Nullable<__Il2CppFullySharedGenericStructType>.Equals
	|
	|-RVA: 0x8464D80 Offset: 0x8464D80 VA: 0x8464D80
	|-Nullable<UIModelCloseFriendSharedSkill.RequestParams>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8454F78 Offset: 0x8454F78 VA: 0x8454F78
	|-Nullable<bool>.GetHashCode
	|
	|-RVA: 0x845586C Offset: 0x845586C VA: 0x845586C
	|-Nullable<Bounds>.GetHashCode
	|
	|-RVA: 0x84560C8 Offset: 0x84560C8 VA: 0x84560C8
	|-Nullable<char>.GetHashCode
	|
	|-RVA: 0x84568F4 Offset: 0x84568F4 VA: 0x84568F4
	|-Nullable<Color>.GetHashCode
	|
	|-RVA: 0x8457F48 Offset: 0x8457F48 VA: 0x8457F48
	|-Nullable<Color32>.GetHashCode
	|
	|-RVA: 0x8458740 Offset: 0x8458740 VA: 0x8458740
	|-Nullable<DateTime>.GetHashCode
	|
	|-RVA: 0x8458F60 Offset: 0x8458F60 VA: 0x8458F60
	|-Nullable<DateTimeOffset>.GetHashCode
	|
	|-RVA: 0x84597FC Offset: 0x84597FC VA: 0x84597FC
	|-Nullable<Decimal>.GetHashCode
	|
	|-RVA: 0x845A09C Offset: 0x845A09C VA: 0x845A09C
	|-Nullable<double>.GetHashCode
	|
	|-RVA: 0x845A878 Offset: 0x845A878 VA: 0x845A878
	|-Nullable<HMGPJFPFGNN>.GetHashCode
	|
	|-RVA: 0x845B0F0 Offset: 0x845B0F0 VA: 0x845B0F0
	|-Nullable<int>.GetHashCode
	|
	|-RVA: 0x845B904 Offset: 0x845B904 VA: 0x845B904
	|-Nullable<Int32Enum>.GetHashCode
	|
	|-RVA: 0x845BFB4 Offset: 0x845BFB4 VA: 0x845BFB4
	|-Nullable<long>.GetHashCode
	|
	|-RVA: 0x845C748 Offset: 0x845C748 VA: 0x845C748
	|-Nullable<PrivilegeKey>.GetHashCode
	|
	|-RVA: 0x845CEE8 Offset: 0x845CEE8 VA: 0x845CEE8
	|-Nullable<Quaternion>.GetHashCode
	|
	|-RVA: 0x845D864 Offset: 0x845D864 VA: 0x845D864
	|-Nullable<RegexPrefix>.GetHashCode
	|
	|-RVA: 0x845E0B0 Offset: 0x845E0B0 VA: 0x845E0B0
	|-Nullable<ResourceID>.GetHashCode
	|
	|-RVA: 0x845E8BC Offset: 0x845E8BC VA: 0x845E8BC
	|-Nullable<float>.GetHashCode
	|
	|-RVA: 0x845F084 Offset: 0x845F084 VA: 0x845F084
	|-Nullable<TimeSpan>.GetHashCode
	|
	|-RVA: 0x845F878 Offset: 0x845F878 VA: 0x845F878
	|-Nullable<uint>.GetHashCode
	|
	|-RVA: 0x8460028 Offset: 0x8460028 VA: 0x8460028
	|-Nullable<ulong>.GetHashCode
	|
	|-RVA: 0x8460814 Offset: 0x8460814 VA: 0x8460814
	|-Nullable<Vector2>.GetHashCode
	|
	|-RVA: 0x8460FE8 Offset: 0x8460FE8 VA: 0x8460FE8
	|-Nullable<Vector2Int>.GetHashCode
	|
	|-RVA: 0x8461830 Offset: 0x8461830 VA: 0x8461830
	|-Nullable<Vector3>.GetHashCode
	|
	|-RVA: 0x8462088 Offset: 0x8462088 VA: 0x8462088
	|-Nullable<Vector4>.GetHashCode
	|
	|-RVA: 0x8463BAC Offset: 0x8463BAC VA: 0x8463BAC
	|-Nullable<__Il2CppFullySharedGenericStructType>.GetHashCode
	|
	|-RVA: 0x8464EF4 Offset: 0x8464EF4 VA: 0x8464EF4
	|-Nullable<UIModelCloseFriendSharedSkill.RequestParams>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8455130 Offset: 0x8455130 VA: 0x8455130
	|-Nullable<bool>.ToString
	|
	|-RVA: 0x84559AC Offset: 0x84559AC VA: 0x84559AC
	|-Nullable<Bounds>.ToString
	|
	|-RVA: 0x8456280 Offset: 0x8456280 VA: 0x8456280
	|-Nullable<char>.ToString
	|
	|-RVA: 0x84569E0 Offset: 0x84569E0 VA: 0x84569E0
	|-Nullable<Color>.ToString
	|
	|-RVA: 0x8458090 Offset: 0x8458090 VA: 0x8458090
	|-Nullable<Color32>.ToString
	|
	|-RVA: 0x84588F8 Offset: 0x84588F8 VA: 0x84588F8
	|-Nullable<DateTime>.ToString
	|
	|-RVA: 0x8459118 Offset: 0x8459118 VA: 0x8459118
	|-Nullable<DateTimeOffset>.ToString
	|
	|-RVA: 0x84599E0 Offset: 0x84599E0 VA: 0x84599E0
	|-Nullable<Decimal>.ToString
	|
	|-RVA: 0x845A16C Offset: 0x845A16C VA: 0x845A16C
	|-Nullable<double>.ToString
	|
	|-RVA: 0x845AA38 Offset: 0x845AA38 VA: 0x845AA38
	|-Nullable<HMGPJFPFGNN>.ToString
	|
	|-RVA: 0x845B1F8 Offset: 0x845B1F8 VA: 0x845B1F8
	|-Nullable<int>.ToString
	|
	|-RVA: 0x845B95C Offset: 0x845B95C VA: 0x845B95C
	|-Nullable<Int32Enum>.ToString
	|
	|-RVA: 0x845C0BC Offset: 0x845C0BC VA: 0x845C0BC
	|-Nullable<long>.ToString
	|
	|-RVA: 0x845C850 Offset: 0x845C850 VA: 0x845C850
	|-Nullable<PrivilegeKey>.ToString
	|
	|-RVA: 0x845CFC0 Offset: 0x845CFC0 VA: 0x845CFC0
	|-Nullable<Quaternion>.ToString
	|
	|-RVA: 0x845D9D0 Offset: 0x845D9D0 VA: 0x845D9D0
	|-Nullable<RegexPrefix>.ToString
	|
	|-RVA: 0x845E268 Offset: 0x845E268 VA: 0x845E268
	|-Nullable<ResourceID>.ToString
	|
	|-RVA: 0x845E9C4 Offset: 0x845E9C4 VA: 0x845E9C4
	|-Nullable<float>.ToString
	|
	|-RVA: 0x845F23C Offset: 0x845F23C VA: 0x845F23C
	|-Nullable<TimeSpan>.ToString
	|
	|-RVA: 0x845F980 Offset: 0x845F980 VA: 0x845F980
	|-Nullable<uint>.ToString
	|
	|-RVA: 0x8460130 Offset: 0x8460130 VA: 0x8460130
	|-Nullable<ulong>.ToString
	|
	|-RVA: 0x8460908 Offset: 0x8460908 VA: 0x8460908
	|-Nullable<Vector2>.ToString
	|
	|-RVA: 0x84610F0 Offset: 0x84610F0 VA: 0x84610F0
	|-Nullable<Vector2Int>.ToString
	|
	|-RVA: 0x8461964 Offset: 0x8461964 VA: 0x8461964
	|-Nullable<Vector3>.ToString
	|
	|-RVA: 0x8462160 Offset: 0x8462160 VA: 0x8462160
	|-Nullable<Vector4>.ToString
	|
	|-RVA: 0x8464024 Offset: 0x8464024 VA: 0x8464024
	|-Nullable<__Il2CppFullySharedGenericStructType>.ToString
	|
	|-RVA: 0x846503C Offset: 0x846503C VA: 0x846503C
	|-Nullable<UIModelCloseFriendSharedSkill.RequestParams>.ToString
	*/

	// RVA: -1 Offset: -1
	private static object Box(Nullable<T> o) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8455250 Offset: 0x8455250 VA: 0x8455250
	|-Nullable<bool>.Box
	|
	|-RVA: 0x8455B14 Offset: 0x8455B14 VA: 0x8455B14
	|-Nullable<Bounds>.Box
	|
	|-RVA: 0x84563A0 Offset: 0x84563A0 VA: 0x84563A0
	|-Nullable<char>.Box
	|
	|-RVA: 0x8456B40 Offset: 0x8456B40 VA: 0x8456B40
	|-Nullable<Color>.Box
	|
	|-RVA: 0x84581F0 Offset: 0x84581F0 VA: 0x84581F0
	|-Nullable<Color32>.Box
	|
	|-RVA: 0x8458A18 Offset: 0x8458A18 VA: 0x8458A18
	|-Nullable<DateTime>.Box
	|
	|-RVA: 0x8459238 Offset: 0x8459238 VA: 0x8459238
	|-Nullable<DateTimeOffset>.Box
	|
	|-RVA: 0x8459B2C Offset: 0x8459B2C VA: 0x8459B2C
	|-Nullable<Decimal>.Box
	|
	|-RVA: 0x845A2DC Offset: 0x845A2DC VA: 0x845A2DC
	|-Nullable<double>.Box
	|
	|-RVA: 0x845AB60 Offset: 0x845AB60 VA: 0x845AB60
	|-Nullable<HMGPJFPFGNN>.Box
	|
	|-RVA: 0x845B368 Offset: 0x845B368 VA: 0x845B368
	|-Nullable<int>.Box
	|
	|-RVA: 0x845BA7C Offset: 0x845BA7C VA: 0x845BA7C
	|-Nullable<Int32Enum>.Box
	|
	|-RVA: 0x845C22C Offset: 0x845C22C VA: 0x845C22C
	|-Nullable<long>.Box
	|
	|-RVA: 0x845C970 Offset: 0x845C970 VA: 0x845C970
	|-Nullable<PrivilegeKey>.Box
	|
	|-RVA: 0x845D120 Offset: 0x845D120 VA: 0x845D120
	|-Nullable<Quaternion>.Box
	|
	|-RVA: 0x845DB10 Offset: 0x845DB10 VA: 0x845DB10
	|-Nullable<RegexPrefix>.Box
	|
	|-RVA: 0x845E388 Offset: 0x845E388 VA: 0x845E388
	|-Nullable<ResourceID>.Box
	|
	|-RVA: 0x845EB34 Offset: 0x845EB34 VA: 0x845EB34
	|-Nullable<float>.Box
	|
	|-RVA: 0x845F35C Offset: 0x845F35C VA: 0x845F35C
	|-Nullable<TimeSpan>.Box
	|
	|-RVA: 0x845FAF0 Offset: 0x845FAF0 VA: 0x845FAF0
	|-Nullable<uint>.Box
	|
	|-RVA: 0x84602A0 Offset: 0x84602A0 VA: 0x84602A0
	|-Nullable<ulong>.Box
	|
	|-RVA: 0x8460A68 Offset: 0x8460A68 VA: 0x8460A68
	|-Nullable<Vector2>.Box
	|
	|-RVA: 0x8461250 Offset: 0x8461250 VA: 0x8461250
	|-Nullable<Vector2Int>.Box
	|
	|-RVA: 0x8461ACC Offset: 0x8461ACC VA: 0x8461ACC
	|-Nullable<Vector3>.Box
	|
	|-RVA: 0x84622C0 Offset: 0x84622C0 VA: 0x84622C0
	|-Nullable<Vector4>.Box
	|
	|-RVA: 0x84644CC Offset: 0x84644CC VA: 0x84644CC
	|-Nullable<__Il2CppFullySharedGenericStructType>.Box
	|
	|-RVA: 0x846515C Offset: 0x846515C VA: 0x846515C
	|-Nullable<UIModelCloseFriendSharedSkill.RequestParams>.Box
	*/

	// RVA: -1 Offset: -1
	private static Nullable<T> Unbox(object o) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84552E0 Offset: 0x84552E0 VA: 0x84552E0
	|-Nullable<bool>.Unbox
	|
	|-RVA: 0x8455BAC Offset: 0x8455BAC VA: 0x8455BAC
	|-Nullable<Bounds>.Unbox
	|
	|-RVA: 0x8456430 Offset: 0x8456430 VA: 0x8456430
	|-Nullable<char>.Unbox
	|
	|-RVA: 0x8456BD0 Offset: 0x8456BD0 VA: 0x8456BD0
	|-Nullable<Color>.Unbox
	|
	|-RVA: 0x8458280 Offset: 0x8458280 VA: 0x8458280
	|-Nullable<Color32>.Unbox
	|
	|-RVA: 0x8458AA4 Offset: 0x8458AA4 VA: 0x8458AA4
	|-Nullable<DateTime>.Unbox
	|
	|-RVA: 0x84592C8 Offset: 0x84592C8 VA: 0x84592C8
	|-Nullable<DateTimeOffset>.Unbox
	|
	|-RVA: 0x8459BC4 Offset: 0x8459BC4 VA: 0x8459BC4
	|-Nullable<Decimal>.Unbox
	|
	|-RVA: 0x845A368 Offset: 0x845A368 VA: 0x845A368
	|-Nullable<double>.Unbox
	|
	|-RVA: 0x845ABF8 Offset: 0x845ABF8 VA: 0x845ABF8
	|-Nullable<HMGPJFPFGNN>.Unbox
	|
	|-RVA: 0x845B3F8 Offset: 0x845B3F8 VA: 0x845B3F8
	|-Nullable<int>.Unbox
	|
	|-RVA: 0x845BB0C Offset: 0x845BB0C VA: 0x845BB0C
	|-Nullable<Int32Enum>.Unbox
	|
	|-RVA: 0x845C2B8 Offset: 0x845C2B8 VA: 0x845C2B8
	|-Nullable<long>.Unbox
	|
	|-RVA: 0x845C9FC Offset: 0x845C9FC VA: 0x845C9FC
	|-Nullable<PrivilegeKey>.Unbox
	|
	|-RVA: 0x845D1B0 Offset: 0x845D1B0 VA: 0x845D1B0
	|-Nullable<Quaternion>.Unbox
	|
	|-RVA: 0x845DBA0 Offset: 0x845DBA0 VA: 0x845DBA0
	|-Nullable<RegexPrefix>.Unbox
	|
	|-RVA: 0x845E418 Offset: 0x845E418 VA: 0x845E418
	|-Nullable<ResourceID>.Unbox
	|
	|-RVA: 0x845EBC4 Offset: 0x845EBC4 VA: 0x845EBC4
	|-Nullable<float>.Unbox
	|
	|-RVA: 0x845F3E8 Offset: 0x845F3E8 VA: 0x845F3E8
	|-Nullable<TimeSpan>.Unbox
	|
	|-RVA: 0x845FB80 Offset: 0x845FB80 VA: 0x845FB80
	|-Nullable<uint>.Unbox
	|
	|-RVA: 0x846032C Offset: 0x846032C VA: 0x846032C
	|-Nullable<ulong>.Unbox
	|
	|-RVA: 0x8460AF4 Offset: 0x8460AF4 VA: 0x8460AF4
	|-Nullable<Vector2>.Unbox
	|
	|-RVA: 0x84612DC Offset: 0x84612DC VA: 0x84612DC
	|-Nullable<Vector2Int>.Unbox
	|
	|-RVA: 0x8461B5C Offset: 0x8461B5C VA: 0x8461B5C
	|-Nullable<Vector3>.Unbox
	|
	|-RVA: 0x8462350 Offset: 0x8462350 VA: 0x8462350
	|-Nullable<Vector4>.Unbox
	|
	|-RVA: 0x8464714 Offset: 0x8464714 VA: 0x8464714
	|-Nullable<__Il2CppFullySharedGenericStructType>.Unbox
	|
	|-RVA: 0x84651E8 Offset: 0x84651E8 VA: 0x84651E8
	|-Nullable<UIModelCloseFriendSharedSkill.RequestParams>.Unbox
	*/

	// RVA: -1 Offset: -1
	private static Nullable<T> UnboxExact(object o) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84553F0 Offset: 0x84553F0 VA: 0x84553F0
	|-Nullable<bool>.UnboxExact
	|
	|-RVA: 0x8455CD4 Offset: 0x8455CD4 VA: 0x8455CD4
	|-Nullable<Bounds>.UnboxExact
	|
	|-RVA: 0x8456540 Offset: 0x8456540 VA: 0x8456540
	|-Nullable<char>.UnboxExact
	|
	|-RVA: 0x8456CE8 Offset: 0x8456CE8 VA: 0x8456CE8
	|-Nullable<Color>.UnboxExact
	|
	|-RVA: 0x8458390 Offset: 0x8458390 VA: 0x8458390
	|-Nullable<Color32>.UnboxExact
	|
	|-RVA: 0x8458B9C Offset: 0x8458B9C VA: 0x8458B9C
	|-Nullable<DateTime>.UnboxExact
	|
	|-RVA: 0x84593E0 Offset: 0x84593E0 VA: 0x84593E0
	|-Nullable<DateTimeOffset>.UnboxExact
	|
	|-RVA: 0x8459CDC Offset: 0x8459CDC VA: 0x8459CDC
	|-Nullable<Decimal>.UnboxExact
	|
	|-RVA: 0x845A460 Offset: 0x845A460 VA: 0x845A460
	|-Nullable<double>.UnboxExact
	|
	|-RVA: 0x845AD1C Offset: 0x845AD1C VA: 0x845AD1C
	|-Nullable<HMGPJFPFGNN>.UnboxExact
	|
	|-RVA: 0x845B508 Offset: 0x845B508 VA: 0x845B508
	|-Nullable<int>.UnboxExact
	|
	|-RVA: 0x845BC1C Offset: 0x845BC1C VA: 0x845BC1C
	|-Nullable<Int32Enum>.UnboxExact
	|
	|-RVA: 0x845C3B0 Offset: 0x845C3B0 VA: 0x845C3B0
	|-Nullable<long>.UnboxExact
	|
	|-RVA: 0x845CB20 Offset: 0x845CB20 VA: 0x845CB20
	|-Nullable<PrivilegeKey>.UnboxExact
	|
	|-RVA: 0x845D2C8 Offset: 0x845D2C8 VA: 0x845D2C8
	|-Nullable<Quaternion>.UnboxExact
	|
	|-RVA: 0x845DCC4 Offset: 0x845DCC4 VA: 0x845DCC4
	|-Nullable<RegexPrefix>.UnboxExact
	|
	|-RVA: 0x845E528 Offset: 0x845E528 VA: 0x845E528
	|-Nullable<ResourceID>.UnboxExact
	|
	|-RVA: 0x845ECD4 Offset: 0x845ECD4 VA: 0x845ECD4
	|-Nullable<float>.UnboxExact
	|
	|-RVA: 0x845F4E0 Offset: 0x845F4E0 VA: 0x845F4E0
	|-Nullable<TimeSpan>.UnboxExact
	|
	|-RVA: 0x845FC90 Offset: 0x845FC90 VA: 0x845FC90
	|-Nullable<uint>.UnboxExact
	|
	|-RVA: 0x8460424 Offset: 0x8460424 VA: 0x8460424
	|-Nullable<ulong>.UnboxExact
	|
	|-RVA: 0x8460BF0 Offset: 0x8460BF0 VA: 0x8460BF0
	|-Nullable<Vector2>.UnboxExact
	|
	|-RVA: 0x8461400 Offset: 0x8461400 VA: 0x8461400
	|-Nullable<Vector2Int>.UnboxExact
	|
	|-RVA: 0x8461C5C Offset: 0x8461C5C VA: 0x8461C5C
	|-Nullable<Vector3>.UnboxExact
	|
	|-RVA: 0x8462468 Offset: 0x8462468 VA: 0x8462468
	|-Nullable<Vector4>.UnboxExact
	|
	|-RVA: 0x8464980 Offset: 0x8464980 VA: 0x8464980
	|-Nullable<__Il2CppFullySharedGenericStructType>.UnboxExact
	|
	|-RVA: 0x846530C Offset: 0x846530C VA: 0x846530C
	|-Nullable<UIModelCloseFriendSharedSkill.RequestParams>.UnboxExact
	*/
}
