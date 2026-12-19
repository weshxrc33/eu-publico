// Dll : System.Core.dll
// Namespace: System.Linq
[Extension]
public static class Enumerable // TypeDefIndex: 43884
{

	// Methods

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Where<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7930CA0 Offset: 0x7930CA0 VA: 0x7930CA0
	|-Enumerable.Where<KeyValuePair<HMGPJFPFGNN, object>>
	|
	|-RVA: 0x793123C Offset: 0x793123C VA: 0x793123C
	|-Enumerable.Where<KeyValuePair<long, object>>
	|
	|-RVA: 0x79317D8 Offset: 0x79317D8 VA: 0x79317D8
	|-Enumerable.Where<KeyValuePair<object, bool>>
	|
	|-RVA: 0x7931D74 Offset: 0x7931D74 VA: 0x7931D74
	|-Enumerable.Where<KeyValuePair<object, object>>
	|
	|-RVA: 0x7932310 Offset: 0x7932310 VA: 0x7932310
	|-Enumerable.Where<KeyValuePair<uint, object>>
	|
	|-RVA: 0x79328AC Offset: 0x79328AC VA: 0x79328AC
	|-Enumerable.Where<KeyValuePair<uint, uint>>
	|
	|-RVA: 0x7932E48 Offset: 0x7932E48 VA: 0x7932E48
	|-Enumerable.Where<long>
	|
	|-RVA: 0x79333E4 Offset: 0x79333E4 VA: 0x79333E4
	|-Enumerable.Where<object>
	|
	|-RVA: 0x7933980 Offset: 0x7933980 VA: 0x7933980
	|-Enumerable.Where<uint>
	|
	|-RVA: 0x7933F1C Offset: 0x7933F1C VA: 0x7933F1C
	|-Enumerable.Where<ulong>
	|
	|-RVA: 0x79344B8 Offset: 0x79344B8 VA: 0x79344B8
	|-Enumerable.Where<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TResult> Select<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7920814 Offset: 0x7920814 VA: 0x7920814
	|-Enumerable.Select<KeyValuePair<HMGPJFPFGNN, object>, object>
	|
	|-RVA: 0x7920DF4 Offset: 0x7920DF4 VA: 0x7920DF4
	|-Enumerable.Select<KeyValuePair<object, object>, bool>
	|
	|-RVA: 0x79213D4 Offset: 0x79213D4 VA: 0x79213D4
	|-Enumerable.Select<KeyValuePair<object, object>, object>
	|
	|-RVA: 0x79219B4 Offset: 0x79219B4 VA: 0x79219B4
	|-Enumerable.Select<KeyValuePair<uint, object>, object>
	|
	|-RVA: 0x7921F94 Offset: 0x7921F94 VA: 0x7921F94
	|-Enumerable.Select<KeyValuePair<uint, uint>, uint>
	|
	|-RVA: 0x7922574 Offset: 0x7922574 VA: 0x7922574
	|-Enumerable.Select<byte, object>
	|
	|-RVA: 0x7922B54 Offset: 0x7922B54 VA: 0x7922B54
	|-Enumerable.Select<int, object>
	|
	|-RVA: 0x7923134 Offset: 0x7923134 VA: 0x7923134
	|-Enumerable.Select<long, object>
	|
	|-RVA: 0x7923714 Offset: 0x7923714 VA: 0x7923714
	|-Enumerable.Select<object, byte>
	|
	|-RVA: 0x7923CF4 Offset: 0x7923CF4 VA: 0x7923CF4
	|-Enumerable.Select<object, int>
	|
	|-RVA: 0x7924370 Offset: 0x7924370 VA: 0x7924370
	|-Enumerable.Select<object, long>
	|
	|-RVA: 0x7924950 Offset: 0x7924950 VA: 0x7924950
	|-Enumerable.Select<object, object>
	|
	|-RVA: 0x7924F30 Offset: 0x7924F30 VA: 0x7924F30
	|-Enumerable.Select<object, sbyte>
	|
	|-RVA: 0x7925510 Offset: 0x7925510 VA: 0x7925510
	|-Enumerable.Select<object, float>
	|
	|-RVA: 0x7925AF0 Offset: 0x7925AF0 VA: 0x7925AF0
	|-Enumerable.Select<object, uint>
	|
	|-RVA: 0x79260D0 Offset: 0x79260D0 VA: 0x79260D0
	|-Enumerable.Select<object, ulong>
	|
	|-RVA: 0x79266B0 Offset: 0x79266B0 VA: 0x79266B0
	|-Enumerable.Select<float, float>
	|
	|-RVA: 0x7926C90 Offset: 0x7926C90 VA: 0x7926C90
	|-Enumerable.Select<uint, object>
	|
	|-RVA: 0x7927270 Offset: 0x7927270 VA: 0x7927270
	|-Enumerable.Select<uint, uint>
	|
	|-RVA: 0x7927850 Offset: 0x7927850 VA: 0x7927850
	|-Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TResult> Select<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, int, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79242D4 Offset: 0x79242D4 VA: 0x79242D4
	|-Enumerable.Select<object, int>
	|
	|-RVA: 0x7927E88 Offset: 0x7927E88 VA: 0x7927E88
	|-Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private static IEnumerable<TResult> SelectIterator<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, int, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7927F5C Offset: 0x7927F5C VA: 0x7927F5C
	|-Enumerable.SelectIterator<object, int>
	|
	|-RVA: 0x7928054 Offset: 0x7928054 VA: 0x7928054
	|-Enumerable.SelectIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private static Func<TSource, bool> CombinePredicates<TSource>(Func<TSource, bool> predicate1, Func<TSource, bool> predicate2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7901D34 Offset: 0x7901D34 VA: 0x7901D34
	|-Enumerable.CombinePredicates<KeyValuePair<HMGPJFPFGNN, object>>
	|
	|-RVA: 0x7901EC4 Offset: 0x7901EC4 VA: 0x7901EC4
	|-Enumerable.CombinePredicates<KeyValuePair<long, object>>
	|
	|-RVA: 0x7902054 Offset: 0x7902054 VA: 0x7902054
	|-Enumerable.CombinePredicates<KeyValuePair<object, bool>>
	|
	|-RVA: 0x79021E4 Offset: 0x79021E4 VA: 0x79021E4
	|-Enumerable.CombinePredicates<KeyValuePair<object, object>>
	|
	|-RVA: 0x7902374 Offset: 0x7902374 VA: 0x7902374
	|-Enumerable.CombinePredicates<KeyValuePair<uint, object>>
	|
	|-RVA: 0x7902504 Offset: 0x7902504 VA: 0x7902504
	|-Enumerable.CombinePredicates<KeyValuePair<uint, uint>>
	|
	|-RVA: 0x7902694 Offset: 0x7902694 VA: 0x7902694
	|-Enumerable.CombinePredicates<bool>
	|
	|-RVA: 0x7902824 Offset: 0x7902824 VA: 0x7902824
	|-Enumerable.CombinePredicates<byte>
	|
	|-RVA: 0x79029B4 Offset: 0x79029B4 VA: 0x79029B4
	|-Enumerable.CombinePredicates<int>
	|
	|-RVA: 0x7902B44 Offset: 0x7902B44 VA: 0x7902B44
	|-Enumerable.CombinePredicates<long>
	|
	|-RVA: 0x7902CD4 Offset: 0x7902CD4 VA: 0x7902CD4
	|-Enumerable.CombinePredicates<object>
	|
	|-RVA: 0x7902E64 Offset: 0x7902E64 VA: 0x7902E64
	|-Enumerable.CombinePredicates<sbyte>
	|
	|-RVA: 0x7902FF4 Offset: 0x7902FF4 VA: 0x7902FF4
	|-Enumerable.CombinePredicates<float>
	|
	|-RVA: 0x7903184 Offset: 0x7903184 VA: 0x7903184
	|-Enumerable.CombinePredicates<uint>
	|
	|-RVA: 0x7903314 Offset: 0x7903314 VA: 0x7903314
	|-Enumerable.CombinePredicates<ulong>
	|
	|-RVA: 0x79034A4 Offset: 0x79034A4 VA: 0x79034A4
	|-Enumerable.CombinePredicates<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private static Func<TSource, TResult> CombineSelectors<TSource, TMiddle, TResult>(Func<TSource, TMiddle> selector1, Func<TMiddle, TResult> selector2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7903680 Offset: 0x7903680 VA: 0x7903680
	|-Enumerable.CombineSelectors<KeyValuePair<HMGPJFPFGNN, object>, object, byte>
	|
	|-RVA: 0x7903810 Offset: 0x7903810 VA: 0x7903810
	|-Enumerable.CombineSelectors<KeyValuePair<HMGPJFPFGNN, object>, object, int>
	|
	|-RVA: 0x79039A0 Offset: 0x79039A0 VA: 0x79039A0
	|-Enumerable.CombineSelectors<KeyValuePair<HMGPJFPFGNN, object>, object, long>
	|
	|-RVA: 0x7903B30 Offset: 0x7903B30 VA: 0x7903B30
	|-Enumerable.CombineSelectors<KeyValuePair<HMGPJFPFGNN, object>, object, object>
	|
	|-RVA: 0x7903CC0 Offset: 0x7903CC0 VA: 0x7903CC0
	|-Enumerable.CombineSelectors<KeyValuePair<HMGPJFPFGNN, object>, object, sbyte>
	|
	|-RVA: 0x7903E50 Offset: 0x7903E50 VA: 0x7903E50
	|-Enumerable.CombineSelectors<KeyValuePair<HMGPJFPFGNN, object>, object, float>
	|
	|-RVA: 0x7903FE0 Offset: 0x7903FE0 VA: 0x7903FE0
	|-Enumerable.CombineSelectors<KeyValuePair<HMGPJFPFGNN, object>, object, uint>
	|
	|-RVA: 0x7904170 Offset: 0x7904170 VA: 0x7904170
	|-Enumerable.CombineSelectors<KeyValuePair<HMGPJFPFGNN, object>, object, ulong>
	|
	|-RVA: 0x7904300 Offset: 0x7904300 VA: 0x7904300
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, byte>
	|
	|-RVA: 0x7904490 Offset: 0x7904490 VA: 0x7904490
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, int>
	|
	|-RVA: 0x7904620 Offset: 0x7904620 VA: 0x7904620
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, long>
	|
	|-RVA: 0x79047B0 Offset: 0x79047B0 VA: 0x79047B0
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, object>
	|
	|-RVA: 0x7904940 Offset: 0x7904940 VA: 0x7904940
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, sbyte>
	|
	|-RVA: 0x7904AD0 Offset: 0x7904AD0 VA: 0x7904AD0
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, float>
	|
	|-RVA: 0x7904C60 Offset: 0x7904C60 VA: 0x7904C60
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, uint>
	|
	|-RVA: 0x7904DF0 Offset: 0x7904DF0 VA: 0x7904DF0
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, ulong>
	|
	|-RVA: 0x7904F80 Offset: 0x7904F80 VA: 0x7904F80
	|-Enumerable.CombineSelectors<KeyValuePair<uint, object>, object, byte>
	|
	|-RVA: 0x7905110 Offset: 0x7905110 VA: 0x7905110
	|-Enumerable.CombineSelectors<KeyValuePair<uint, object>, object, int>
	|
	|-RVA: 0x79052A0 Offset: 0x79052A0 VA: 0x79052A0
	|-Enumerable.CombineSelectors<KeyValuePair<uint, object>, object, long>
	|
	|-RVA: 0x7905430 Offset: 0x7905430 VA: 0x7905430
	|-Enumerable.CombineSelectors<KeyValuePair<uint, object>, object, object>
	|
	|-RVA: 0x79055C0 Offset: 0x79055C0 VA: 0x79055C0
	|-Enumerable.CombineSelectors<KeyValuePair<uint, object>, object, sbyte>
	|
	|-RVA: 0x7905750 Offset: 0x7905750 VA: 0x7905750
	|-Enumerable.CombineSelectors<KeyValuePair<uint, object>, object, float>
	|
	|-RVA: 0x79058E0 Offset: 0x79058E0 VA: 0x79058E0
	|-Enumerable.CombineSelectors<KeyValuePair<uint, object>, object, uint>
	|
	|-RVA: 0x7905A70 Offset: 0x7905A70 VA: 0x7905A70
	|-Enumerable.CombineSelectors<KeyValuePair<uint, object>, object, ulong>
	|
	|-RVA: 0x7905C00 Offset: 0x7905C00 VA: 0x7905C00
	|-Enumerable.CombineSelectors<KeyValuePair<uint, uint>, uint, object>
	|
	|-RVA: 0x7905D90 Offset: 0x7905D90 VA: 0x7905D90
	|-Enumerable.CombineSelectors<KeyValuePair<uint, uint>, uint, uint>
	|
	|-RVA: 0x7905F20 Offset: 0x7905F20 VA: 0x7905F20
	|-Enumerable.CombineSelectors<byte, object, byte>
	|
	|-RVA: 0x79060B0 Offset: 0x79060B0 VA: 0x79060B0
	|-Enumerable.CombineSelectors<byte, object, int>
	|
	|-RVA: 0x7906240 Offset: 0x7906240 VA: 0x7906240
	|-Enumerable.CombineSelectors<byte, object, long>
	|
	|-RVA: 0x79063D0 Offset: 0x79063D0 VA: 0x79063D0
	|-Enumerable.CombineSelectors<byte, object, object>
	|
	|-RVA: 0x7906560 Offset: 0x7906560 VA: 0x7906560
	|-Enumerable.CombineSelectors<byte, object, sbyte>
	|
	|-RVA: 0x79066F0 Offset: 0x79066F0 VA: 0x79066F0
	|-Enumerable.CombineSelectors<byte, object, float>
	|
	|-RVA: 0x7906880 Offset: 0x7906880 VA: 0x7906880
	|-Enumerable.CombineSelectors<byte, object, uint>
	|
	|-RVA: 0x7906A10 Offset: 0x7906A10 VA: 0x7906A10
	|-Enumerable.CombineSelectors<byte, object, ulong>
	|
	|-RVA: 0x7906BA0 Offset: 0x7906BA0 VA: 0x7906BA0
	|-Enumerable.CombineSelectors<int, object, byte>
	|
	|-RVA: 0x7906D30 Offset: 0x7906D30 VA: 0x7906D30
	|-Enumerable.CombineSelectors<int, object, int>
	|
	|-RVA: 0x7906EC0 Offset: 0x7906EC0 VA: 0x7906EC0
	|-Enumerable.CombineSelectors<int, object, long>
	|
	|-RVA: 0x7907050 Offset: 0x7907050 VA: 0x7907050
	|-Enumerable.CombineSelectors<int, object, object>
	|
	|-RVA: 0x79071E0 Offset: 0x79071E0 VA: 0x79071E0
	|-Enumerable.CombineSelectors<int, object, sbyte>
	|
	|-RVA: 0x7907370 Offset: 0x7907370 VA: 0x7907370
	|-Enumerable.CombineSelectors<int, object, float>
	|
	|-RVA: 0x7907500 Offset: 0x7907500 VA: 0x7907500
	|-Enumerable.CombineSelectors<int, object, uint>
	|
	|-RVA: 0x7907690 Offset: 0x7907690 VA: 0x7907690
	|-Enumerable.CombineSelectors<int, object, ulong>
	|
	|-RVA: 0x7907820 Offset: 0x7907820 VA: 0x7907820
	|-Enumerable.CombineSelectors<long, object, byte>
	|
	|-RVA: 0x79079B0 Offset: 0x79079B0 VA: 0x79079B0
	|-Enumerable.CombineSelectors<long, object, int>
	|
	|-RVA: 0x7907B40 Offset: 0x7907B40 VA: 0x7907B40
	|-Enumerable.CombineSelectors<long, object, long>
	|
	|-RVA: 0x7907CD0 Offset: 0x7907CD0 VA: 0x7907CD0
	|-Enumerable.CombineSelectors<long, object, object>
	|
	|-RVA: 0x7907E60 Offset: 0x7907E60 VA: 0x7907E60
	|-Enumerable.CombineSelectors<long, object, sbyte>
	|
	|-RVA: 0x7907FF0 Offset: 0x7907FF0 VA: 0x7907FF0
	|-Enumerable.CombineSelectors<long, object, float>
	|
	|-RVA: 0x7908260 Offset: 0x7908260 VA: 0x7908260
	|-Enumerable.CombineSelectors<long, object, uint>
	|
	|-RVA: 0x79083F0 Offset: 0x79083F0 VA: 0x79083F0
	|-Enumerable.CombineSelectors<long, object, ulong>
	|
	|-RVA: 0x7908580 Offset: 0x7908580 VA: 0x7908580
	|-Enumerable.CombineSelectors<object, byte, object>
	|
	|-RVA: 0x7908710 Offset: 0x7908710 VA: 0x7908710
	|-Enumerable.CombineSelectors<object, int, object>
	|
	|-RVA: 0x79088A0 Offset: 0x79088A0 VA: 0x79088A0
	|-Enumerable.CombineSelectors<object, long, object>
	|
	|-RVA: 0x7908A30 Offset: 0x7908A30 VA: 0x7908A30
	|-Enumerable.CombineSelectors<object, object, byte>
	|
	|-RVA: 0x7908BC0 Offset: 0x7908BC0 VA: 0x7908BC0
	|-Enumerable.CombineSelectors<object, object, int>
	|
	|-RVA: 0x7908D50 Offset: 0x7908D50 VA: 0x7908D50
	|-Enumerable.CombineSelectors<object, object, long>
	|
	|-RVA: 0x7908EE0 Offset: 0x7908EE0 VA: 0x7908EE0
	|-Enumerable.CombineSelectors<object, object, object>
	|
	|-RVA: 0x7909070 Offset: 0x7909070 VA: 0x7909070
	|-Enumerable.CombineSelectors<object, object, sbyte>
	|
	|-RVA: 0x7909200 Offset: 0x7909200 VA: 0x7909200
	|-Enumerable.CombineSelectors<object, object, float>
	|
	|-RVA: 0x7909390 Offset: 0x7909390 VA: 0x7909390
	|-Enumerable.CombineSelectors<object, object, uint>
	|
	|-RVA: 0x7909520 Offset: 0x7909520 VA: 0x7909520
	|-Enumerable.CombineSelectors<object, object, ulong>
	|
	|-RVA: 0x79096B0 Offset: 0x79096B0 VA: 0x79096B0
	|-Enumerable.CombineSelectors<object, float, float>
	|
	|-RVA: 0x7909840 Offset: 0x7909840 VA: 0x7909840
	|-Enumerable.CombineSelectors<object, uint, object>
	|
	|-RVA: 0x79099D0 Offset: 0x79099D0 VA: 0x79099D0
	|-Enumerable.CombineSelectors<object, uint, uint>
	|
	|-RVA: 0x7909B60 Offset: 0x7909B60 VA: 0x7909B60
	|-Enumerable.CombineSelectors<float, float, float>
	|
	|-RVA: 0x7909CF0 Offset: 0x7909CF0 VA: 0x7909CF0
	|-Enumerable.CombineSelectors<uint, object, byte>
	|
	|-RVA: 0x7909E80 Offset: 0x7909E80 VA: 0x7909E80
	|-Enumerable.CombineSelectors<uint, object, int>
	|
	|-RVA: 0x790A010 Offset: 0x790A010 VA: 0x790A010
	|-Enumerable.CombineSelectors<uint, object, long>
	|
	|-RVA: 0x790A1A0 Offset: 0x790A1A0 VA: 0x790A1A0
	|-Enumerable.CombineSelectors<uint, object, object>
	|
	|-RVA: 0x790A330 Offset: 0x790A330 VA: 0x790A330
	|-Enumerable.CombineSelectors<uint, object, sbyte>
	|
	|-RVA: 0x790A4C0 Offset: 0x790A4C0 VA: 0x790A4C0
	|-Enumerable.CombineSelectors<uint, object, float>
	|
	|-RVA: 0x790A650 Offset: 0x790A650 VA: 0x790A650
	|-Enumerable.CombineSelectors<uint, object, uint>
	|
	|-RVA: 0x790A7E0 Offset: 0x790A7E0 VA: 0x790A7E0
	|-Enumerable.CombineSelectors<uint, object, ulong>
	|
	|-RVA: 0x790A970 Offset: 0x790A970 VA: 0x790A970
	|-Enumerable.CombineSelectors<uint, uint, object>
	|
	|-RVA: 0x790AB00 Offset: 0x790AB00 VA: 0x790AB00
	|-Enumerable.CombineSelectors<uint, uint, uint>
	|
	|-RVA: 0x790AC90 Offset: 0x790AC90 VA: 0x790AC90
	|-Enumerable.CombineSelectors<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TResult> SelectMany<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79281E4 Offset: 0x79281E4 VA: 0x79281E4
	|-Enumerable.SelectMany<KeyValuePair<uint, object>, object>
	|
	|-RVA: 0x7928280 Offset: 0x7928280 VA: 0x7928280
	|-Enumerable.SelectMany<object, object>
	|
	|-RVA: 0x792831C Offset: 0x792831C VA: 0x792831C
	|-Enumerable.SelectMany<object, uint>
	|
	|-RVA: 0x79283B8 Offset: 0x79283B8 VA: 0x79283B8
	|-Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private static IEnumerable<TResult> SelectManyIterator<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792848C Offset: 0x792848C VA: 0x792848C
	|-Enumerable.SelectManyIterator<KeyValuePair<uint, object>, object>
	|
	|-RVA: 0x7928584 Offset: 0x7928584 VA: 0x7928584
	|-Enumerable.SelectManyIterator<object, object>
	|
	|-RVA: 0x792867C Offset: 0x792867C VA: 0x792867C
	|-Enumerable.SelectManyIterator<object, uint>
	|
	|-RVA: 0x7928774 Offset: 0x7928774 VA: 0x7928774
	|-Enumerable.SelectManyIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Take<TSource>(IEnumerable<TSource> source, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792C3BC Offset: 0x792C3BC VA: 0x792C3BC
	|-Enumerable.Take<KeyValuePair<object, object>>
	|
	|-RVA: 0x792C438 Offset: 0x792C438 VA: 0x792C438
	|-Enumerable.Take<object>
	|
	|-RVA: 0x792C4B4 Offset: 0x792C4B4 VA: 0x792C4B4
	|-Enumerable.Take<uint>
	|
	|-RVA: 0x792C530 Offset: 0x792C530 VA: 0x792C530
	|-Enumerable.Take<__Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> TakeIterator<TSource>(IEnumerable<TSource> source, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792C5E4 Offset: 0x792C5E4 VA: 0x792C5E4
	|-Enumerable.TakeIterator<KeyValuePair<object, object>>
	|
	|-RVA: 0x792C6D0 Offset: 0x792C6D0 VA: 0x792C6D0
	|-Enumerable.TakeIterator<object>
	|
	|-RVA: 0x792C7BC Offset: 0x792C7BC VA: 0x792C7BC
	|-Enumerable.TakeIterator<uint>
	|
	|-RVA: 0x792C8A8 Offset: 0x792C8A8 VA: 0x792C8A8
	|-Enumerable.TakeIterator<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Skip<TSource>(IEnumerable<TSource> source, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792BCA0 Offset: 0x792BCA0 VA: 0x792BCA0
	|-Enumerable.Skip<KeyValuePair<object, object>>
	|
	|-RVA: 0x792BD1C Offset: 0x792BD1C VA: 0x792BD1C
	|-Enumerable.Skip<object>
	|
	|-RVA: 0x792BD98 Offset: 0x792BD98 VA: 0x792BD98
	|-Enumerable.Skip<__Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> SkipIterator<TSource>(IEnumerable<TSource> source, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792BE4C Offset: 0x792BE4C VA: 0x792BE4C
	|-Enumerable.SkipIterator<KeyValuePair<object, object>>
	|
	|-RVA: 0x792BF38 Offset: 0x792BF38 VA: 0x792BF38
	|-Enumerable.SkipIterator<object>
	|
	|-RVA: 0x792C024 Offset: 0x792C024 VA: 0x792C024
	|-Enumerable.SkipIterator<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791F28C Offset: 0x791F28C VA: 0x791F28C
	|-Enumerable.OrderBy<KeyValuePair<object, object>, ulong>
	|
	|-RVA: 0x791F35C Offset: 0x791F35C VA: 0x791F35C
	|-Enumerable.OrderBy<byte, byte>
	|
	|-RVA: 0x791F42C Offset: 0x791F42C VA: 0x791F42C
	|-Enumerable.OrderBy<object, bool>
	|
	|-RVA: 0x791F4FC Offset: 0x791F4FC VA: 0x791F4FC
	|-Enumerable.OrderBy<object, DateTime>
	|
	|-RVA: 0x791F5CC Offset: 0x791F5CC VA: 0x791F5CC
	|-Enumerable.OrderBy<object, int>
	|
	|-RVA: 0x791F69C Offset: 0x791F69C VA: 0x791F69C
	|-Enumerable.OrderBy<object, float>
	|
	|-RVA: 0x791F76C Offset: 0x791F76C VA: 0x791F76C
	|-Enumerable.OrderBy<object, uint>
	|
	|-RVA: 0x791F83C Offset: 0x791F83C VA: 0x791F83C
	|-Enumerable.OrderBy<object, ulong>
	|
	|-RVA: 0x791F90C Offset: 0x791F90C VA: 0x791F90C
	|-Enumerable.OrderBy<float, float>
	|
	|-RVA: 0x791F9DC Offset: 0x791F9DC VA: 0x791F9DC
	|-Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791FAD0 Offset: 0x791FAD0 VA: 0x791FAD0
	|-Enumerable.OrderByDescending<KeyValuePair<uint, bool>, bool>
	|
	|-RVA: 0x791FBA0 Offset: 0x791FBA0 VA: 0x791FBA0
	|-Enumerable.OrderByDescending<object, int>
	|
	|-RVA: 0x791FC70 Offset: 0x791FC70 VA: 0x791FC70
	|-Enumerable.OrderByDescending<object, uint>
	|
	|-RVA: 0x791FD40 Offset: 0x791FD40 VA: 0x791FD40
	|-Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792CA38 Offset: 0x792CA38 VA: 0x792CA38
	|-Enumerable.ThenBy<object, uint>
	|
	|-RVA: 0x792CB38 Offset: 0x792CB38 VA: 0x792CB38
	|-Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IOrderedEnumerable<TSource> ThenByDescending<TSource, TKey>(IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792CC38 Offset: 0x792CC38 VA: 0x792CC38
	|-Enumerable.ThenByDescending<object, uint>
	|
	|-RVA: 0x792CD38 Offset: 0x792CD38 VA: 0x792CD38
	|-Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Concat<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x790AE6C Offset: 0x790AE6C VA: 0x790AE6C
	|-Enumerable.Concat<object>
	|
	|-RVA: 0x790AF08 Offset: 0x790AF08 VA: 0x790AF08
	|-Enumerable.Concat<uint>
	|
	|-RVA: 0x790AFA4 Offset: 0x790AFA4 VA: 0x790AFA4
	|-Enumerable.Concat<__Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> ConcatIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x790B078 Offset: 0x790B078 VA: 0x790B078
	|-Enumerable.ConcatIterator<object>
	|
	|-RVA: 0x790B170 Offset: 0x790B170 VA: 0x790B170
	|-Enumerable.ConcatIterator<uint>
	|
	|-RVA: 0x790B268 Offset: 0x790B268 VA: 0x790B268
	|-Enumerable.ConcatIterator<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Distinct<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7910858 Offset: 0x7910858 VA: 0x7910858
	|-Enumerable.Distinct<long>
	|
	|-RVA: 0x79108C8 Offset: 0x79108C8 VA: 0x79108C8
	|-Enumerable.Distinct<object>
	|
	|-RVA: 0x7910938 Offset: 0x7910938 VA: 0x7910938
	|-Enumerable.Distinct<uint>
	|
	|-RVA: 0x79109A8 Offset: 0x79109A8 VA: 0x79109A8
	|-Enumerable.Distinct<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Distinct<TSource>(IEnumerable<TSource> source, IEqualityComparer<TSource> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7910A50 Offset: 0x7910A50 VA: 0x7910A50
	|-Enumerable.Distinct<object>
	|
	|-RVA: 0x7910ACC Offset: 0x7910ACC VA: 0x7910ACC
	|-Enumerable.Distinct<__Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> DistinctIterator<TSource>(IEnumerable<TSource> source, IEqualityComparer<TSource> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7910B80 Offset: 0x7910B80 VA: 0x7910B80
	|-Enumerable.DistinctIterator<long>
	|
	|-RVA: 0x7910C78 Offset: 0x7910C78 VA: 0x7910C78
	|-Enumerable.DistinctIterator<object>
	|
	|-RVA: 0x7910D70 Offset: 0x7910D70 VA: 0x7910D70
	|-Enumerable.DistinctIterator<uint>
	|
	|-RVA: 0x7910E68 Offset: 0x7910E68 VA: 0x7910E68
	|-Enumerable.DistinctIterator<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Union<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7930680 Offset: 0x7930680 VA: 0x7930680
	|-Enumerable.Union<long>
	|
	|-RVA: 0x7930720 Offset: 0x7930720 VA: 0x7930720
	|-Enumerable.Union<object>
	|
	|-RVA: 0x79307C0 Offset: 0x79307C0 VA: 0x79307C0
	|-Enumerable.Union<__Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> UnionIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7930898 Offset: 0x7930898 VA: 0x7930898
	|-Enumerable.UnionIterator<long>
	|
	|-RVA: 0x79309AC Offset: 0x79309AC VA: 0x79309AC
	|-Enumerable.UnionIterator<object>
	|
	|-RVA: 0x7930AC0 Offset: 0x7930AC0 VA: 0x7930AC0
	|-Enumerable.UnionIterator<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Intersect<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791A688 Offset: 0x791A688 VA: 0x791A688
	|-Enumerable.Intersect<object>
	|
	|-RVA: 0x791A728 Offset: 0x791A728 VA: 0x791A728
	|-Enumerable.Intersect<__Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> IntersectIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791A800 Offset: 0x791A800 VA: 0x791A800
	|-Enumerable.IntersectIterator<object>
	|
	|-RVA: 0x791A914 Offset: 0x791A914 VA: 0x791A914
	|-Enumerable.IntersectIterator<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Except<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791412C Offset: 0x791412C VA: 0x791412C
	|-Enumerable.Except<KeyValuePair<object, bool>>
	|
	|-RVA: 0x79141CC Offset: 0x79141CC VA: 0x79141CC
	|-Enumerable.Except<KeyValuePair<object, object>>
	|
	|-RVA: 0x791426C Offset: 0x791426C VA: 0x791426C
	|-Enumerable.Except<long>
	|
	|-RVA: 0x791430C Offset: 0x791430C VA: 0x791430C
	|-Enumerable.Except<uint>
	|
	|-RVA: 0x79143AC Offset: 0x79143AC VA: 0x79143AC
	|-Enumerable.Except<__Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> ExceptIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7914484 Offset: 0x7914484 VA: 0x7914484
	|-Enumerable.ExceptIterator<KeyValuePair<object, bool>>
	|
	|-RVA: 0x7914598 Offset: 0x7914598 VA: 0x7914598
	|-Enumerable.ExceptIterator<KeyValuePair<object, object>>
	|
	|-RVA: 0x79146AC Offset: 0x79146AC VA: 0x79146AC
	|-Enumerable.ExceptIterator<long>
	|
	|-RVA: 0x79147C0 Offset: 0x79147C0 VA: 0x79147C0
	|-Enumerable.ExceptIterator<uint>
	|
	|-RVA: 0x79148D4 Offset: 0x79148D4 VA: 0x79148D4
	|-Enumerable.ExceptIterator<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Reverse<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7920398 Offset: 0x7920398 VA: 0x7920398
	|-Enumerable.Reverse<KeyValuePair<uint, object>>
	|
	|-RVA: 0x7920404 Offset: 0x7920404 VA: 0x7920404
	|-Enumerable.Reverse<ulong>
	|
	|-RVA: 0x7920470 Offset: 0x7920470 VA: 0x7920470
	|-Enumerable.Reverse<__Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> ReverseIterator<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7920514 Offset: 0x7920514 VA: 0x7920514
	|-Enumerable.ReverseIterator<KeyValuePair<uint, object>>
	|
	|-RVA: 0x79205F8 Offset: 0x79205F8 VA: 0x79205F8
	|-Enumerable.ReverseIterator<ulong>
	|
	|-RVA: 0x79206DC Offset: 0x79206DC VA: 0x79206DC
	|-Enumerable.ReverseIterator<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static bool SequenceEqual<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7928904 Offset: 0x7928904 VA: 0x7928904
	|-Enumerable.SequenceEqual<byte>
	|
	|-RVA: 0x7928970 Offset: 0x7928970 VA: 0x7928970
	|-Enumerable.SequenceEqual<int>
	|
	|-RVA: 0x79289DC Offset: 0x79289DC VA: 0x79289DC
	|-Enumerable.SequenceEqual<object>
	|
	|-RVA: 0x7928A48 Offset: 0x7928A48 VA: 0x7928A48
	|-Enumerable.SequenceEqual<uint>
	|
	|-RVA: 0x7928AB4 Offset: 0x7928AB4 VA: 0x7928AB4
	|-Enumerable.SequenceEqual<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static bool SequenceEqual<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7928B54 Offset: 0x7928B54 VA: 0x7928B54
	|-Enumerable.SequenceEqual<byte>
	|
	|-RVA: 0x79292F4 Offset: 0x79292F4 VA: 0x79292F4
	|-Enumerable.SequenceEqual<int>
	|
	|-RVA: 0x7929A94 Offset: 0x7929A94 VA: 0x7929A94
	|-Enumerable.SequenceEqual<object>
	|
	|-RVA: 0x792A234 Offset: 0x792A234 VA: 0x792A234
	|-Enumerable.SequenceEqual<uint>
	|
	|-RVA: 0x792A9D4 Offset: 0x792A9D4 VA: 0x792A9D4
	|-Enumerable.SequenceEqual<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static TSource[] ToArray<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792CE38 Offset: 0x792CE38 VA: 0x792CE38
	|-Enumerable.ToArray<KeyValuePair<object, object>>
	|
	|-RVA: 0x792CEE0 Offset: 0x792CEE0 VA: 0x792CEE0
	|-Enumerable.ToArray<KeyValuePair<ulong, object>>
	|
	|-RVA: 0x792CF88 Offset: 0x792CF88 VA: 0x792CF88
	|-Enumerable.ToArray<HMGPJFPFGNN>
	|
	|-RVA: 0x792D030 Offset: 0x792D030 VA: 0x792D030
	|-Enumerable.ToArray<int>
	|
	|-RVA: 0x792D0D8 Offset: 0x792D0D8 VA: 0x792D0D8
	|-Enumerable.ToArray<long>
	|
	|-RVA: 0x792D180 Offset: 0x792D180 VA: 0x792D180
	|-Enumerable.ToArray<object>
	|
	|-RVA: 0x792D228 Offset: 0x792D228 VA: 0x792D228
	|-Enumerable.ToArray<float>
	|
	|-RVA: 0x792D2D0 Offset: 0x792D2D0 VA: 0x792D2D0
	|-Enumerable.ToArray<uint>
	|
	|-RVA: 0x792D378 Offset: 0x792D378 VA: 0x792D378
	|-Enumerable.ToArray<ulong>
	|
	|-RVA: 0x792D420 Offset: 0x792D420 VA: 0x792D420
	|-Enumerable.ToArray<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static List<TSource> ToList<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792F8DC Offset: 0x792F8DC VA: 0x792F8DC
	|-Enumerable.ToList<KeyValuePair<int, int>>
	|
	|-RVA: 0x792F9B4 Offset: 0x792F9B4 VA: 0x792F9B4
	|-Enumerable.ToList<KeyValuePair<int, object>>
	|
	|-RVA: 0x792FA8C Offset: 0x792FA8C VA: 0x792FA8C
	|-Enumerable.ToList<KeyValuePair<object, bool>>
	|
	|-RVA: 0x792FB64 Offset: 0x792FB64 VA: 0x792FB64
	|-Enumerable.ToList<KeyValuePair<object, object>>
	|
	|-RVA: 0x792FC3C Offset: 0x792FC3C VA: 0x792FC3C
	|-Enumerable.ToList<KeyValuePair<uint, object>>
	|
	|-RVA: 0x792FD14 Offset: 0x792FD14 VA: 0x792FD14
	|-Enumerable.ToList<byte>
	|
	|-RVA: 0x792FDEC Offset: 0x792FDEC VA: 0x792FDEC
	|-Enumerable.ToList<HMGPJFPFGNN>
	|
	|-RVA: 0x792FEC4 Offset: 0x792FEC4 VA: 0x792FEC4
	|-Enumerable.ToList<int>
	|
	|-RVA: 0x792FF9C Offset: 0x792FF9C VA: 0x792FF9C
	|-Enumerable.ToList<Int32Enum>
	|
	|-RVA: 0x7930074 Offset: 0x7930074 VA: 0x7930074
	|-Enumerable.ToList<long>
	|
	|-RVA: 0x793014C Offset: 0x793014C VA: 0x793014C
	|-Enumerable.ToList<object>
	|
	|-RVA: 0x7930224 Offset: 0x7930224 VA: 0x7930224
	|-Enumerable.ToList<ResourceID>
	|
	|-RVA: 0x79302FC Offset: 0x79302FC VA: 0x79302FC
	|-Enumerable.ToList<sbyte>
	|
	|-RVA: 0x79303D4 Offset: 0x79303D4 VA: 0x79303D4
	|-Enumerable.ToList<uint>
	|
	|-RVA: 0x79304AC Offset: 0x79304AC VA: 0x79304AC
	|-Enumerable.ToList<ulong>
	|
	|-RVA: 0x7930584 Offset: 0x7930584 VA: 0x7930584
	|-Enumerable.ToList<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792D4F0 Offset: 0x792D4F0 VA: 0x792D4F0
	|-Enumerable.ToDictionary<object, long>
	|
	|-RVA: 0x792D594 Offset: 0x792D594 VA: 0x792D594
	|-Enumerable.ToDictionary<object, ulong>
	|
	|-RVA: 0x792D638 Offset: 0x792D638 VA: 0x792D638
	|-Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792D728 Offset: 0x792D728 VA: 0x792D728
	|-Enumerable.ToDictionary<KeyValuePair<object, object>, object, object>
	|
	|-RVA: 0x792D79C Offset: 0x792D79C VA: 0x792D79C
	|-Enumerable.ToDictionary<KeyValuePair<uint, bool>, uint, bool>
	|
	|-RVA: 0x792D810 Offset: 0x792D810 VA: 0x792D810
	|-Enumerable.ToDictionary<object, object, object>
	|
	|-RVA: 0x792D884 Offset: 0x792D884 VA: 0x792D884
	|-Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792D92C Offset: 0x792D92C VA: 0x792D92C
	|-Enumerable.ToDictionary<KeyValuePair<object, object>, object, object>
	|
	|-RVA: 0x792DDF8 Offset: 0x792DDF8 VA: 0x792DDF8
	|-Enumerable.ToDictionary<KeyValuePair<uint, bool>, uint, bool>
	|
	|-RVA: 0x792E2B8 Offset: 0x792E2B8 VA: 0x792E2B8
	|-Enumerable.ToDictionary<object, long, object>
	|
	|-RVA: 0x792E778 Offset: 0x792E778 VA: 0x792E778
	|-Enumerable.ToDictionary<object, object, object>
	|
	|-RVA: 0x792EC38 Offset: 0x792EC38 VA: 0x792EC38
	|-Enumerable.ToDictionary<object, ulong, object>
	|
	|-RVA: 0x792F0F8 Offset: 0x792F0F8 VA: 0x792F0F8
	|-Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> DefaultIfEmpty<TSource>(IEnumerable<TSource> source, TSource defaultValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7910310 Offset: 0x7910310 VA: 0x7910310
	|-Enumerable.DefaultIfEmpty<float>
	|
	|-RVA: 0x791038C Offset: 0x791038C VA: 0x791038C
	|-Enumerable.DefaultIfEmpty<__Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> DefaultIfEmptyIterator<TSource>(IEnumerable<TSource> source, TSource defaultValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791053C Offset: 0x791053C VA: 0x791053C
	|-Enumerable.DefaultIfEmptyIterator<float>
	|
	|-RVA: 0x7910630 Offset: 0x7910630 VA: 0x7910630
	|-Enumerable.DefaultIfEmptyIterator<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static IEnumerable<TResult> OfType<TResult>(IEnumerable source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791EF60 Offset: 0x791EF60 VA: 0x791EF60
	|-Enumerable.OfType<object>
	|
	|-RVA: 0x791EFCC Offset: 0x791EFCC VA: 0x791EFCC
	|-Enumerable.OfType<__Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private static IEnumerable<TResult> OfTypeIterator<TResult>(IEnumerable source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791F070 Offset: 0x791F070 VA: 0x791F070
	|-Enumerable.OfTypeIterator<object>
	|
	|-RVA: 0x791F154 Offset: 0x791F154 VA: 0x791F154
	|-Enumerable.OfTypeIterator<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static TSource First<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7914AB4 Offset: 0x7914AB4 VA: 0x7914AB4
	|-Enumerable.First<KeyValuePair<HMGPJFPFGNN, object>>
	|
	|-RVA: 0x791507C Offset: 0x791507C VA: 0x791507C
	|-Enumerable.First<KeyValuePair<int, object>>
	|
	|-RVA: 0x791561C Offset: 0x791561C VA: 0x791561C
	|-Enumerable.First<KeyValuePair<object, object>>
	|
	|-RVA: 0x7915BBC Offset: 0x7915BBC VA: 0x7915BBC
	|-Enumerable.First<KeyValuePair<uint, object>>
	|
	|-RVA: 0x791615C Offset: 0x791615C VA: 0x791615C
	|-Enumerable.First<int>
	|
	|-RVA: 0x79166F0 Offset: 0x79166F0 VA: 0x79166F0
	|-Enumerable.First<object>
	|
	|-RVA: 0x7916C84 Offset: 0x7916C84 VA: 0x7916C84
	|-Enumerable.First<float>
	|
	|-RVA: 0x7917224 Offset: 0x7917224 VA: 0x7917224
	|-Enumerable.First<uint>
	|
	|-RVA: 0x79177B8 Offset: 0x79177B8 VA: 0x79177B8
	|-Enumerable.First<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static TSource First<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7917E28 Offset: 0x7917E28 VA: 0x7917E28
	|-Enumerable.First<int>
	|
	|-RVA: 0x7918204 Offset: 0x7918204 VA: 0x7918204
	|-Enumerable.First<object>
	|
	|-RVA: 0x79185E0 Offset: 0x79185E0 VA: 0x79185E0
	|-Enumerable.First<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static TSource FirstOrDefault<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7918B74 Offset: 0x7918B74 VA: 0x7918B74
	|-Enumerable.FirstOrDefault<KeyValuePair<object, object>>
	|
	|-RVA: 0x7919118 Offset: 0x7919118 VA: 0x7919118
	|-Enumerable.FirstOrDefault<object>
	|
	|-RVA: 0x79196A4 Offset: 0x79196A4 VA: 0x79196A4
	|-Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static TSource FirstOrDefault<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7919D14 Offset: 0x7919D14 VA: 0x7919D14
	|-Enumerable.FirstOrDefault<object>
	|
	|-RVA: 0x791A0E4 Offset: 0x791A0E4 VA: 0x791A0E4
	|-Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static TSource Last<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791AAF4 Offset: 0x791AAF4 VA: 0x791AAF4
	|-Enumerable.Last<KeyValuePair<object, object>>
	|
	|-RVA: 0x791B118 Offset: 0x791B118 VA: 0x791B118
	|-Enumerable.Last<int>
	|
	|-RVA: 0x791B72C Offset: 0x791B72C VA: 0x791B72C
	|-Enumerable.Last<object>
	|
	|-RVA: 0x791BD40 Offset: 0x791BD40 VA: 0x791BD40
	|-Enumerable.Last<uint>
	|
	|-RVA: 0x791C354 Offset: 0x791C354 VA: 0x791C354
	|-Enumerable.Last<Vector3>
	|
	|-RVA: 0x791C994 Offset: 0x791C994 VA: 0x791C994
	|-Enumerable.Last<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static TSource LastOrDefault<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791D0C8 Offset: 0x791D0C8 VA: 0x791D0C8
	|-Enumerable.LastOrDefault<object>
	|
	|-RVA: 0x791D6D0 Offset: 0x791D6D0 VA: 0x791D6D0
	|-Enumerable.LastOrDefault<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static TSource SingleOrDefault<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792B2A8 Offset: 0x792B2A8 VA: 0x792B2A8
	|-Enumerable.SingleOrDefault<object>
	|
	|-RVA: 0x792B6C8 Offset: 0x792B6C8 VA: 0x792B6C8
	|-Enumerable.SingleOrDefault<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static TSource ElementAt<TSource>(IEnumerable<TSource> source, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7910FF8 Offset: 0x7910FF8 VA: 0x7910FF8
	|-Enumerable.ElementAt<KeyValuePair<object, object>>
	|
	|-RVA: 0x79114E8 Offset: 0x79114E8 VA: 0x79114E8
	|-Enumerable.ElementAt<KeyValuePair<uint, object>>
	|
	|-RVA: 0x79119D8 Offset: 0x79119D8 VA: 0x79119D8
	|-Enumerable.ElementAt<KeyValuePair<uint, float>>
	|
	|-RVA: 0x7911EB8 Offset: 0x7911EB8 VA: 0x7911EB8
	|-Enumerable.ElementAt<KeyValuePair<uint, uint>>
	|
	|-RVA: 0x7912398 Offset: 0x7912398 VA: 0x7912398
	|-Enumerable.ElementAt<object>
	|
	|-RVA: 0x7912878 Offset: 0x7912878 VA: 0x7912878
	|-Enumerable.ElementAt<ResourceID>
	|
	|-RVA: 0x7912D58 Offset: 0x7912D58 VA: 0x7912D58
	|-Enumerable.ElementAt<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static TSource ElementAtOrDefault<TSource>(IEnumerable<TSource> source, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7913324 Offset: 0x7913324 VA: 0x7913324
	|-Enumerable.ElementAtOrDefault<object>
	|
	|-RVA: 0x79138C8 Offset: 0x79138C8 VA: 0x79138C8
	|-Enumerable.ElementAtOrDefault<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static IEnumerable<TResult> Repeat<TResult>(TResult element, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791FE34 Offset: 0x791FE34 VA: 0x791FE34
	|-Enumerable.Repeat<HMGPJFPFGNN>
	|
	|-RVA: 0x791FECC Offset: 0x791FECC VA: 0x791FECC
	|-Enumerable.Repeat<__Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private static IEnumerable<TResult> RepeatIterator<TResult>(TResult element, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7920084 Offset: 0x7920084 VA: 0x7920084
	|-Enumerable.RepeatIterator<HMGPJFPFGNN>
	|
	|-RVA: 0x7920170 Offset: 0x7920170 VA: 0x7920170
	|-Enumerable.RepeatIterator<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static IEnumerable<TResult> Empty<TResult>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7913F6C Offset: 0x7913F6C VA: 0x7913F6C
	|-Enumerable.Empty<object>
	|
	|-RVA: 0x791404C Offset: 0x791404C VA: 0x791404C
	|-Enumerable.Empty<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static bool Any<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79002BC Offset: 0x79002BC VA: 0x79002BC
	|-Enumerable.Any<KeyValuePair<object, bool>>
	|
	|-RVA: 0x7900564 Offset: 0x7900564 VA: 0x7900564
	|-Enumerable.Any<KeyValuePair<object, object>>
	|
	|-RVA: 0x790080C Offset: 0x790080C VA: 0x790080C
	|-Enumerable.Any<object>
	|
	|-RVA: 0x7900AB4 Offset: 0x7900AB4 VA: 0x7900AB4
	|-Enumerable.Any<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static bool Any<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7900D5C Offset: 0x7900D5C VA: 0x7900D5C
	|-Enumerable.Any<int>
	|
	|-RVA: 0x7901108 Offset: 0x7901108 VA: 0x7901108
	|-Enumerable.Any<object>
	|
	|-RVA: 0x79014B4 Offset: 0x79014B4 VA: 0x79014B4
	|-Enumerable.Any<uint>
	|
	|-RVA: 0x7901860 Offset: 0x7901860 VA: 0x7901860
	|-Enumerable.Any<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static bool All<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FEF14 Offset: 0x78FEF14 VA: 0x78FEF14
	|-Enumerable.All<char>
	|
	|-RVA: 0x78FF2C4 Offset: 0x78FF2C4 VA: 0x78FF2C4
	|-Enumerable.All<object>
	|
	|-RVA: 0x78FF674 Offset: 0x78FF674 VA: 0x78FF674
	|-Enumerable.All<ResourceID>
	|
	|-RVA: 0x78FFA24 Offset: 0x78FFA24 VA: 0x78FFA24
	|-Enumerable.All<uint>
	|
	|-RVA: 0x78FFDD4 Offset: 0x78FFDD4 VA: 0x78FFDD4
	|-Enumerable.All<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static int Count<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x790DA10 Offset: 0x790DA10 VA: 0x790DA10
	|-Enumerable.Count<KeyValuePair<long, object>>
	|
	|-RVA: 0x790DEAC Offset: 0x790DEAC VA: 0x790DEAC
	|-Enumerable.Count<bool>
	|
	|-RVA: 0x790E348 Offset: 0x790E348 VA: 0x790E348
	|-Enumerable.Count<HMGPJFPFGNN>
	|
	|-RVA: 0x790E7E4 Offset: 0x790E7E4 VA: 0x790E7E4
	|-Enumerable.Count<long>
	|
	|-RVA: 0x790EC80 Offset: 0x790EC80 VA: 0x790EC80
	|-Enumerable.Count<object>
	|
	|-RVA: 0x790F11C Offset: 0x790F11C VA: 0x790F11C
	|-Enumerable.Count<uint>
	|
	|-RVA: 0x790F5B8 Offset: 0x790F5B8 VA: 0x790F5B8
	|-Enumerable.Count<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static int Count<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x790FA54 Offset: 0x790FA54 VA: 0x790FA54
	|-Enumerable.Count<uint>
	|
	|-RVA: 0x790FE18 Offset: 0x790FE18 VA: 0x790FE18
	|-Enumerable.Count<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static bool Contains<TSource>(IEnumerable<TSource> source, TSource value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x790B3F8 Offset: 0x790B3F8 VA: 0x790B3F8
	|-Enumerable.Contains<int>
	|
	|-RVA: 0x790B58C Offset: 0x790B58C VA: 0x790B58C
	|-Enumerable.Contains<long>
	|
	|-RVA: 0x790B720 Offset: 0x790B720 VA: 0x790B720
	|-Enumerable.Contains<object>
	|
	|-RVA: 0x790B8B4 Offset: 0x790B8B4 VA: 0x790B8B4
	|-Enumerable.Contains<uint>
	|
	|-RVA: 0x790BA48 Offset: 0x790BA48 VA: 0x790BA48
	|-Enumerable.Contains<ulong>
	|
	|-RVA: 0x790BBDC Offset: 0x790BBDC VA: 0x790BBDC
	|-Enumerable.Contains<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static bool Contains<TSource>(IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x790BF04 Offset: 0x790BF04 VA: 0x790BF04
	|-Enumerable.Contains<int>
	|
	|-RVA: 0x790C344 Offset: 0x790C344 VA: 0x790C344
	|-Enumerable.Contains<long>
	|
	|-RVA: 0x790C784 Offset: 0x790C784 VA: 0x790C784
	|-Enumerable.Contains<object>
	|
	|-RVA: 0x790CBC4 Offset: 0x790CBC4 VA: 0x790CBC4
	|-Enumerable.Contains<uint>
	|
	|-RVA: 0x790D004 Offset: 0x790D004 VA: 0x790D004
	|-Enumerable.Contains<ulong>
	|
	|-RVA: 0x790D444 Offset: 0x790D444 VA: 0x790D444
	|-Enumerable.Contains<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static TSource Aggregate<TSource>(IEnumerable<TSource> source, Func<TSource, TSource, TSource> func) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FE32C Offset: 0x78FE32C VA: 0x78FE32C
	|-Enumerable.Aggregate<object>
	|
	|-RVA: 0x78FE81C Offset: 0x78FE81C VA: 0x78FE81C
	|-Enumerable.Aggregate<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: 0x8C6D75C Offset: 0x8C6D75C VA: 0x8C6D75C
	public static int Sum(IEnumerable<int> source) { }

	[Extension]
	// RVA: 0x8C6DAA0 Offset: 0x8C6DAA0 VA: 0x8C6DAA0
	public static long Sum(IEnumerable<long> source) { }

	[Extension]
	// RVA: 0x8C6DE00 Offset: 0x8C6DE00 VA: 0x8C6DE00
	public static float Sum(IEnumerable<float> source) { }

	[Extension]
	// RVA: -1 Offset: -1
	public static long Sum<TSource>(IEnumerable<TSource> source, Func<TSource, long> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792C1B4 Offset: 0x792C1B4 VA: 0x792C1B4
	|-Enumerable.Sum<object>
	|
	|-RVA: 0x792C294 Offset: 0x792C294 VA: 0x792C294
	|-Enumerable.Sum<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static float Sum<TSource>(IEnumerable<TSource> source, Func<TSource, float> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x792C224 Offset: 0x792C224 VA: 0x792C224
	|-Enumerable.Sum<object>
	|
	|-RVA: 0x792C328 Offset: 0x792C328 VA: 0x792C328
	|-Enumerable.Sum<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: 0x8C6E12C Offset: 0x8C6E12C VA: 0x8C6E12C
	public static int Min(IEnumerable<int> source) { }

	[Extension]
	// RVA: -1 Offset: -1
	public static int Min<TSource>(IEnumerable<TSource> source, Func<TSource, int> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791EE5C Offset: 0x791EE5C VA: 0x791EE5C
	|-Enumerable.Min<object>
	|
	|-RVA: 0x791EECC Offset: 0x791EECC VA: 0x791EECC
	|-Enumerable.Min<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: 0x8C6E46C Offset: 0x8C6E46C VA: 0x8C6E46C
	public static int Max(IEnumerable<int> source) { }

	[Extension]
	// RVA: 0x8C6E7AC Offset: 0x8C6E7AC VA: 0x8C6E7AC
	public static float Max(IEnumerable<float> source) { }

	[Extension]
	// RVA: -1 Offset: -1
	public static TSource Max<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791DE04 Offset: 0x791DE04 VA: 0x791DE04
	|-Enumerable.Max<uint>
	|
	|-RVA: 0x791E238 Offset: 0x791E238 VA: 0x791E238
	|-Enumerable.Max<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static int Max<TSource>(IEnumerable<TSource> source, Func<TSource, int> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791EC54 Offset: 0x791EC54 VA: 0x791EC54
	|-Enumerable.Max<object>
	|
	|-RVA: 0x791ED34 Offset: 0x791ED34 VA: 0x791ED34
	|-Enumerable.Max<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static float Max<TSource>(IEnumerable<TSource> source, Func<TSource, float> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x791ECC4 Offset: 0x791ECC4 VA: 0x791ECC4
	|-Enumerable.Max<float>
	|
	|-RVA: 0x791EDC8 Offset: 0x791EDC8 VA: 0x791EDC8
	|-Enumerable.Max<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: 0x8C6EB14 Offset: 0x8C6EB14 VA: 0x8C6EB14
	public static float Average(IEnumerable<float> source) { }
}

// Dll : System.Core.dll
// Namespace: 
private abstract class Iterator<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 43862
{

	// Fields
	private int threadId; // 0x0
	internal int state; // 0x0
	internal TSource current; // 0x0

	// Properties
	public TSource Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817732C Offset: 0x817732C VA: 0x817732C
	|-Enumerable.Iterator<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x817754C Offset: 0x817754C VA: 0x817754C
	|-Enumerable.Iterator<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x817775C Offset: 0x817775C VA: 0x817775C
	|-Enumerable.Iterator<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x817796C Offset: 0x817796C VA: 0x817796C
	|-Enumerable.Iterator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x8177B7C Offset: 0x8177B7C VA: 0x8177B7C
	|-Enumerable.Iterator<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x8177D8C Offset: 0x8177D8C VA: 0x8177D8C
	|-Enumerable.Iterator<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x8177F98 Offset: 0x8177F98 VA: 0x8177F98
	|-Enumerable.Iterator<bool>..ctor
	|
	|-RVA: 0x81781A4 Offset: 0x81781A4 VA: 0x81781A4
	|-Enumerable.Iterator<byte>..ctor
	|
	|-RVA: 0x81783B0 Offset: 0x81783B0 VA: 0x81783B0
	|-Enumerable.Iterator<int>..ctor
	|
	|-RVA: 0x81785B8 Offset: 0x81785B8 VA: 0x81785B8
	|-Enumerable.Iterator<long>..ctor
	|
	|-RVA: 0x81787C4 Offset: 0x81787C4 VA: 0x81787C4
	|-Enumerable.Iterator<object>..ctor
	|
	|-RVA: 0x817898C Offset: 0x817898C VA: 0x817898C
	|-Enumerable.Iterator<sbyte>..ctor
	|
	|-RVA: 0x8178B98 Offset: 0x8178B98 VA: 0x8178B98
	|-Enumerable.Iterator<float>..ctor
	|
	|-RVA: 0x8178DA0 Offset: 0x8178DA0 VA: 0x8178DA0
	|-Enumerable.Iterator<uint>..ctor
	|
	|-RVA: 0x8178FA8 Offset: 0x8178FA8 VA: 0x8178FA8
	|-Enumerable.Iterator<ulong>..ctor
	|
	|-RVA: 0x81791B4 Offset: 0x81791B4 VA: 0x81791B4
	|-Enumerable.Iterator<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public TSource get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817736C Offset: 0x817736C VA: 0x817736C
	|-Enumerable.Iterator<KeyValuePair<HMGPJFPFGNN, object>>.get_Current
	|
	|-RVA: 0x817758C Offset: 0x817758C VA: 0x817758C
	|-Enumerable.Iterator<KeyValuePair<long, object>>.get_Current
	|
	|-RVA: 0x817779C Offset: 0x817779C VA: 0x817779C
	|-Enumerable.Iterator<KeyValuePair<object, bool>>.get_Current
	|
	|-RVA: 0x81779AC Offset: 0x81779AC VA: 0x81779AC
	|-Enumerable.Iterator<KeyValuePair<object, object>>.get_Current
	|
	|-RVA: 0x8177BBC Offset: 0x8177BBC VA: 0x8177BBC
	|-Enumerable.Iterator<KeyValuePair<uint, object>>.get_Current
	|
	|-RVA: 0x8177DCC Offset: 0x8177DCC VA: 0x8177DCC
	|-Enumerable.Iterator<KeyValuePair<uint, uint>>.get_Current
	|
	|-RVA: 0x8177FD8 Offset: 0x8177FD8 VA: 0x8177FD8
	|-Enumerable.Iterator<bool>.get_Current
	|
	|-RVA: 0x81781E4 Offset: 0x81781E4 VA: 0x81781E4
	|-Enumerable.Iterator<byte>.get_Current
	|
	|-RVA: 0x81783F0 Offset: 0x81783F0 VA: 0x81783F0
	|-Enumerable.Iterator<int>.get_Current
	|
	|-RVA: 0x81785F8 Offset: 0x81785F8 VA: 0x81785F8
	|-Enumerable.Iterator<long>.get_Current
	|
	|-RVA: 0x8178804 Offset: 0x8178804 VA: 0x8178804
	|-Enumerable.Iterator<object>.get_Current
	|
	|-RVA: 0x81789CC Offset: 0x81789CC VA: 0x81789CC
	|-Enumerable.Iterator<sbyte>.get_Current
	|
	|-RVA: 0x8178BD8 Offset: 0x8178BD8 VA: 0x8178BD8
	|-Enumerable.Iterator<float>.get_Current
	|
	|-RVA: 0x8178DE0 Offset: 0x8178DE0 VA: 0x8178DE0
	|-Enumerable.Iterator<uint>.get_Current
	|
	|-RVA: 0x8178FE8 Offset: 0x8178FE8 VA: 0x8178FE8
	|-Enumerable.Iterator<ulong>.get_Current
	|
	|-RVA: 0x817924C Offset: 0x817924C VA: 0x817924C
	|-Enumerable.Iterator<__Il2CppFullySharedGenericType>.get_Current
	*/

	//  Slot: 11
	public abstract Enumerable.Iterator<TSource> Clone();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-Enumerable.Iterator<__Il2CppFullySharedGenericType>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817737C Offset: 0x817737C VA: 0x817737C
	|-Enumerable.Iterator<KeyValuePair<HMGPJFPFGNN, object>>.Dispose
	|
	|-RVA: 0x8177598 Offset: 0x8177598 VA: 0x8177598
	|-Enumerable.Iterator<KeyValuePair<long, object>>.Dispose
	|
	|-RVA: 0x81777A8 Offset: 0x81777A8 VA: 0x81777A8
	|-Enumerable.Iterator<KeyValuePair<object, bool>>.Dispose
	|
	|-RVA: 0x81779B8 Offset: 0x81779B8 VA: 0x81779B8
	|-Enumerable.Iterator<KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0x8177BC8 Offset: 0x8177BC8 VA: 0x8177BC8
	|-Enumerable.Iterator<KeyValuePair<uint, object>>.Dispose
	|
	|-RVA: 0x8177DD4 Offset: 0x8177DD4 VA: 0x8177DD4
	|-Enumerable.Iterator<KeyValuePair<uint, uint>>.Dispose
	|
	|-RVA: 0x8177FE0 Offset: 0x8177FE0 VA: 0x8177FE0
	|-Enumerable.Iterator<bool>.Dispose
	|
	|-RVA: 0x81781EC Offset: 0x81781EC VA: 0x81781EC
	|-Enumerable.Iterator<byte>.Dispose
	|
	|-RVA: 0x81783F8 Offset: 0x81783F8 VA: 0x81783F8
	|-Enumerable.Iterator<int>.Dispose
	|
	|-RVA: 0x8178600 Offset: 0x8178600 VA: 0x8178600
	|-Enumerable.Iterator<long>.Dispose
	|
	|-RVA: 0x817880C Offset: 0x817880C VA: 0x817880C
	|-Enumerable.Iterator<object>.Dispose
	|
	|-RVA: 0x81789D4 Offset: 0x81789D4 VA: 0x81789D4
	|-Enumerable.Iterator<sbyte>.Dispose
	|
	|-RVA: 0x8178BE0 Offset: 0x8178BE0 VA: 0x8178BE0
	|-Enumerable.Iterator<float>.Dispose
	|
	|-RVA: 0x8178DE8 Offset: 0x8178DE8 VA: 0x8178DE8
	|-Enumerable.Iterator<uint>.Dispose
	|
	|-RVA: 0x8178FF0 Offset: 0x8178FF0 VA: 0x8178FF0
	|-Enumerable.Iterator<ulong>.Dispose
	|
	|-RVA: 0x81792D8 Offset: 0x81792D8 VA: 0x81792D8
	|-Enumerable.Iterator<__Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public IEnumerator<TSource> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8177394 Offset: 0x8177394 VA: 0x8177394
	|-Enumerable.Iterator<KeyValuePair<HMGPJFPFGNN, object>>.GetEnumerator
	|
	|-RVA: 0x81775A8 Offset: 0x81775A8 VA: 0x81775A8
	|-Enumerable.Iterator<KeyValuePair<long, object>>.GetEnumerator
	|
	|-RVA: 0x81777B8 Offset: 0x81777B8 VA: 0x81777B8
	|-Enumerable.Iterator<KeyValuePair<object, bool>>.GetEnumerator
	|
	|-RVA: 0x81779C8 Offset: 0x81779C8 VA: 0x81779C8
	|-Enumerable.Iterator<KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x8177BD8 Offset: 0x8177BD8 VA: 0x8177BD8
	|-Enumerable.Iterator<KeyValuePair<uint, object>>.GetEnumerator
	|
	|-RVA: 0x8177DE4 Offset: 0x8177DE4 VA: 0x8177DE4
	|-Enumerable.Iterator<KeyValuePair<uint, uint>>.GetEnumerator
	|
	|-RVA: 0x8177FF0 Offset: 0x8177FF0 VA: 0x8177FF0
	|-Enumerable.Iterator<bool>.GetEnumerator
	|
	|-RVA: 0x81781FC Offset: 0x81781FC VA: 0x81781FC
	|-Enumerable.Iterator<byte>.GetEnumerator
	|
	|-RVA: 0x8178404 Offset: 0x8178404 VA: 0x8178404
	|-Enumerable.Iterator<int>.GetEnumerator
	|
	|-RVA: 0x8178610 Offset: 0x8178610 VA: 0x8178610
	|-Enumerable.Iterator<long>.GetEnumerator
	|
	|-RVA: 0x817881C Offset: 0x817881C VA: 0x817881C
	|-Enumerable.Iterator<object>.GetEnumerator
	|
	|-RVA: 0x81789E4 Offset: 0x81789E4 VA: 0x81789E4
	|-Enumerable.Iterator<sbyte>.GetEnumerator
	|
	|-RVA: 0x8178BEC Offset: 0x8178BEC VA: 0x8178BEC
	|-Enumerable.Iterator<float>.GetEnumerator
	|
	|-RVA: 0x8178DF4 Offset: 0x8178DF4 VA: 0x8178DF4
	|-Enumerable.Iterator<uint>.GetEnumerator
	|
	|-RVA: 0x8179000 Offset: 0x8179000 VA: 0x8179000
	|-Enumerable.Iterator<ulong>.GetEnumerator
	|
	|-RVA: 0x81793AC Offset: 0x81793AC VA: 0x81793AC
	|-Enumerable.Iterator<__Il2CppFullySharedGenericType>.GetEnumerator
	*/

	//  Slot: 13
	public abstract bool MoveNext();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-Enumerable.Iterator<__Il2CppFullySharedGenericType>.MoveNext
	*/

	//  Slot: 14
	public abstract IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-Enumerable.Iterator<__Il2CppFullySharedGenericType>.Select<__Il2CppFullySharedGenericType>
	*/

	//  Slot: 15
	public abstract IEnumerable<TSource> Where(Func<TSource, bool> predicate);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-Enumerable.Iterator<__Il2CppFullySharedGenericType>.Where
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8177408 Offset: 0x8177408 VA: 0x8177408
	|-Enumerable.Iterator<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x817761C Offset: 0x817761C VA: 0x817761C
	|-Enumerable.Iterator<KeyValuePair<long, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x817782C Offset: 0x817782C VA: 0x817782C
	|-Enumerable.Iterator<KeyValuePair<object, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x8177A3C Offset: 0x8177A3C VA: 0x8177A3C
	|-Enumerable.Iterator<KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x8177C4C Offset: 0x8177C4C VA: 0x8177C4C
	|-Enumerable.Iterator<KeyValuePair<uint, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x8177E58 Offset: 0x8177E58 VA: 0x8177E58
	|-Enumerable.Iterator<KeyValuePair<uint, uint>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x8178064 Offset: 0x8178064 VA: 0x8178064
	|-Enumerable.Iterator<bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x8178270 Offset: 0x8178270 VA: 0x8178270
	|-Enumerable.Iterator<byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x8178478 Offset: 0x8178478 VA: 0x8178478
	|-Enumerable.Iterator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x8178684 Offset: 0x8178684 VA: 0x8178684
	|-Enumerable.Iterator<long>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x8178890 Offset: 0x8178890 VA: 0x8178890
	|-Enumerable.Iterator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x8178A58 Offset: 0x8178A58 VA: 0x8178A58
	|-Enumerable.Iterator<sbyte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x8178C60 Offset: 0x8178C60 VA: 0x8178C60
	|-Enumerable.Iterator<float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x8178E68 Offset: 0x8178E68 VA: 0x8178E68
	|-Enumerable.Iterator<uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x8179074 Offset: 0x8179074 VA: 0x8179074
	|-Enumerable.Iterator<ulong>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x81794D4 Offset: 0x81794D4 VA: 0x81794D4
	|-Enumerable.Iterator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8177488 Offset: 0x8177488 VA: 0x8177488
	|-Enumerable.Iterator<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8177698 Offset: 0x8177698 VA: 0x8177698
	|-Enumerable.Iterator<KeyValuePair<long, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81778A8 Offset: 0x81778A8 VA: 0x81778A8
	|-Enumerable.Iterator<KeyValuePair<object, bool>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8177AB8 Offset: 0x8177AB8 VA: 0x8177AB8
	|-Enumerable.Iterator<KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8177CC8 Offset: 0x8177CC8 VA: 0x8177CC8
	|-Enumerable.Iterator<KeyValuePair<uint, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8177ED4 Offset: 0x8177ED4 VA: 0x8177ED4
	|-Enumerable.Iterator<KeyValuePair<uint, uint>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81780E0 Offset: 0x81780E0 VA: 0x81780E0
	|-Enumerable.Iterator<bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81782EC Offset: 0x81782EC VA: 0x81782EC
	|-Enumerable.Iterator<byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81784F4 Offset: 0x81784F4 VA: 0x81784F4
	|-Enumerable.Iterator<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8178700 Offset: 0x8178700 VA: 0x8178700
	|-Enumerable.Iterator<long>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81788C8 Offset: 0x81788C8 VA: 0x81788C8
	|-Enumerable.Iterator<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8178AD4 Offset: 0x8178AD4 VA: 0x8178AD4
	|-Enumerable.Iterator<sbyte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8178CDC Offset: 0x8178CDC VA: 0x8178CDC
	|-Enumerable.Iterator<float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8178EE4 Offset: 0x8178EE4 VA: 0x8178EE4
	|-Enumerable.Iterator<uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81790F0 Offset: 0x81790F0 VA: 0x81790F0
	|-Enumerable.Iterator<ulong>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81795F4 Offset: 0x81795F4 VA: 0x81795F4
	|-Enumerable.Iterator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8177514 Offset: 0x8177514 VA: 0x8177514
	|-Enumerable.Iterator<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x8177724 Offset: 0x8177724 VA: 0x8177724
	|-Enumerable.Iterator<KeyValuePair<long, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x8177934 Offset: 0x8177934 VA: 0x8177934
	|-Enumerable.Iterator<KeyValuePair<object, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x8177B44 Offset: 0x8177B44 VA: 0x8177B44
	|-Enumerable.Iterator<KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x8177D54 Offset: 0x8177D54 VA: 0x8177D54
	|-Enumerable.Iterator<KeyValuePair<uint, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x8177F60 Offset: 0x8177F60 VA: 0x8177F60
	|-Enumerable.Iterator<KeyValuePair<uint, uint>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x817816C Offset: 0x817816C VA: 0x817816C
	|-Enumerable.Iterator<bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x8178378 Offset: 0x8178378 VA: 0x8178378
	|-Enumerable.Iterator<byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x8178580 Offset: 0x8178580 VA: 0x8178580
	|-Enumerable.Iterator<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x817878C Offset: 0x817878C VA: 0x817878C
	|-Enumerable.Iterator<long>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x8178954 Offset: 0x8178954 VA: 0x8178954
	|-Enumerable.Iterator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x8178B60 Offset: 0x8178B60 VA: 0x8178B60
	|-Enumerable.Iterator<sbyte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x8178D68 Offset: 0x8178D68 VA: 0x8178D68
	|-Enumerable.Iterator<float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x8178F70 Offset: 0x8178F70 VA: 0x8178F70
	|-Enumerable.Iterator<uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x817917C Offset: 0x817917C VA: 0x817917C
	|-Enumerable.Iterator<ulong>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x8179670 Offset: 0x8179670 VA: 0x8179670
	|-Enumerable.Iterator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/
}

// Dll : System.Core.dll
// Namespace: 
private class WhereEnumerableIterator<TSource> : Enumerable.Iterator<TSource> // TypeDefIndex: 43863
{

	// Fields
	private IEnumerable<TSource> source; // 0x0
	private Func<TSource, bool> predicate; // 0x0
	private IEnumerator<TSource> enumerator; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x876AD2C Offset: 0x876AD2C VA: 0x876AD2C
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x876B40C Offset: 0x876B40C VA: 0x876B40C
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x876BAD8 Offset: 0x876BAD8 VA: 0x876BAD8
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x876C1A0 Offset: 0x876C1A0 VA: 0x876C1A0
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x876C868 Offset: 0x876C868 VA: 0x876C868
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x876CF34 Offset: 0x876CF34 VA: 0x876CF34
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x876D5E8 Offset: 0x876D5E8 VA: 0x876D5E8
	|-Enumerable.WhereEnumerableIterator<bool>..ctor
	|
	|-RVA: 0x876DC9C Offset: 0x876DC9C VA: 0x876DC9C
	|-Enumerable.WhereEnumerableIterator<byte>..ctor
	|
	|-RVA: 0x876E350 Offset: 0x876E350 VA: 0x876E350
	|-Enumerable.WhereEnumerableIterator<int>..ctor
	|
	|-RVA: 0x876EA04 Offset: 0x876EA04 VA: 0x876EA04
	|-Enumerable.WhereEnumerableIterator<long>..ctor
	|
	|-RVA: 0x876F0B8 Offset: 0x876F0B8 VA: 0x876F0B8
	|-Enumerable.WhereEnumerableIterator<object>..ctor
	|
	|-RVA: 0x876F778 Offset: 0x876F778 VA: 0x876F778
	|-Enumerable.WhereEnumerableIterator<sbyte>..ctor
	|
	|-RVA: 0x876FE2C Offset: 0x876FE2C VA: 0x876FE2C
	|-Enumerable.WhereEnumerableIterator<float>..ctor
	|
	|-RVA: 0x87704EC Offset: 0x87704EC VA: 0x87704EC
	|-Enumerable.WhereEnumerableIterator<uint>..ctor
	|
	|-RVA: 0x8770BA0 Offset: 0x8770BA0 VA: 0x8770BA0
	|-Enumerable.WhereEnumerableIterator<ulong>..ctor
	|
	|-RVA: 0x8771254 Offset: 0x8771254 VA: 0x8771254
	|-Enumerable.WhereEnumerableIterator<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override Enumerable.Iterator<TSource> Clone() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x876AD98 Offset: 0x876AD98 VA: 0x876AD98
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>>.Clone
	|
	|-RVA: 0x876B478 Offset: 0x876B478 VA: 0x876B478
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<long, object>>.Clone
	|
	|-RVA: 0x876BB44 Offset: 0x876BB44 VA: 0x876BB44
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, bool>>.Clone
	|
	|-RVA: 0x876C20C Offset: 0x876C20C VA: 0x876C20C
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>.Clone
	|
	|-RVA: 0x876C8D4 Offset: 0x876C8D4 VA: 0x876C8D4
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<uint, object>>.Clone
	|
	|-RVA: 0x876CFA0 Offset: 0x876CFA0 VA: 0x876CFA0
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<uint, uint>>.Clone
	|
	|-RVA: 0x876D654 Offset: 0x876D654 VA: 0x876D654
	|-Enumerable.WhereEnumerableIterator<bool>.Clone
	|
	|-RVA: 0x876DD08 Offset: 0x876DD08 VA: 0x876DD08
	|-Enumerable.WhereEnumerableIterator<byte>.Clone
	|
	|-RVA: 0x876E3BC Offset: 0x876E3BC VA: 0x876E3BC
	|-Enumerable.WhereEnumerableIterator<int>.Clone
	|
	|-RVA: 0x876EA70 Offset: 0x876EA70 VA: 0x876EA70
	|-Enumerable.WhereEnumerableIterator<long>.Clone
	|
	|-RVA: 0x876F124 Offset: 0x876F124 VA: 0x876F124
	|-Enumerable.WhereEnumerableIterator<object>.Clone
	|
	|-RVA: 0x876F7E4 Offset: 0x876F7E4 VA: 0x876F7E4
	|-Enumerable.WhereEnumerableIterator<sbyte>.Clone
	|
	|-RVA: 0x876FE98 Offset: 0x876FE98 VA: 0x876FE98
	|-Enumerable.WhereEnumerableIterator<float>.Clone
	|
	|-RVA: 0x8770558 Offset: 0x8770558 VA: 0x8770558
	|-Enumerable.WhereEnumerableIterator<uint>.Clone
	|
	|-RVA: 0x8770C0C Offset: 0x8770C0C VA: 0x8770C0C
	|-Enumerable.WhereEnumerableIterator<ulong>.Clone
	|
	|-RVA: 0x8771378 Offset: 0x8771378 VA: 0x8771378
	|-Enumerable.WhereEnumerableIterator<__Il2CppFullySharedGenericType>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public override void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x876AE94 Offset: 0x876AE94 VA: 0x876AE94
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>>.Dispose
	|
	|-RVA: 0x876B574 Offset: 0x876B574 VA: 0x876B574
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<long, object>>.Dispose
	|
	|-RVA: 0x876BC40 Offset: 0x876BC40 VA: 0x876BC40
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, bool>>.Dispose
	|
	|-RVA: 0x876C308 Offset: 0x876C308 VA: 0x876C308
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0x876C9D0 Offset: 0x876C9D0 VA: 0x876C9D0
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<uint, object>>.Dispose
	|
	|-RVA: 0x876D09C Offset: 0x876D09C VA: 0x876D09C
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<uint, uint>>.Dispose
	|
	|-RVA: 0x876D750 Offset: 0x876D750 VA: 0x876D750
	|-Enumerable.WhereEnumerableIterator<bool>.Dispose
	|
	|-RVA: 0x876DE04 Offset: 0x876DE04 VA: 0x876DE04
	|-Enumerable.WhereEnumerableIterator<byte>.Dispose
	|
	|-RVA: 0x876E4B8 Offset: 0x876E4B8 VA: 0x876E4B8
	|-Enumerable.WhereEnumerableIterator<int>.Dispose
	|
	|-RVA: 0x876EB6C Offset: 0x876EB6C VA: 0x876EB6C
	|-Enumerable.WhereEnumerableIterator<long>.Dispose
	|
	|-RVA: 0x876F220 Offset: 0x876F220 VA: 0x876F220
	|-Enumerable.WhereEnumerableIterator<object>.Dispose
	|
	|-RVA: 0x876F8E0 Offset: 0x876F8E0 VA: 0x876F8E0
	|-Enumerable.WhereEnumerableIterator<sbyte>.Dispose
	|
	|-RVA: 0x876FF94 Offset: 0x876FF94 VA: 0x876FF94
	|-Enumerable.WhereEnumerableIterator<float>.Dispose
	|
	|-RVA: 0x8770654 Offset: 0x8770654 VA: 0x8770654
	|-Enumerable.WhereEnumerableIterator<uint>.Dispose
	|
	|-RVA: 0x8770D08 Offset: 0x8770D08 VA: 0x8770D08
	|-Enumerable.WhereEnumerableIterator<ulong>.Dispose
	|
	|-RVA: 0x87714BC Offset: 0x87714BC VA: 0x87714BC
	|-Enumerable.WhereEnumerableIterator<__Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public override bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x876AF8C Offset: 0x876AF8C VA: 0x876AF8C
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>>.MoveNext
	|
	|-RVA: 0x876B66C Offset: 0x876B66C VA: 0x876B66C
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<long, object>>.MoveNext
	|
	|-RVA: 0x876BD38 Offset: 0x876BD38 VA: 0x876BD38
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, bool>>.MoveNext
	|
	|-RVA: 0x876C400 Offset: 0x876C400 VA: 0x876C400
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x876CAC8 Offset: 0x876CAC8 VA: 0x876CAC8
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<uint, object>>.MoveNext
	|
	|-RVA: 0x876D194 Offset: 0x876D194 VA: 0x876D194
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<uint, uint>>.MoveNext
	|
	|-RVA: 0x876D848 Offset: 0x876D848 VA: 0x876D848
	|-Enumerable.WhereEnumerableIterator<bool>.MoveNext
	|
	|-RVA: 0x876DEFC Offset: 0x876DEFC VA: 0x876DEFC
	|-Enumerable.WhereEnumerableIterator<byte>.MoveNext
	|
	|-RVA: 0x876E5B0 Offset: 0x876E5B0 VA: 0x876E5B0
	|-Enumerable.WhereEnumerableIterator<int>.MoveNext
	|
	|-RVA: 0x876EC64 Offset: 0x876EC64 VA: 0x876EC64
	|-Enumerable.WhereEnumerableIterator<long>.MoveNext
	|
	|-RVA: 0x876F318 Offset: 0x876F318 VA: 0x876F318
	|-Enumerable.WhereEnumerableIterator<object>.MoveNext
	|
	|-RVA: 0x876F9D8 Offset: 0x876F9D8 VA: 0x876F9D8
	|-Enumerable.WhereEnumerableIterator<sbyte>.MoveNext
	|
	|-RVA: 0x877008C Offset: 0x877008C VA: 0x877008C
	|-Enumerable.WhereEnumerableIterator<float>.MoveNext
	|
	|-RVA: 0x877074C Offset: 0x877074C VA: 0x877074C
	|-Enumerable.WhereEnumerableIterator<uint>.MoveNext
	|
	|-RVA: 0x8770E00 Offset: 0x8770E00 VA: 0x8770E00
	|-Enumerable.WhereEnumerableIterator<ulong>.MoveNext
	|
	|-RVA: 0x87716D8 Offset: 0x87716D8 VA: 0x87716D8
	|-Enumerable.WhereEnumerableIterator<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x784EA8C Offset: 0x784EA8C VA: 0x784EA8C
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>>.Select<object>
	|
	|-RVA: 0x784EB68 Offset: 0x784EB68 VA: 0x784EB68
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>.Select<bool>
	|
	|-RVA: 0x784EC44 Offset: 0x784EC44 VA: 0x784EC44
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>.Select<object>
	|
	|-RVA: 0x784ED20 Offset: 0x784ED20 VA: 0x784ED20
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<uint, object>>.Select<object>
	|
	|-RVA: 0x784EDFC Offset: 0x784EDFC VA: 0x784EDFC
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<uint, uint>>.Select<uint>
	|
	|-RVA: 0x784EED8 Offset: 0x784EED8 VA: 0x784EED8
	|-Enumerable.WhereEnumerableIterator<byte>.Select<object>
	|
	|-RVA: 0x784EFB4 Offset: 0x784EFB4 VA: 0x784EFB4
	|-Enumerable.WhereEnumerableIterator<int>.Select<object>
	|
	|-RVA: 0x784F090 Offset: 0x784F090 VA: 0x784F090
	|-Enumerable.WhereEnumerableIterator<long>.Select<object>
	|
	|-RVA: 0x784F16C Offset: 0x784F16C VA: 0x784F16C
	|-Enumerable.WhereEnumerableIterator<object>.Select<byte>
	|
	|-RVA: 0x784F248 Offset: 0x784F248 VA: 0x784F248
	|-Enumerable.WhereEnumerableIterator<object>.Select<int>
	|
	|-RVA: 0x784F324 Offset: 0x784F324 VA: 0x784F324
	|-Enumerable.WhereEnumerableIterator<object>.Select<long>
	|
	|-RVA: 0x784F400 Offset: 0x784F400 VA: 0x784F400
	|-Enumerable.WhereEnumerableIterator<object>.Select<object>
	|
	|-RVA: 0x784F4DC Offset: 0x784F4DC VA: 0x784F4DC
	|-Enumerable.WhereEnumerableIterator<object>.Select<sbyte>
	|
	|-RVA: 0x784F5B8 Offset: 0x784F5B8 VA: 0x784F5B8
	|-Enumerable.WhereEnumerableIterator<object>.Select<float>
	|
	|-RVA: 0x784F694 Offset: 0x784F694 VA: 0x784F694
	|-Enumerable.WhereEnumerableIterator<object>.Select<uint>
	|
	|-RVA: 0x784F770 Offset: 0x784F770 VA: 0x784F770
	|-Enumerable.WhereEnumerableIterator<object>.Select<ulong>
	|
	|-RVA: 0x784F84C Offset: 0x784F84C VA: 0x784F84C
	|-Enumerable.WhereEnumerableIterator<float>.Select<float>
	|
	|-RVA: 0x784F928 Offset: 0x784F928 VA: 0x784F928
	|-Enumerable.WhereEnumerableIterator<uint>.Select<object>
	|
	|-RVA: 0x784FA04 Offset: 0x784FA04 VA: 0x784FA04
	|-Enumerable.WhereEnumerableIterator<uint>.Select<uint>
	|
	|-RVA: 0x784FAE0 Offset: 0x784FAE0 VA: 0x784FAE0
	|-Enumerable.WhereEnumerableIterator<__Il2CppFullySharedGenericType>.Select<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public override IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x876B2E0 Offset: 0x876B2E0 VA: 0x876B2E0
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>>.Where
	|
	|-RVA: 0x876B9AC Offset: 0x876B9AC VA: 0x876B9AC
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<long, object>>.Where
	|
	|-RVA: 0x876C074 Offset: 0x876C074 VA: 0x876C074
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, bool>>.Where
	|
	|-RVA: 0x876C73C Offset: 0x876C73C VA: 0x876C73C
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<object, object>>.Where
	|
	|-RVA: 0x876CE08 Offset: 0x876CE08 VA: 0x876CE08
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<uint, object>>.Where
	|
	|-RVA: 0x876D4BC Offset: 0x876D4BC VA: 0x876D4BC
	|-Enumerable.WhereEnumerableIterator<KeyValuePair<uint, uint>>.Where
	|
	|-RVA: 0x876DB70 Offset: 0x876DB70 VA: 0x876DB70
	|-Enumerable.WhereEnumerableIterator<bool>.Where
	|
	|-RVA: 0x876E224 Offset: 0x876E224 VA: 0x876E224
	|-Enumerable.WhereEnumerableIterator<byte>.Where
	|
	|-RVA: 0x876E8D8 Offset: 0x876E8D8 VA: 0x876E8D8
	|-Enumerable.WhereEnumerableIterator<int>.Where
	|
	|-RVA: 0x876EF8C Offset: 0x876EF8C VA: 0x876EF8C
	|-Enumerable.WhereEnumerableIterator<long>.Where
	|
	|-RVA: 0x876F64C Offset: 0x876F64C VA: 0x876F64C
	|-Enumerable.WhereEnumerableIterator<object>.Where
	|
	|-RVA: 0x876FD00 Offset: 0x876FD00 VA: 0x876FD00
	|-Enumerable.WhereEnumerableIterator<sbyte>.Where
	|
	|-RVA: 0x87703C0 Offset: 0x87703C0 VA: 0x87703C0
	|-Enumerable.WhereEnumerableIterator<float>.Where
	|
	|-RVA: 0x8770A74 Offset: 0x8770A74 VA: 0x8770A74
	|-Enumerable.WhereEnumerableIterator<uint>.Where
	|
	|-RVA: 0x8771128 Offset: 0x8771128 VA: 0x8771128
	|-Enumerable.WhereEnumerableIterator<ulong>.Where
	|
	|-RVA: 0x8771D3C Offset: 0x8771D3C VA: 0x8771D3C
	|-Enumerable.WhereEnumerableIterator<__Il2CppFullySharedGenericType>.Where
	*/
}

// Dll : System.Core.dll
// Namespace: 
private class WhereArrayIterator<TSource> : Enumerable.Iterator<TSource> // TypeDefIndex: 43864
{

	// Fields
	private TSource[] source; // 0x0
	private Func<TSource, bool> predicate; // 0x0
	private int index; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(TSource[] source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8768184 Offset: 0x8768184 VA: 0x8768184
	|-Enumerable.WhereArrayIterator<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x8768524 Offset: 0x8768524 VA: 0x8768524
	|-Enumerable.WhereArrayIterator<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x87688C0 Offset: 0x87688C0 VA: 0x87688C0
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x8768C5C Offset: 0x8768C5C VA: 0x8768C5C
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x8768FF8 Offset: 0x8768FF8 VA: 0x8768FF8
	|-Enumerable.WhereArrayIterator<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x8769394 Offset: 0x8769394 VA: 0x8769394
	|-Enumerable.WhereArrayIterator<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x8769708 Offset: 0x8769708 VA: 0x8769708
	|-Enumerable.WhereArrayIterator<long>..ctor
	|
	|-RVA: 0x8769A7C Offset: 0x8769A7C VA: 0x8769A7C
	|-Enumerable.WhereArrayIterator<object>..ctor
	|
	|-RVA: 0x8769DFC Offset: 0x8769DFC VA: 0x8769DFC
	|-Enumerable.WhereArrayIterator<uint>..ctor
	|
	|-RVA: 0x876A170 Offset: 0x876A170 VA: 0x876A170
	|-Enumerable.WhereArrayIterator<ulong>..ctor
	|
	|-RVA: 0x876A4E4 Offset: 0x876A4E4 VA: 0x876A4E4
	|-Enumerable.WhereArrayIterator<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override Enumerable.Iterator<TSource> Clone() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87681F0 Offset: 0x87681F0 VA: 0x87681F0
	|-Enumerable.WhereArrayIterator<KeyValuePair<HMGPJFPFGNN, object>>.Clone
	|
	|-RVA: 0x8768590 Offset: 0x8768590 VA: 0x8768590
	|-Enumerable.WhereArrayIterator<KeyValuePair<long, object>>.Clone
	|
	|-RVA: 0x876892C Offset: 0x876892C VA: 0x876892C
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, bool>>.Clone
	|
	|-RVA: 0x8768CC8 Offset: 0x8768CC8 VA: 0x8768CC8
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, object>>.Clone
	|
	|-RVA: 0x8769064 Offset: 0x8769064 VA: 0x8769064
	|-Enumerable.WhereArrayIterator<KeyValuePair<uint, object>>.Clone
	|
	|-RVA: 0x8769400 Offset: 0x8769400 VA: 0x8769400
	|-Enumerable.WhereArrayIterator<KeyValuePair<uint, uint>>.Clone
	|
	|-RVA: 0x8769774 Offset: 0x8769774 VA: 0x8769774
	|-Enumerable.WhereArrayIterator<long>.Clone
	|
	|-RVA: 0x8769AE8 Offset: 0x8769AE8 VA: 0x8769AE8
	|-Enumerable.WhereArrayIterator<object>.Clone
	|
	|-RVA: 0x8769E68 Offset: 0x8769E68 VA: 0x8769E68
	|-Enumerable.WhereArrayIterator<uint>.Clone
	|
	|-RVA: 0x876A1DC Offset: 0x876A1DC VA: 0x876A1DC
	|-Enumerable.WhereArrayIterator<ulong>.Clone
	|
	|-RVA: 0x876A608 Offset: 0x876A608 VA: 0x876A608
	|-Enumerable.WhereArrayIterator<__Il2CppFullySharedGenericType>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public override bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87682EC Offset: 0x87682EC VA: 0x87682EC
	|-Enumerable.WhereArrayIterator<KeyValuePair<HMGPJFPFGNN, object>>.MoveNext
	|
	|-RVA: 0x876868C Offset: 0x876868C VA: 0x876868C
	|-Enumerable.WhereArrayIterator<KeyValuePair<long, object>>.MoveNext
	|
	|-RVA: 0x8768A28 Offset: 0x8768A28 VA: 0x8768A28
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, bool>>.MoveNext
	|
	|-RVA: 0x8768DC4 Offset: 0x8768DC4 VA: 0x8768DC4
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x8769160 Offset: 0x8769160 VA: 0x8769160
	|-Enumerable.WhereArrayIterator<KeyValuePair<uint, object>>.MoveNext
	|
	|-RVA: 0x87694FC Offset: 0x87694FC VA: 0x87694FC
	|-Enumerable.WhereArrayIterator<KeyValuePair<uint, uint>>.MoveNext
	|
	|-RVA: 0x8769870 Offset: 0x8769870 VA: 0x8769870
	|-Enumerable.WhereArrayIterator<long>.MoveNext
	|
	|-RVA: 0x8769BE4 Offset: 0x8769BE4 VA: 0x8769BE4
	|-Enumerable.WhereArrayIterator<object>.MoveNext
	|
	|-RVA: 0x8769F64 Offset: 0x8769F64 VA: 0x8769F64
	|-Enumerable.WhereArrayIterator<uint>.MoveNext
	|
	|-RVA: 0x876A2D8 Offset: 0x876A2D8 VA: 0x876A2D8
	|-Enumerable.WhereArrayIterator<ulong>.MoveNext
	|
	|-RVA: 0x876A74C Offset: 0x876A74C VA: 0x876A74C
	|-Enumerable.WhereArrayIterator<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x784DB64 Offset: 0x784DB64 VA: 0x784DB64
	|-Enumerable.WhereArrayIterator<KeyValuePair<HMGPJFPFGNN, object>>.Select<object>
	|
	|-RVA: 0x784DC40 Offset: 0x784DC40 VA: 0x784DC40
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, object>>.Select<bool>
	|
	|-RVA: 0x784DD1C Offset: 0x784DD1C VA: 0x784DD1C
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, object>>.Select<object>
	|
	|-RVA: 0x784DDF8 Offset: 0x784DDF8 VA: 0x784DDF8
	|-Enumerable.WhereArrayIterator<KeyValuePair<uint, object>>.Select<object>
	|
	|-RVA: 0x784DED4 Offset: 0x784DED4 VA: 0x784DED4
	|-Enumerable.WhereArrayIterator<KeyValuePair<uint, uint>>.Select<uint>
	|
	|-RVA: 0x784DFB0 Offset: 0x784DFB0 VA: 0x784DFB0
	|-Enumerable.WhereArrayIterator<long>.Select<object>
	|
	|-RVA: 0x784E08C Offset: 0x784E08C VA: 0x784E08C
	|-Enumerable.WhereArrayIterator<object>.Select<byte>
	|
	|-RVA: 0x784E168 Offset: 0x784E168 VA: 0x784E168
	|-Enumerable.WhereArrayIterator<object>.Select<int>
	|
	|-RVA: 0x784E244 Offset: 0x784E244 VA: 0x784E244
	|-Enumerable.WhereArrayIterator<object>.Select<long>
	|
	|-RVA: 0x784E320 Offset: 0x784E320 VA: 0x784E320
	|-Enumerable.WhereArrayIterator<object>.Select<object>
	|
	|-RVA: 0x784E3FC Offset: 0x784E3FC VA: 0x784E3FC
	|-Enumerable.WhereArrayIterator<object>.Select<sbyte>
	|
	|-RVA: 0x784E4D8 Offset: 0x784E4D8 VA: 0x784E4D8
	|-Enumerable.WhereArrayIterator<object>.Select<float>
	|
	|-RVA: 0x784E5B4 Offset: 0x784E5B4 VA: 0x784E5B4
	|-Enumerable.WhereArrayIterator<object>.Select<uint>
	|
	|-RVA: 0x784E690 Offset: 0x784E690 VA: 0x784E690
	|-Enumerable.WhereArrayIterator<object>.Select<ulong>
	|
	|-RVA: 0x784E76C Offset: 0x784E76C VA: 0x784E76C
	|-Enumerable.WhereArrayIterator<uint>.Select<object>
	|
	|-RVA: 0x784E848 Offset: 0x784E848 VA: 0x784E848
	|-Enumerable.WhereArrayIterator<uint>.Select<uint>
	|
	|-RVA: 0x784E924 Offset: 0x784E924 VA: 0x784E924
	|-Enumerable.WhereArrayIterator<__Il2CppFullySharedGenericType>.Select<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public override IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87683F8 Offset: 0x87683F8 VA: 0x87683F8
	|-Enumerable.WhereArrayIterator<KeyValuePair<HMGPJFPFGNN, object>>.Where
	|
	|-RVA: 0x8768794 Offset: 0x8768794 VA: 0x8768794
	|-Enumerable.WhereArrayIterator<KeyValuePair<long, object>>.Where
	|
	|-RVA: 0x8768B30 Offset: 0x8768B30 VA: 0x8768B30
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, bool>>.Where
	|
	|-RVA: 0x8768ECC Offset: 0x8768ECC VA: 0x8768ECC
	|-Enumerable.WhereArrayIterator<KeyValuePair<object, object>>.Where
	|
	|-RVA: 0x8769268 Offset: 0x8769268 VA: 0x8769268
	|-Enumerable.WhereArrayIterator<KeyValuePair<uint, object>>.Where
	|
	|-RVA: 0x87695DC Offset: 0x87695DC VA: 0x87695DC
	|-Enumerable.WhereArrayIterator<KeyValuePair<uint, uint>>.Where
	|
	|-RVA: 0x8769950 Offset: 0x8769950 VA: 0x8769950
	|-Enumerable.WhereArrayIterator<long>.Where
	|
	|-RVA: 0x8769CD0 Offset: 0x8769CD0 VA: 0x8769CD0
	|-Enumerable.WhereArrayIterator<object>.Where
	|
	|-RVA: 0x876A044 Offset: 0x876A044 VA: 0x876A044
	|-Enumerable.WhereArrayIterator<uint>.Where
	|
	|-RVA: 0x876A3B8 Offset: 0x876A3B8 VA: 0x876A3B8
	|-Enumerable.WhereArrayIterator<ulong>.Where
	|
	|-RVA: 0x876AB84 Offset: 0x876AB84 VA: 0x876AB84
	|-Enumerable.WhereArrayIterator<__Il2CppFullySharedGenericType>.Where
	*/
}

// Dll : System.Core.dll
// Namespace: 
private class WhereListIterator<TSource> : Enumerable.Iterator<TSource> // TypeDefIndex: 43865
{

	// Fields
	private List<TSource> source; // 0x0
	private Func<TSource, bool> predicate; // 0x0
	private List.Enumerator<TSource> enumerator; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(List<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8771EE4 Offset: 0x8771EE4 VA: 0x8771EE4
	|-Enumerable.WhereListIterator<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x8772304 Offset: 0x8772304 VA: 0x8772304
	|-Enumerable.WhereListIterator<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x877270C Offset: 0x877270C VA: 0x877270C
	|-Enumerable.WhereListIterator<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x8772B10 Offset: 0x8772B10 VA: 0x8772B10
	|-Enumerable.WhereListIterator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x8772F14 Offset: 0x8772F14 VA: 0x8772F14
	|-Enumerable.WhereListIterator<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x877331C Offset: 0x877331C VA: 0x877331C
	|-Enumerable.WhereListIterator<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x8773708 Offset: 0x8773708 VA: 0x8773708
	|-Enumerable.WhereListIterator<long>..ctor
	|
	|-RVA: 0x8773AF4 Offset: 0x8773AF4 VA: 0x8773AF4
	|-Enumerable.WhereListIterator<object>..ctor
	|
	|-RVA: 0x8773EEC Offset: 0x8773EEC VA: 0x8773EEC
	|-Enumerable.WhereListIterator<uint>..ctor
	|
	|-RVA: 0x87742D8 Offset: 0x87742D8 VA: 0x87742D8
	|-Enumerable.WhereListIterator<ulong>..ctor
	|
	|-RVA: 0x87746C4 Offset: 0x87746C4 VA: 0x87746C4
	|-Enumerable.WhereListIterator<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override Enumerable.Iterator<TSource> Clone() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8771F50 Offset: 0x8771F50 VA: 0x8771F50
	|-Enumerable.WhereListIterator<KeyValuePair<HMGPJFPFGNN, object>>.Clone
	|
	|-RVA: 0x8772370 Offset: 0x8772370 VA: 0x8772370
	|-Enumerable.WhereListIterator<KeyValuePair<long, object>>.Clone
	|
	|-RVA: 0x8772778 Offset: 0x8772778 VA: 0x8772778
	|-Enumerable.WhereListIterator<KeyValuePair<object, bool>>.Clone
	|
	|-RVA: 0x8772B7C Offset: 0x8772B7C VA: 0x8772B7C
	|-Enumerable.WhereListIterator<KeyValuePair<object, object>>.Clone
	|
	|-RVA: 0x8772F80 Offset: 0x8772F80 VA: 0x8772F80
	|-Enumerable.WhereListIterator<KeyValuePair<uint, object>>.Clone
	|
	|-RVA: 0x8773388 Offset: 0x8773388 VA: 0x8773388
	|-Enumerable.WhereListIterator<KeyValuePair<uint, uint>>.Clone
	|
	|-RVA: 0x8773774 Offset: 0x8773774 VA: 0x8773774
	|-Enumerable.WhereListIterator<long>.Clone
	|
	|-RVA: 0x8773B60 Offset: 0x8773B60 VA: 0x8773B60
	|-Enumerable.WhereListIterator<object>.Clone
	|
	|-RVA: 0x8773F58 Offset: 0x8773F58 VA: 0x8773F58
	|-Enumerable.WhereListIterator<uint>.Clone
	|
	|-RVA: 0x8774344 Offset: 0x8774344 VA: 0x8774344
	|-Enumerable.WhereListIterator<ulong>.Clone
	|
	|-RVA: 0x87747E8 Offset: 0x87747E8 VA: 0x87747E8
	|-Enumerable.WhereListIterator<__Il2CppFullySharedGenericType>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public override bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x877204C Offset: 0x877204C VA: 0x877204C
	|-Enumerable.WhereListIterator<KeyValuePair<HMGPJFPFGNN, object>>.MoveNext
	|
	|-RVA: 0x877246C Offset: 0x877246C VA: 0x877246C
	|-Enumerable.WhereListIterator<KeyValuePair<long, object>>.MoveNext
	|
	|-RVA: 0x8772874 Offset: 0x8772874 VA: 0x8772874
	|-Enumerable.WhereListIterator<KeyValuePair<object, bool>>.MoveNext
	|
	|-RVA: 0x8772C78 Offset: 0x8772C78 VA: 0x8772C78
	|-Enumerable.WhereListIterator<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x877307C Offset: 0x877307C VA: 0x877307C
	|-Enumerable.WhereListIterator<KeyValuePair<uint, object>>.MoveNext
	|
	|-RVA: 0x8773484 Offset: 0x8773484 VA: 0x8773484
	|-Enumerable.WhereListIterator<KeyValuePair<uint, uint>>.MoveNext
	|
	|-RVA: 0x8773870 Offset: 0x8773870 VA: 0x8773870
	|-Enumerable.WhereListIterator<long>.MoveNext
	|
	|-RVA: 0x8773C5C Offset: 0x8773C5C VA: 0x8773C5C
	|-Enumerable.WhereListIterator<object>.MoveNext
	|
	|-RVA: 0x8774054 Offset: 0x8774054 VA: 0x8774054
	|-Enumerable.WhereListIterator<uint>.MoveNext
	|
	|-RVA: 0x8774440 Offset: 0x8774440 VA: 0x8774440
	|-Enumerable.WhereListIterator<ulong>.MoveNext
	|
	|-RVA: 0x877492C Offset: 0x877492C VA: 0x877492C
	|-Enumerable.WhereListIterator<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x784FC48 Offset: 0x784FC48 VA: 0x784FC48
	|-Enumerable.WhereListIterator<KeyValuePair<HMGPJFPFGNN, object>>.Select<object>
	|
	|-RVA: 0x784FD24 Offset: 0x784FD24 VA: 0x784FD24
	|-Enumerable.WhereListIterator<KeyValuePair<object, object>>.Select<bool>
	|
	|-RVA: 0x784FE00 Offset: 0x784FE00 VA: 0x784FE00
	|-Enumerable.WhereListIterator<KeyValuePair<object, object>>.Select<object>
	|
	|-RVA: 0x784FEDC Offset: 0x784FEDC VA: 0x784FEDC
	|-Enumerable.WhereListIterator<KeyValuePair<uint, object>>.Select<object>
	|
	|-RVA: 0x784FFB8 Offset: 0x784FFB8 VA: 0x784FFB8
	|-Enumerable.WhereListIterator<KeyValuePair<uint, uint>>.Select<uint>
	|
	|-RVA: 0x7850094 Offset: 0x7850094 VA: 0x7850094
	|-Enumerable.WhereListIterator<long>.Select<object>
	|
	|-RVA: 0x7850170 Offset: 0x7850170 VA: 0x7850170
	|-Enumerable.WhereListIterator<object>.Select<byte>
	|
	|-RVA: 0x785024C Offset: 0x785024C VA: 0x785024C
	|-Enumerable.WhereListIterator<object>.Select<int>
	|
	|-RVA: 0x7850328 Offset: 0x7850328 VA: 0x7850328
	|-Enumerable.WhereListIterator<object>.Select<long>
	|
	|-RVA: 0x7850404 Offset: 0x7850404 VA: 0x7850404
	|-Enumerable.WhereListIterator<object>.Select<object>
	|
	|-RVA: 0x78504E0 Offset: 0x78504E0 VA: 0x78504E0
	|-Enumerable.WhereListIterator<object>.Select<sbyte>
	|
	|-RVA: 0x78505BC Offset: 0x78505BC VA: 0x78505BC
	|-Enumerable.WhereListIterator<object>.Select<float>
	|
	|-RVA: 0x7850698 Offset: 0x7850698 VA: 0x7850698
	|-Enumerable.WhereListIterator<object>.Select<uint>
	|
	|-RVA: 0x7850774 Offset: 0x7850774 VA: 0x7850774
	|-Enumerable.WhereListIterator<object>.Select<ulong>
	|
	|-RVA: 0x7850850 Offset: 0x7850850 VA: 0x7850850
	|-Enumerable.WhereListIterator<uint>.Select<object>
	|
	|-RVA: 0x785092C Offset: 0x785092C VA: 0x785092C
	|-Enumerable.WhereListIterator<uint>.Select<uint>
	|
	|-RVA: 0x7850A08 Offset: 0x7850A08 VA: 0x7850A08
	|-Enumerable.WhereListIterator<__Il2CppFullySharedGenericType>.Select<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public override IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87721D8 Offset: 0x87721D8 VA: 0x87721D8
	|-Enumerable.WhereListIterator<KeyValuePair<HMGPJFPFGNN, object>>.Where
	|
	|-RVA: 0x87725E0 Offset: 0x87725E0 VA: 0x87725E0
	|-Enumerable.WhereListIterator<KeyValuePair<long, object>>.Where
	|
	|-RVA: 0x87729E4 Offset: 0x87729E4 VA: 0x87729E4
	|-Enumerable.WhereListIterator<KeyValuePair<object, bool>>.Where
	|
	|-RVA: 0x8772DE8 Offset: 0x8772DE8 VA: 0x8772DE8
	|-Enumerable.WhereListIterator<KeyValuePair<object, object>>.Where
	|
	|-RVA: 0x87731F0 Offset: 0x87731F0 VA: 0x87731F0
	|-Enumerable.WhereListIterator<KeyValuePair<uint, object>>.Where
	|
	|-RVA: 0x87735DC Offset: 0x87735DC VA: 0x87735DC
	|-Enumerable.WhereListIterator<KeyValuePair<uint, uint>>.Where
	|
	|-RVA: 0x87739C8 Offset: 0x87739C8 VA: 0x87739C8
	|-Enumerable.WhereListIterator<long>.Where
	|
	|-RVA: 0x8773DC0 Offset: 0x8773DC0 VA: 0x8773DC0
	|-Enumerable.WhereListIterator<object>.Where
	|
	|-RVA: 0x87741AC Offset: 0x87741AC VA: 0x87741AC
	|-Enumerable.WhereListIterator<uint>.Where
	|
	|-RVA: 0x8774598 Offset: 0x8774598 VA: 0x8774598
	|-Enumerable.WhereListIterator<ulong>.Where
	|
	|-RVA: 0x8774E50 Offset: 0x8774E50 VA: 0x8774E50
	|-Enumerable.WhereListIterator<__Il2CppFullySharedGenericType>.Where
	*/
}

// Dll : System.Core.dll
// Namespace: 
private class WhereSelectEnumerableIterator<TSource, TResult> : Enumerable.Iterator<TResult> // TypeDefIndex: 43866
{

	// Fields
	private IEnumerable<TSource> source; // 0x0
	private Func<TSource, bool> predicate; // 0x0
	private Func<TSource, TResult> selector; // 0x0
	private IEnumerator<TSource> enumerator; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87855D0 Offset: 0x87855D0 VA: 0x87855D0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, byte>..ctor
	|
	|-RVA: 0x8785CF4 Offset: 0x8785CF4 VA: 0x8785CF4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, int>..ctor
	|
	|-RVA: 0x8786418 Offset: 0x8786418 VA: 0x8786418
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, long>..ctor
	|
	|-RVA: 0x8786B3C Offset: 0x8786B3C VA: 0x8786B3C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, object>..ctor
	|
	|-RVA: 0x878726C Offset: 0x878726C VA: 0x878726C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, sbyte>..ctor
	|
	|-RVA: 0x8787990 Offset: 0x8787990 VA: 0x8787990
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, float>..ctor
	|
	|-RVA: 0x87880B4 Offset: 0x87880B4 VA: 0x87880B4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, uint>..ctor
	|
	|-RVA: 0x87887D8 Offset: 0x87887D8 VA: 0x87887D8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, ulong>..ctor
	|
	|-RVA: 0x8788EFC Offset: 0x8788EFC VA: 0x8788EFC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, bool>..ctor
	|
	|-RVA: 0x87895E0 Offset: 0x87895E0 VA: 0x87895E0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, byte>..ctor
	|
	|-RVA: 0x8789CC4 Offset: 0x8789CC4 VA: 0x8789CC4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, int>..ctor
	|
	|-RVA: 0x878A3A8 Offset: 0x878A3A8 VA: 0x878A3A8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, long>..ctor
	|
	|-RVA: 0x878AA8C Offset: 0x878AA8C VA: 0x878AA8C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x878B17C Offset: 0x878B17C VA: 0x878B17C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, sbyte>..ctor
	|
	|-RVA: 0x878B860 Offset: 0x878B860 VA: 0x878B860
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, float>..ctor
	|
	|-RVA: 0x878BF44 Offset: 0x878BF44 VA: 0x878BF44
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, uint>..ctor
	|
	|-RVA: 0x878C628 Offset: 0x878C628 VA: 0x878C628
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, ulong>..ctor
	|
	|-RVA: 0x878CD0C Offset: 0x878CD0C VA: 0x878CD0C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, byte>..ctor
	|
	|-RVA: 0x878D3F0 Offset: 0x878D3F0 VA: 0x878D3F0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, int>..ctor
	|
	|-RVA: 0x878DAD4 Offset: 0x878DAD4 VA: 0x878DAD4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, long>..ctor
	|
	|-RVA: 0x878E1B8 Offset: 0x878E1B8 VA: 0x878E1B8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, object>..ctor
	|
	|-RVA: 0x878E8A8 Offset: 0x878E8A8 VA: 0x878E8A8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, sbyte>..ctor
	|
	|-RVA: 0x878EF8C Offset: 0x878EF8C VA: 0x878EF8C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, float>..ctor
	|
	|-RVA: 0x878F670 Offset: 0x878F670 VA: 0x878F670
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, uint>..ctor
	|
	|-RVA: 0x878FD54 Offset: 0x878FD54 VA: 0x878FD54
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, ulong>..ctor
	|
	|-RVA: 0x8790438 Offset: 0x8790438 VA: 0x8790438
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, uint>, object>..ctor
	|
	|-RVA: 0x8790B34 Offset: 0x8790B34 VA: 0x8790B34
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, uint>, uint>..ctor
	|
	|-RVA: 0x8791224 Offset: 0x8791224 VA: 0x8791224
	|-Enumerable.WhereSelectEnumerableIterator<byte, byte>..ctor
	|
	|-RVA: 0x8791914 Offset: 0x8791914 VA: 0x8791914
	|-Enumerable.WhereSelectEnumerableIterator<byte, int>..ctor
	|
	|-RVA: 0x8792004 Offset: 0x8792004 VA: 0x8792004
	|-Enumerable.WhereSelectEnumerableIterator<byte, long>..ctor
	|
	|-RVA: 0x87926F4 Offset: 0x87926F4 VA: 0x87926F4
	|-Enumerable.WhereSelectEnumerableIterator<byte, object>..ctor
	|
	|-RVA: 0x8792DF0 Offset: 0x8792DF0 VA: 0x8792DF0
	|-Enumerable.WhereSelectEnumerableIterator<byte, sbyte>..ctor
	|
	|-RVA: 0x87934E0 Offset: 0x87934E0 VA: 0x87934E0
	|-Enumerable.WhereSelectEnumerableIterator<byte, float>..ctor
	|
	|-RVA: 0x8793BD0 Offset: 0x8793BD0 VA: 0x8793BD0
	|-Enumerable.WhereSelectEnumerableIterator<byte, uint>..ctor
	|
	|-RVA: 0x87942C0 Offset: 0x87942C0 VA: 0x87942C0
	|-Enumerable.WhereSelectEnumerableIterator<byte, ulong>..ctor
	|
	|-RVA: 0x87949B0 Offset: 0x87949B0 VA: 0x87949B0
	|-Enumerable.WhereSelectEnumerableIterator<int, byte>..ctor
	|
	|-RVA: 0x87950A0 Offset: 0x87950A0 VA: 0x87950A0
	|-Enumerable.WhereSelectEnumerableIterator<int, int>..ctor
	|
	|-RVA: 0x879574C Offset: 0x879574C VA: 0x879574C
	|-Enumerable.WhereSelectEnumerableIterator<int, long>..ctor
	|
	|-RVA: 0x8795DF8 Offset: 0x8795DF8 VA: 0x8795DF8
	|-Enumerable.WhereSelectEnumerableIterator<int, object>..ctor
	|
	|-RVA: 0x87964B0 Offset: 0x87964B0 VA: 0x87964B0
	|-Enumerable.WhereSelectEnumerableIterator<int, sbyte>..ctor
	|
	|-RVA: 0x8796B5C Offset: 0x8796B5C VA: 0x8796B5C
	|-Enumerable.WhereSelectEnumerableIterator<int, float>..ctor
	|
	|-RVA: 0x8797208 Offset: 0x8797208 VA: 0x8797208
	|-Enumerable.WhereSelectEnumerableIterator<int, uint>..ctor
	|
	|-RVA: 0x87978B4 Offset: 0x87978B4 VA: 0x87978B4
	|-Enumerable.WhereSelectEnumerableIterator<int, ulong>..ctor
	|
	|-RVA: 0x8797F60 Offset: 0x8797F60 VA: 0x8797F60
	|-Enumerable.WhereSelectEnumerableIterator<long, byte>..ctor
	|
	|-RVA: 0x879860C Offset: 0x879860C VA: 0x879860C
	|-Enumerable.WhereSelectEnumerableIterator<long, int>..ctor
	|
	|-RVA: 0x8798CB8 Offset: 0x8798CB8 VA: 0x8798CB8
	|-Enumerable.WhereSelectEnumerableIterator<long, long>..ctor
	|
	|-RVA: 0x8799364 Offset: 0x8799364 VA: 0x8799364
	|-Enumerable.WhereSelectEnumerableIterator<long, object>..ctor
	|
	|-RVA: 0x8799A1C Offset: 0x8799A1C VA: 0x8799A1C
	|-Enumerable.WhereSelectEnumerableIterator<long, sbyte>..ctor
	|
	|-RVA: 0x879A0C8 Offset: 0x879A0C8 VA: 0x879A0C8
	|-Enumerable.WhereSelectEnumerableIterator<long, float>..ctor
	|
	|-RVA: 0x879A774 Offset: 0x879A774 VA: 0x879A774
	|-Enumerable.WhereSelectEnumerableIterator<long, uint>..ctor
	|
	|-RVA: 0x879AE20 Offset: 0x879AE20 VA: 0x879AE20
	|-Enumerable.WhereSelectEnumerableIterator<long, ulong>..ctor
	|
	|-RVA: 0x879B4CC Offset: 0x879B4CC VA: 0x879B4CC
	|-Enumerable.WhereSelectEnumerableIterator<object, byte>..ctor
	|
	|-RVA: 0x879BB78 Offset: 0x879BB78 VA: 0x879BB78
	|-Enumerable.WhereSelectEnumerableIterator<object, int>..ctor
	|
	|-RVA: 0x879C224 Offset: 0x879C224 VA: 0x879C224
	|-Enumerable.WhereSelectEnumerableIterator<object, long>..ctor
	|
	|-RVA: 0x879C8D0 Offset: 0x879C8D0 VA: 0x879C8D0
	|-Enumerable.WhereSelectEnumerableIterator<object, object>..ctor
	|
	|-RVA: 0x879CF88 Offset: 0x879CF88 VA: 0x879CF88
	|-Enumerable.WhereSelectEnumerableIterator<object, sbyte>..ctor
	|
	|-RVA: 0x879D634 Offset: 0x879D634 VA: 0x879D634
	|-Enumerable.WhereSelectEnumerableIterator<object, float>..ctor
	|
	|-RVA: 0x879DCE0 Offset: 0x879DCE0 VA: 0x879DCE0
	|-Enumerable.WhereSelectEnumerableIterator<object, uint>..ctor
	|
	|-RVA: 0x879E38C Offset: 0x879E38C VA: 0x879E38C
	|-Enumerable.WhereSelectEnumerableIterator<object, ulong>..ctor
	|
	|-RVA: 0x879EA38 Offset: 0x879EA38 VA: 0x879EA38
	|-Enumerable.WhereSelectEnumerableIterator<float, float>..ctor
	|
	|-RVA: 0x879F0F0 Offset: 0x879F0F0 VA: 0x879F0F0
	|-Enumerable.WhereSelectEnumerableIterator<uint, byte>..ctor
	|
	|-RVA: 0x879F79C Offset: 0x879F79C VA: 0x879F79C
	|-Enumerable.WhereSelectEnumerableIterator<uint, int>..ctor
	|
	|-RVA: 0x879FE48 Offset: 0x879FE48 VA: 0x879FE48
	|-Enumerable.WhereSelectEnumerableIterator<uint, long>..ctor
	|
	|-RVA: 0x87A04F4 Offset: 0x87A04F4 VA: 0x87A04F4
	|-Enumerable.WhereSelectEnumerableIterator<uint, object>..ctor
	|
	|-RVA: 0x87A0BAC Offset: 0x87A0BAC VA: 0x87A0BAC
	|-Enumerable.WhereSelectEnumerableIterator<uint, sbyte>..ctor
	|
	|-RVA: 0x87A1258 Offset: 0x87A1258 VA: 0x87A1258
	|-Enumerable.WhereSelectEnumerableIterator<uint, float>..ctor
	|
	|-RVA: 0x87A1904 Offset: 0x87A1904 VA: 0x87A1904
	|-Enumerable.WhereSelectEnumerableIterator<uint, uint>..ctor
	|
	|-RVA: 0x87A1FB0 Offset: 0x87A1FB0 VA: 0x87A1FB0
	|-Enumerable.WhereSelectEnumerableIterator<uint, ulong>..ctor
	|
	|-RVA: 0x87A265C Offset: 0x87A265C VA: 0x87A265C
	|-Enumerable.WhereSelectEnumerableIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override Enumerable.Iterator<TResult> Clone() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8785650 Offset: 0x8785650 VA: 0x8785650
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, byte>.Clone
	|
	|-RVA: 0x8785D74 Offset: 0x8785D74 VA: 0x8785D74
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, int>.Clone
	|
	|-RVA: 0x8786498 Offset: 0x8786498 VA: 0x8786498
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, long>.Clone
	|
	|-RVA: 0x8786BBC Offset: 0x8786BBC VA: 0x8786BBC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Clone
	|
	|-RVA: 0x87872EC Offset: 0x87872EC VA: 0x87872EC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, sbyte>.Clone
	|
	|-RVA: 0x8787A10 Offset: 0x8787A10 VA: 0x8787A10
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, float>.Clone
	|
	|-RVA: 0x8788134 Offset: 0x8788134 VA: 0x8788134
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, uint>.Clone
	|
	|-RVA: 0x8788858 Offset: 0x8788858 VA: 0x8788858
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, ulong>.Clone
	|
	|-RVA: 0x8788F7C Offset: 0x8788F7C VA: 0x8788F7C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, bool>.Clone
	|
	|-RVA: 0x8789660 Offset: 0x8789660 VA: 0x8789660
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, byte>.Clone
	|
	|-RVA: 0x8789D44 Offset: 0x8789D44 VA: 0x8789D44
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, int>.Clone
	|
	|-RVA: 0x878A428 Offset: 0x878A428 VA: 0x878A428
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, long>.Clone
	|
	|-RVA: 0x878AB0C Offset: 0x878AB0C VA: 0x878AB0C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Clone
	|
	|-RVA: 0x878B1FC Offset: 0x878B1FC VA: 0x878B1FC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, sbyte>.Clone
	|
	|-RVA: 0x878B8E0 Offset: 0x878B8E0 VA: 0x878B8E0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, float>.Clone
	|
	|-RVA: 0x878BFC4 Offset: 0x878BFC4 VA: 0x878BFC4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, uint>.Clone
	|
	|-RVA: 0x878C6A8 Offset: 0x878C6A8 VA: 0x878C6A8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, ulong>.Clone
	|
	|-RVA: 0x878CD8C Offset: 0x878CD8C VA: 0x878CD8C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, byte>.Clone
	|
	|-RVA: 0x878D470 Offset: 0x878D470 VA: 0x878D470
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, int>.Clone
	|
	|-RVA: 0x878DB54 Offset: 0x878DB54 VA: 0x878DB54
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, long>.Clone
	|
	|-RVA: 0x878E238 Offset: 0x878E238 VA: 0x878E238
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, object>.Clone
	|
	|-RVA: 0x878E928 Offset: 0x878E928 VA: 0x878E928
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, sbyte>.Clone
	|
	|-RVA: 0x878F00C Offset: 0x878F00C VA: 0x878F00C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, float>.Clone
	|
	|-RVA: 0x878F6F0 Offset: 0x878F6F0 VA: 0x878F6F0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, uint>.Clone
	|
	|-RVA: 0x878FDD4 Offset: 0x878FDD4 VA: 0x878FDD4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, ulong>.Clone
	|
	|-RVA: 0x87904B8 Offset: 0x87904B8 VA: 0x87904B8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, uint>, object>.Clone
	|
	|-RVA: 0x8790BB4 Offset: 0x8790BB4 VA: 0x8790BB4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, uint>, uint>.Clone
	|
	|-RVA: 0x87912A4 Offset: 0x87912A4 VA: 0x87912A4
	|-Enumerable.WhereSelectEnumerableIterator<byte, byte>.Clone
	|
	|-RVA: 0x8791994 Offset: 0x8791994 VA: 0x8791994
	|-Enumerable.WhereSelectEnumerableIterator<byte, int>.Clone
	|
	|-RVA: 0x8792084 Offset: 0x8792084 VA: 0x8792084
	|-Enumerable.WhereSelectEnumerableIterator<byte, long>.Clone
	|
	|-RVA: 0x8792774 Offset: 0x8792774 VA: 0x8792774
	|-Enumerable.WhereSelectEnumerableIterator<byte, object>.Clone
	|
	|-RVA: 0x8792E70 Offset: 0x8792E70 VA: 0x8792E70
	|-Enumerable.WhereSelectEnumerableIterator<byte, sbyte>.Clone
	|
	|-RVA: 0x8793560 Offset: 0x8793560 VA: 0x8793560
	|-Enumerable.WhereSelectEnumerableIterator<byte, float>.Clone
	|
	|-RVA: 0x8793C50 Offset: 0x8793C50 VA: 0x8793C50
	|-Enumerable.WhereSelectEnumerableIterator<byte, uint>.Clone
	|
	|-RVA: 0x8794340 Offset: 0x8794340 VA: 0x8794340
	|-Enumerable.WhereSelectEnumerableIterator<byte, ulong>.Clone
	|
	|-RVA: 0x8794A30 Offset: 0x8794A30 VA: 0x8794A30
	|-Enumerable.WhereSelectEnumerableIterator<int, byte>.Clone
	|
	|-RVA: 0x8795120 Offset: 0x8795120 VA: 0x8795120
	|-Enumerable.WhereSelectEnumerableIterator<int, int>.Clone
	|
	|-RVA: 0x87957CC Offset: 0x87957CC VA: 0x87957CC
	|-Enumerable.WhereSelectEnumerableIterator<int, long>.Clone
	|
	|-RVA: 0x8795E78 Offset: 0x8795E78 VA: 0x8795E78
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Clone
	|
	|-RVA: 0x8796530 Offset: 0x8796530 VA: 0x8796530
	|-Enumerable.WhereSelectEnumerableIterator<int, sbyte>.Clone
	|
	|-RVA: 0x8796BDC Offset: 0x8796BDC VA: 0x8796BDC
	|-Enumerable.WhereSelectEnumerableIterator<int, float>.Clone
	|
	|-RVA: 0x8797288 Offset: 0x8797288 VA: 0x8797288
	|-Enumerable.WhereSelectEnumerableIterator<int, uint>.Clone
	|
	|-RVA: 0x8797934 Offset: 0x8797934 VA: 0x8797934
	|-Enumerable.WhereSelectEnumerableIterator<int, ulong>.Clone
	|
	|-RVA: 0x8797FE0 Offset: 0x8797FE0 VA: 0x8797FE0
	|-Enumerable.WhereSelectEnumerableIterator<long, byte>.Clone
	|
	|-RVA: 0x879868C Offset: 0x879868C VA: 0x879868C
	|-Enumerable.WhereSelectEnumerableIterator<long, int>.Clone
	|
	|-RVA: 0x8798D38 Offset: 0x8798D38 VA: 0x8798D38
	|-Enumerable.WhereSelectEnumerableIterator<long, long>.Clone
	|
	|-RVA: 0x87993E4 Offset: 0x87993E4 VA: 0x87993E4
	|-Enumerable.WhereSelectEnumerableIterator<long, object>.Clone
	|
	|-RVA: 0x8799A9C Offset: 0x8799A9C VA: 0x8799A9C
	|-Enumerable.WhereSelectEnumerableIterator<long, sbyte>.Clone
	|
	|-RVA: 0x879A148 Offset: 0x879A148 VA: 0x879A148
	|-Enumerable.WhereSelectEnumerableIterator<long, float>.Clone
	|
	|-RVA: 0x879A7F4 Offset: 0x879A7F4 VA: 0x879A7F4
	|-Enumerable.WhereSelectEnumerableIterator<long, uint>.Clone
	|
	|-RVA: 0x879AEA0 Offset: 0x879AEA0 VA: 0x879AEA0
	|-Enumerable.WhereSelectEnumerableIterator<long, ulong>.Clone
	|
	|-RVA: 0x879B54C Offset: 0x879B54C VA: 0x879B54C
	|-Enumerable.WhereSelectEnumerableIterator<object, byte>.Clone
	|
	|-RVA: 0x879BBF8 Offset: 0x879BBF8 VA: 0x879BBF8
	|-Enumerable.WhereSelectEnumerableIterator<object, int>.Clone
	|
	|-RVA: 0x879C2A4 Offset: 0x879C2A4 VA: 0x879C2A4
	|-Enumerable.WhereSelectEnumerableIterator<object, long>.Clone
	|
	|-RVA: 0x879C950 Offset: 0x879C950 VA: 0x879C950
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Clone
	|
	|-RVA: 0x879D008 Offset: 0x879D008 VA: 0x879D008
	|-Enumerable.WhereSelectEnumerableIterator<object, sbyte>.Clone
	|
	|-RVA: 0x879D6B4 Offset: 0x879D6B4 VA: 0x879D6B4
	|-Enumerable.WhereSelectEnumerableIterator<object, float>.Clone
	|
	|-RVA: 0x879DD60 Offset: 0x879DD60 VA: 0x879DD60
	|-Enumerable.WhereSelectEnumerableIterator<object, uint>.Clone
	|
	|-RVA: 0x879E40C Offset: 0x879E40C VA: 0x879E40C
	|-Enumerable.WhereSelectEnumerableIterator<object, ulong>.Clone
	|
	|-RVA: 0x879EAB8 Offset: 0x879EAB8 VA: 0x879EAB8
	|-Enumerable.WhereSelectEnumerableIterator<float, float>.Clone
	|
	|-RVA: 0x879F170 Offset: 0x879F170 VA: 0x879F170
	|-Enumerable.WhereSelectEnumerableIterator<uint, byte>.Clone
	|
	|-RVA: 0x879F81C Offset: 0x879F81C VA: 0x879F81C
	|-Enumerable.WhereSelectEnumerableIterator<uint, int>.Clone
	|
	|-RVA: 0x879FEC8 Offset: 0x879FEC8 VA: 0x879FEC8
	|-Enumerable.WhereSelectEnumerableIterator<uint, long>.Clone
	|
	|-RVA: 0x87A0574 Offset: 0x87A0574 VA: 0x87A0574
	|-Enumerable.WhereSelectEnumerableIterator<uint, object>.Clone
	|
	|-RVA: 0x87A0C2C Offset: 0x87A0C2C VA: 0x87A0C2C
	|-Enumerable.WhereSelectEnumerableIterator<uint, sbyte>.Clone
	|
	|-RVA: 0x87A12D8 Offset: 0x87A12D8 VA: 0x87A12D8
	|-Enumerable.WhereSelectEnumerableIterator<uint, float>.Clone
	|
	|-RVA: 0x87A1984 Offset: 0x87A1984 VA: 0x87A1984
	|-Enumerable.WhereSelectEnumerableIterator<uint, uint>.Clone
	|
	|-RVA: 0x87A2030 Offset: 0x87A2030 VA: 0x87A2030
	|-Enumerable.WhereSelectEnumerableIterator<uint, ulong>.Clone
	|
	|-RVA: 0x87A27D4 Offset: 0x87A27D4 VA: 0x87A27D4
	|-Enumerable.WhereSelectEnumerableIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public override void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8785768 Offset: 0x8785768 VA: 0x8785768
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, byte>.Dispose
	|
	|-RVA: 0x8785E8C Offset: 0x8785E8C VA: 0x8785E8C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, int>.Dispose
	|
	|-RVA: 0x87865B0 Offset: 0x87865B0 VA: 0x87865B0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, long>.Dispose
	|
	|-RVA: 0x8786CD4 Offset: 0x8786CD4 VA: 0x8786CD4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Dispose
	|
	|-RVA: 0x8787404 Offset: 0x8787404 VA: 0x8787404
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, sbyte>.Dispose
	|
	|-RVA: 0x8787B28 Offset: 0x8787B28 VA: 0x8787B28
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, float>.Dispose
	|
	|-RVA: 0x878824C Offset: 0x878824C VA: 0x878824C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, uint>.Dispose
	|
	|-RVA: 0x8788970 Offset: 0x8788970 VA: 0x8788970
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, ulong>.Dispose
	|
	|-RVA: 0x8789094 Offset: 0x8789094 VA: 0x8789094
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, bool>.Dispose
	|
	|-RVA: 0x8789778 Offset: 0x8789778 VA: 0x8789778
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, byte>.Dispose
	|
	|-RVA: 0x8789E5C Offset: 0x8789E5C VA: 0x8789E5C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, int>.Dispose
	|
	|-RVA: 0x878A540 Offset: 0x878A540 VA: 0x878A540
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, long>.Dispose
	|
	|-RVA: 0x878AC24 Offset: 0x878AC24 VA: 0x878AC24
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Dispose
	|
	|-RVA: 0x878B314 Offset: 0x878B314 VA: 0x878B314
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, sbyte>.Dispose
	|
	|-RVA: 0x878B9F8 Offset: 0x878B9F8 VA: 0x878B9F8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, float>.Dispose
	|
	|-RVA: 0x878C0DC Offset: 0x878C0DC VA: 0x878C0DC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, uint>.Dispose
	|
	|-RVA: 0x878C7C0 Offset: 0x878C7C0 VA: 0x878C7C0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, ulong>.Dispose
	|
	|-RVA: 0x878CEA4 Offset: 0x878CEA4 VA: 0x878CEA4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, byte>.Dispose
	|
	|-RVA: 0x878D588 Offset: 0x878D588 VA: 0x878D588
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, int>.Dispose
	|
	|-RVA: 0x878DC6C Offset: 0x878DC6C VA: 0x878DC6C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, long>.Dispose
	|
	|-RVA: 0x878E350 Offset: 0x878E350 VA: 0x878E350
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, object>.Dispose
	|
	|-RVA: 0x878EA40 Offset: 0x878EA40 VA: 0x878EA40
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, sbyte>.Dispose
	|
	|-RVA: 0x878F124 Offset: 0x878F124 VA: 0x878F124
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, float>.Dispose
	|
	|-RVA: 0x878F808 Offset: 0x878F808 VA: 0x878F808
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, uint>.Dispose
	|
	|-RVA: 0x878FEEC Offset: 0x878FEEC VA: 0x878FEEC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, ulong>.Dispose
	|
	|-RVA: 0x87905D0 Offset: 0x87905D0 VA: 0x87905D0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, uint>, object>.Dispose
	|
	|-RVA: 0x8790CCC Offset: 0x8790CCC VA: 0x8790CCC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, uint>, uint>.Dispose
	|
	|-RVA: 0x87913BC Offset: 0x87913BC VA: 0x87913BC
	|-Enumerable.WhereSelectEnumerableIterator<byte, byte>.Dispose
	|
	|-RVA: 0x8791AAC Offset: 0x8791AAC VA: 0x8791AAC
	|-Enumerable.WhereSelectEnumerableIterator<byte, int>.Dispose
	|
	|-RVA: 0x879219C Offset: 0x879219C VA: 0x879219C
	|-Enumerable.WhereSelectEnumerableIterator<byte, long>.Dispose
	|
	|-RVA: 0x879288C Offset: 0x879288C VA: 0x879288C
	|-Enumerable.WhereSelectEnumerableIterator<byte, object>.Dispose
	|
	|-RVA: 0x8792F88 Offset: 0x8792F88 VA: 0x8792F88
	|-Enumerable.WhereSelectEnumerableIterator<byte, sbyte>.Dispose
	|
	|-RVA: 0x8793678 Offset: 0x8793678 VA: 0x8793678
	|-Enumerable.WhereSelectEnumerableIterator<byte, float>.Dispose
	|
	|-RVA: 0x8793D68 Offset: 0x8793D68 VA: 0x8793D68
	|-Enumerable.WhereSelectEnumerableIterator<byte, uint>.Dispose
	|
	|-RVA: 0x8794458 Offset: 0x8794458 VA: 0x8794458
	|-Enumerable.WhereSelectEnumerableIterator<byte, ulong>.Dispose
	|
	|-RVA: 0x8794B48 Offset: 0x8794B48 VA: 0x8794B48
	|-Enumerable.WhereSelectEnumerableIterator<int, byte>.Dispose
	|
	|-RVA: 0x8795238 Offset: 0x8795238 VA: 0x8795238
	|-Enumerable.WhereSelectEnumerableIterator<int, int>.Dispose
	|
	|-RVA: 0x87958E4 Offset: 0x87958E4 VA: 0x87958E4
	|-Enumerable.WhereSelectEnumerableIterator<int, long>.Dispose
	|
	|-RVA: 0x8795F90 Offset: 0x8795F90 VA: 0x8795F90
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Dispose
	|
	|-RVA: 0x8796648 Offset: 0x8796648 VA: 0x8796648
	|-Enumerable.WhereSelectEnumerableIterator<int, sbyte>.Dispose
	|
	|-RVA: 0x8796CF4 Offset: 0x8796CF4 VA: 0x8796CF4
	|-Enumerable.WhereSelectEnumerableIterator<int, float>.Dispose
	|
	|-RVA: 0x87973A0 Offset: 0x87973A0 VA: 0x87973A0
	|-Enumerable.WhereSelectEnumerableIterator<int, uint>.Dispose
	|
	|-RVA: 0x8797A4C Offset: 0x8797A4C VA: 0x8797A4C
	|-Enumerable.WhereSelectEnumerableIterator<int, ulong>.Dispose
	|
	|-RVA: 0x87980F8 Offset: 0x87980F8 VA: 0x87980F8
	|-Enumerable.WhereSelectEnumerableIterator<long, byte>.Dispose
	|
	|-RVA: 0x87987A4 Offset: 0x87987A4 VA: 0x87987A4
	|-Enumerable.WhereSelectEnumerableIterator<long, int>.Dispose
	|
	|-RVA: 0x8798E50 Offset: 0x8798E50 VA: 0x8798E50
	|-Enumerable.WhereSelectEnumerableIterator<long, long>.Dispose
	|
	|-RVA: 0x87994FC Offset: 0x87994FC VA: 0x87994FC
	|-Enumerable.WhereSelectEnumerableIterator<long, object>.Dispose
	|
	|-RVA: 0x8799BB4 Offset: 0x8799BB4 VA: 0x8799BB4
	|-Enumerable.WhereSelectEnumerableIterator<long, sbyte>.Dispose
	|
	|-RVA: 0x879A260 Offset: 0x879A260 VA: 0x879A260
	|-Enumerable.WhereSelectEnumerableIterator<long, float>.Dispose
	|
	|-RVA: 0x879A90C Offset: 0x879A90C VA: 0x879A90C
	|-Enumerable.WhereSelectEnumerableIterator<long, uint>.Dispose
	|
	|-RVA: 0x879AFB8 Offset: 0x879AFB8 VA: 0x879AFB8
	|-Enumerable.WhereSelectEnumerableIterator<long, ulong>.Dispose
	|
	|-RVA: 0x879B664 Offset: 0x879B664 VA: 0x879B664
	|-Enumerable.WhereSelectEnumerableIterator<object, byte>.Dispose
	|
	|-RVA: 0x879BD10 Offset: 0x879BD10 VA: 0x879BD10
	|-Enumerable.WhereSelectEnumerableIterator<object, int>.Dispose
	|
	|-RVA: 0x879C3BC Offset: 0x879C3BC VA: 0x879C3BC
	|-Enumerable.WhereSelectEnumerableIterator<object, long>.Dispose
	|
	|-RVA: 0x879CA68 Offset: 0x879CA68 VA: 0x879CA68
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Dispose
	|
	|-RVA: 0x879D120 Offset: 0x879D120 VA: 0x879D120
	|-Enumerable.WhereSelectEnumerableIterator<object, sbyte>.Dispose
	|
	|-RVA: 0x879D7CC Offset: 0x879D7CC VA: 0x879D7CC
	|-Enumerable.WhereSelectEnumerableIterator<object, float>.Dispose
	|
	|-RVA: 0x879DE78 Offset: 0x879DE78 VA: 0x879DE78
	|-Enumerable.WhereSelectEnumerableIterator<object, uint>.Dispose
	|
	|-RVA: 0x879E524 Offset: 0x879E524 VA: 0x879E524
	|-Enumerable.WhereSelectEnumerableIterator<object, ulong>.Dispose
	|
	|-RVA: 0x879EBD0 Offset: 0x879EBD0 VA: 0x879EBD0
	|-Enumerable.WhereSelectEnumerableIterator<float, float>.Dispose
	|
	|-RVA: 0x879F288 Offset: 0x879F288 VA: 0x879F288
	|-Enumerable.WhereSelectEnumerableIterator<uint, byte>.Dispose
	|
	|-RVA: 0x879F934 Offset: 0x879F934 VA: 0x879F934
	|-Enumerable.WhereSelectEnumerableIterator<uint, int>.Dispose
	|
	|-RVA: 0x879FFE0 Offset: 0x879FFE0 VA: 0x879FFE0
	|-Enumerable.WhereSelectEnumerableIterator<uint, long>.Dispose
	|
	|-RVA: 0x87A068C Offset: 0x87A068C VA: 0x87A068C
	|-Enumerable.WhereSelectEnumerableIterator<uint, object>.Dispose
	|
	|-RVA: 0x87A0D44 Offset: 0x87A0D44 VA: 0x87A0D44
	|-Enumerable.WhereSelectEnumerableIterator<uint, sbyte>.Dispose
	|
	|-RVA: 0x87A13F0 Offset: 0x87A13F0 VA: 0x87A13F0
	|-Enumerable.WhereSelectEnumerableIterator<uint, float>.Dispose
	|
	|-RVA: 0x87A1A9C Offset: 0x87A1A9C VA: 0x87A1A9C
	|-Enumerable.WhereSelectEnumerableIterator<uint, uint>.Dispose
	|
	|-RVA: 0x87A2148 Offset: 0x87A2148 VA: 0x87A2148
	|-Enumerable.WhereSelectEnumerableIterator<uint, ulong>.Dispose
	|
	|-RVA: 0x87A2958 Offset: 0x87A2958 VA: 0x87A2958
	|-Enumerable.WhereSelectEnumerableIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public override bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8785860 Offset: 0x8785860 VA: 0x8785860
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, byte>.MoveNext
	|
	|-RVA: 0x8785F84 Offset: 0x8785F84 VA: 0x8785F84
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, int>.MoveNext
	|
	|-RVA: 0x87866A8 Offset: 0x87866A8 VA: 0x87866A8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, long>.MoveNext
	|
	|-RVA: 0x8786DCC Offset: 0x8786DCC VA: 0x8786DCC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.MoveNext
	|
	|-RVA: 0x87874FC Offset: 0x87874FC VA: 0x87874FC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, sbyte>.MoveNext
	|
	|-RVA: 0x8787C20 Offset: 0x8787C20 VA: 0x8787C20
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, float>.MoveNext
	|
	|-RVA: 0x8788344 Offset: 0x8788344 VA: 0x8788344
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, uint>.MoveNext
	|
	|-RVA: 0x8788A68 Offset: 0x8788A68 VA: 0x8788A68
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, ulong>.MoveNext
	|
	|-RVA: 0x878918C Offset: 0x878918C VA: 0x878918C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, bool>.MoveNext
	|
	|-RVA: 0x8789870 Offset: 0x8789870 VA: 0x8789870
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, byte>.MoveNext
	|
	|-RVA: 0x8789F54 Offset: 0x8789F54 VA: 0x8789F54
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, int>.MoveNext
	|
	|-RVA: 0x878A638 Offset: 0x878A638 VA: 0x878A638
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, long>.MoveNext
	|
	|-RVA: 0x878AD1C Offset: 0x878AD1C VA: 0x878AD1C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.MoveNext
	|
	|-RVA: 0x878B40C Offset: 0x878B40C VA: 0x878B40C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, sbyte>.MoveNext
	|
	|-RVA: 0x878BAF0 Offset: 0x878BAF0 VA: 0x878BAF0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, float>.MoveNext
	|
	|-RVA: 0x878C1D4 Offset: 0x878C1D4 VA: 0x878C1D4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, uint>.MoveNext
	|
	|-RVA: 0x878C8B8 Offset: 0x878C8B8 VA: 0x878C8B8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, ulong>.MoveNext
	|
	|-RVA: 0x878CF9C Offset: 0x878CF9C VA: 0x878CF9C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, byte>.MoveNext
	|
	|-RVA: 0x878D680 Offset: 0x878D680 VA: 0x878D680
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, int>.MoveNext
	|
	|-RVA: 0x878DD64 Offset: 0x878DD64 VA: 0x878DD64
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, long>.MoveNext
	|
	|-RVA: 0x878E448 Offset: 0x878E448 VA: 0x878E448
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, object>.MoveNext
	|
	|-RVA: 0x878EB38 Offset: 0x878EB38 VA: 0x878EB38
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, sbyte>.MoveNext
	|
	|-RVA: 0x878F21C Offset: 0x878F21C VA: 0x878F21C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, float>.MoveNext
	|
	|-RVA: 0x878F900 Offset: 0x878F900 VA: 0x878F900
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, uint>.MoveNext
	|
	|-RVA: 0x878FFE4 Offset: 0x878FFE4 VA: 0x878FFE4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, ulong>.MoveNext
	|
	|-RVA: 0x87906C8 Offset: 0x87906C8 VA: 0x87906C8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, uint>, object>.MoveNext
	|
	|-RVA: 0x8790DC4 Offset: 0x8790DC4 VA: 0x8790DC4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, uint>, uint>.MoveNext
	|
	|-RVA: 0x87914B4 Offset: 0x87914B4 VA: 0x87914B4
	|-Enumerable.WhereSelectEnumerableIterator<byte, byte>.MoveNext
	|
	|-RVA: 0x8791BA4 Offset: 0x8791BA4 VA: 0x8791BA4
	|-Enumerable.WhereSelectEnumerableIterator<byte, int>.MoveNext
	|
	|-RVA: 0x8792294 Offset: 0x8792294 VA: 0x8792294
	|-Enumerable.WhereSelectEnumerableIterator<byte, long>.MoveNext
	|
	|-RVA: 0x8792984 Offset: 0x8792984 VA: 0x8792984
	|-Enumerable.WhereSelectEnumerableIterator<byte, object>.MoveNext
	|
	|-RVA: 0x8793080 Offset: 0x8793080 VA: 0x8793080
	|-Enumerable.WhereSelectEnumerableIterator<byte, sbyte>.MoveNext
	|
	|-RVA: 0x8793770 Offset: 0x8793770 VA: 0x8793770
	|-Enumerable.WhereSelectEnumerableIterator<byte, float>.MoveNext
	|
	|-RVA: 0x8793E60 Offset: 0x8793E60 VA: 0x8793E60
	|-Enumerable.WhereSelectEnumerableIterator<byte, uint>.MoveNext
	|
	|-RVA: 0x8794550 Offset: 0x8794550 VA: 0x8794550
	|-Enumerable.WhereSelectEnumerableIterator<byte, ulong>.MoveNext
	|
	|-RVA: 0x8794C40 Offset: 0x8794C40 VA: 0x8794C40
	|-Enumerable.WhereSelectEnumerableIterator<int, byte>.MoveNext
	|
	|-RVA: 0x8795330 Offset: 0x8795330 VA: 0x8795330
	|-Enumerable.WhereSelectEnumerableIterator<int, int>.MoveNext
	|
	|-RVA: 0x87959DC Offset: 0x87959DC VA: 0x87959DC
	|-Enumerable.WhereSelectEnumerableIterator<int, long>.MoveNext
	|
	|-RVA: 0x8796088 Offset: 0x8796088 VA: 0x8796088
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.MoveNext
	|
	|-RVA: 0x8796740 Offset: 0x8796740 VA: 0x8796740
	|-Enumerable.WhereSelectEnumerableIterator<int, sbyte>.MoveNext
	|
	|-RVA: 0x8796DEC Offset: 0x8796DEC VA: 0x8796DEC
	|-Enumerable.WhereSelectEnumerableIterator<int, float>.MoveNext
	|
	|-RVA: 0x8797498 Offset: 0x8797498 VA: 0x8797498
	|-Enumerable.WhereSelectEnumerableIterator<int, uint>.MoveNext
	|
	|-RVA: 0x8797B44 Offset: 0x8797B44 VA: 0x8797B44
	|-Enumerable.WhereSelectEnumerableIterator<int, ulong>.MoveNext
	|
	|-RVA: 0x87981F0 Offset: 0x87981F0 VA: 0x87981F0
	|-Enumerable.WhereSelectEnumerableIterator<long, byte>.MoveNext
	|
	|-RVA: 0x879889C Offset: 0x879889C VA: 0x879889C
	|-Enumerable.WhereSelectEnumerableIterator<long, int>.MoveNext
	|
	|-RVA: 0x8798F48 Offset: 0x8798F48 VA: 0x8798F48
	|-Enumerable.WhereSelectEnumerableIterator<long, long>.MoveNext
	|
	|-RVA: 0x87995F4 Offset: 0x87995F4 VA: 0x87995F4
	|-Enumerable.WhereSelectEnumerableIterator<long, object>.MoveNext
	|
	|-RVA: 0x8799CAC Offset: 0x8799CAC VA: 0x8799CAC
	|-Enumerable.WhereSelectEnumerableIterator<long, sbyte>.MoveNext
	|
	|-RVA: 0x879A358 Offset: 0x879A358 VA: 0x879A358
	|-Enumerable.WhereSelectEnumerableIterator<long, float>.MoveNext
	|
	|-RVA: 0x879AA04 Offset: 0x879AA04 VA: 0x879AA04
	|-Enumerable.WhereSelectEnumerableIterator<long, uint>.MoveNext
	|
	|-RVA: 0x879B0B0 Offset: 0x879B0B0 VA: 0x879B0B0
	|-Enumerable.WhereSelectEnumerableIterator<long, ulong>.MoveNext
	|
	|-RVA: 0x879B75C Offset: 0x879B75C VA: 0x879B75C
	|-Enumerable.WhereSelectEnumerableIterator<object, byte>.MoveNext
	|
	|-RVA: 0x879BE08 Offset: 0x879BE08 VA: 0x879BE08
	|-Enumerable.WhereSelectEnumerableIterator<object, int>.MoveNext
	|
	|-RVA: 0x879C4B4 Offset: 0x879C4B4 VA: 0x879C4B4
	|-Enumerable.WhereSelectEnumerableIterator<object, long>.MoveNext
	|
	|-RVA: 0x879CB60 Offset: 0x879CB60 VA: 0x879CB60
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.MoveNext
	|
	|-RVA: 0x879D218 Offset: 0x879D218 VA: 0x879D218
	|-Enumerable.WhereSelectEnumerableIterator<object, sbyte>.MoveNext
	|
	|-RVA: 0x879D8C4 Offset: 0x879D8C4 VA: 0x879D8C4
	|-Enumerable.WhereSelectEnumerableIterator<object, float>.MoveNext
	|
	|-RVA: 0x879DF70 Offset: 0x879DF70 VA: 0x879DF70
	|-Enumerable.WhereSelectEnumerableIterator<object, uint>.MoveNext
	|
	|-RVA: 0x879E61C Offset: 0x879E61C VA: 0x879E61C
	|-Enumerable.WhereSelectEnumerableIterator<object, ulong>.MoveNext
	|
	|-RVA: 0x879ECC8 Offset: 0x879ECC8 VA: 0x879ECC8
	|-Enumerable.WhereSelectEnumerableIterator<float, float>.MoveNext
	|
	|-RVA: 0x879F380 Offset: 0x879F380 VA: 0x879F380
	|-Enumerable.WhereSelectEnumerableIterator<uint, byte>.MoveNext
	|
	|-RVA: 0x879FA2C Offset: 0x879FA2C VA: 0x879FA2C
	|-Enumerable.WhereSelectEnumerableIterator<uint, int>.MoveNext
	|
	|-RVA: 0x87A00D8 Offset: 0x87A00D8 VA: 0x87A00D8
	|-Enumerable.WhereSelectEnumerableIterator<uint, long>.MoveNext
	|
	|-RVA: 0x87A0784 Offset: 0x87A0784 VA: 0x87A0784
	|-Enumerable.WhereSelectEnumerableIterator<uint, object>.MoveNext
	|
	|-RVA: 0x87A0E3C Offset: 0x87A0E3C VA: 0x87A0E3C
	|-Enumerable.WhereSelectEnumerableIterator<uint, sbyte>.MoveNext
	|
	|-RVA: 0x87A14E8 Offset: 0x87A14E8 VA: 0x87A14E8
	|-Enumerable.WhereSelectEnumerableIterator<uint, float>.MoveNext
	|
	|-RVA: 0x87A1B94 Offset: 0x87A1B94 VA: 0x87A1B94
	|-Enumerable.WhereSelectEnumerableIterator<uint, uint>.MoveNext
	|
	|-RVA: 0x87A2240 Offset: 0x87A2240 VA: 0x87A2240
	|-Enumerable.WhereSelectEnumerableIterator<uint, ulong>.MoveNext
	|
	|-RVA: 0x87A2B74 Offset: 0x87A2B74 VA: 0x87A2B74
	|-Enumerable.WhereSelectEnumerableIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7855D0C Offset: 0x7855D0C VA: 0x7855D0C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<byte>
	|
	|-RVA: 0x7855E1C Offset: 0x7855E1C VA: 0x7855E1C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<int>
	|
	|-RVA: 0x7855F2C Offset: 0x7855F2C VA: 0x7855F2C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<long>
	|
	|-RVA: 0x785603C Offset: 0x785603C VA: 0x785603C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<object>
	|
	|-RVA: 0x785614C Offset: 0x785614C VA: 0x785614C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<sbyte>
	|
	|-RVA: 0x785625C Offset: 0x785625C VA: 0x785625C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<float>
	|
	|-RVA: 0x785636C Offset: 0x785636C VA: 0x785636C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<uint>
	|
	|-RVA: 0x785647C Offset: 0x785647C VA: 0x785647C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<ulong>
	|
	|-RVA: 0x785658C Offset: 0x785658C VA: 0x785658C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<byte>
	|
	|-RVA: 0x785669C Offset: 0x785669C VA: 0x785669C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<int>
	|
	|-RVA: 0x78567AC Offset: 0x78567AC VA: 0x78567AC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<long>
	|
	|-RVA: 0x78568BC Offset: 0x78568BC VA: 0x78568BC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<object>
	|
	|-RVA: 0x78569CC Offset: 0x78569CC VA: 0x78569CC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<sbyte>
	|
	|-RVA: 0x7856ADC Offset: 0x7856ADC VA: 0x7856ADC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<float>
	|
	|-RVA: 0x7856BEC Offset: 0x7856BEC VA: 0x7856BEC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<uint>
	|
	|-RVA: 0x7856CFC Offset: 0x7856CFC VA: 0x7856CFC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Select<ulong>
	|
	|-RVA: 0x7856E0C Offset: 0x7856E0C VA: 0x7856E0C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, object>.Select<byte>
	|
	|-RVA: 0x7856F1C Offset: 0x7856F1C VA: 0x7856F1C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, object>.Select<int>
	|
	|-RVA: 0x785702C Offset: 0x785702C VA: 0x785702C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, object>.Select<long>
	|
	|-RVA: 0x785713C Offset: 0x785713C VA: 0x785713C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, object>.Select<object>
	|
	|-RVA: 0x785724C Offset: 0x785724C VA: 0x785724C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, object>.Select<sbyte>
	|
	|-RVA: 0x785735C Offset: 0x785735C VA: 0x785735C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, object>.Select<float>
	|
	|-RVA: 0x785746C Offset: 0x785746C VA: 0x785746C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, object>.Select<uint>
	|
	|-RVA: 0x785757C Offset: 0x785757C VA: 0x785757C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, object>.Select<ulong>
	|
	|-RVA: 0x785768C Offset: 0x785768C VA: 0x785768C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, uint>, uint>.Select<object>
	|
	|-RVA: 0x785779C Offset: 0x785779C VA: 0x785779C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, uint>, uint>.Select<uint>
	|
	|-RVA: 0x78578AC Offset: 0x78578AC VA: 0x78578AC
	|-Enumerable.WhereSelectEnumerableIterator<byte, object>.Select<byte>
	|
	|-RVA: 0x78579BC Offset: 0x78579BC VA: 0x78579BC
	|-Enumerable.WhereSelectEnumerableIterator<byte, object>.Select<int>
	|
	|-RVA: 0x7857ACC Offset: 0x7857ACC VA: 0x7857ACC
	|-Enumerable.WhereSelectEnumerableIterator<byte, object>.Select<long>
	|
	|-RVA: 0x7857BDC Offset: 0x7857BDC VA: 0x7857BDC
	|-Enumerable.WhereSelectEnumerableIterator<byte, object>.Select<object>
	|
	|-RVA: 0x7857CEC Offset: 0x7857CEC VA: 0x7857CEC
	|-Enumerable.WhereSelectEnumerableIterator<byte, object>.Select<sbyte>
	|
	|-RVA: 0x7857DFC Offset: 0x7857DFC VA: 0x7857DFC
	|-Enumerable.WhereSelectEnumerableIterator<byte, object>.Select<float>
	|
	|-RVA: 0x7857F0C Offset: 0x7857F0C VA: 0x7857F0C
	|-Enumerable.WhereSelectEnumerableIterator<byte, object>.Select<uint>
	|
	|-RVA: 0x785801C Offset: 0x785801C VA: 0x785801C
	|-Enumerable.WhereSelectEnumerableIterator<byte, object>.Select<ulong>
	|
	|-RVA: 0x785812C Offset: 0x785812C VA: 0x785812C
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<byte>
	|
	|-RVA: 0x785823C Offset: 0x785823C VA: 0x785823C
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<int>
	|
	|-RVA: 0x785834C Offset: 0x785834C VA: 0x785834C
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<long>
	|
	|-RVA: 0x785845C Offset: 0x785845C VA: 0x785845C
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<object>
	|
	|-RVA: 0x785856C Offset: 0x785856C VA: 0x785856C
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<sbyte>
	|
	|-RVA: 0x785867C Offset: 0x785867C VA: 0x785867C
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<float>
	|
	|-RVA: 0x785878C Offset: 0x785878C VA: 0x785878C
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<uint>
	|
	|-RVA: 0x785889C Offset: 0x785889C VA: 0x785889C
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Select<ulong>
	|
	|-RVA: 0x78589AC Offset: 0x78589AC VA: 0x78589AC
	|-Enumerable.WhereSelectEnumerableIterator<long, object>.Select<byte>
	|
	|-RVA: 0x7858ABC Offset: 0x7858ABC VA: 0x7858ABC
	|-Enumerable.WhereSelectEnumerableIterator<long, object>.Select<int>
	|
	|-RVA: 0x7858BCC Offset: 0x7858BCC VA: 0x7858BCC
	|-Enumerable.WhereSelectEnumerableIterator<long, object>.Select<long>
	|
	|-RVA: 0x7858CDC Offset: 0x7858CDC VA: 0x7858CDC
	|-Enumerable.WhereSelectEnumerableIterator<long, object>.Select<object>
	|
	|-RVA: 0x7858DEC Offset: 0x7858DEC VA: 0x7858DEC
	|-Enumerable.WhereSelectEnumerableIterator<long, object>.Select<sbyte>
	|
	|-RVA: 0x7858EFC Offset: 0x7858EFC VA: 0x7858EFC
	|-Enumerable.WhereSelectEnumerableIterator<long, object>.Select<float>
	|
	|-RVA: 0x785900C Offset: 0x785900C VA: 0x785900C
	|-Enumerable.WhereSelectEnumerableIterator<long, object>.Select<uint>
	|
	|-RVA: 0x785911C Offset: 0x785911C VA: 0x785911C
	|-Enumerable.WhereSelectEnumerableIterator<long, object>.Select<ulong>
	|
	|-RVA: 0x785922C Offset: 0x785922C VA: 0x785922C
	|-Enumerable.WhereSelectEnumerableIterator<object, byte>.Select<object>
	|
	|-RVA: 0x785933C Offset: 0x785933C VA: 0x785933C
	|-Enumerable.WhereSelectEnumerableIterator<object, int>.Select<object>
	|
	|-RVA: 0x785944C Offset: 0x785944C VA: 0x785944C
	|-Enumerable.WhereSelectEnumerableIterator<object, long>.Select<object>
	|
	|-RVA: 0x785955C Offset: 0x785955C VA: 0x785955C
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<byte>
	|
	|-RVA: 0x785966C Offset: 0x785966C VA: 0x785966C
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<int>
	|
	|-RVA: 0x785977C Offset: 0x785977C VA: 0x785977C
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<long>
	|
	|-RVA: 0x785988C Offset: 0x785988C VA: 0x785988C
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<object>
	|
	|-RVA: 0x785999C Offset: 0x785999C VA: 0x785999C
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<sbyte>
	|
	|-RVA: 0x7859AAC Offset: 0x7859AAC VA: 0x7859AAC
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<float>
	|
	|-RVA: 0x7859BBC Offset: 0x7859BBC VA: 0x7859BBC
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<uint>
	|
	|-RVA: 0x7859CCC Offset: 0x7859CCC VA: 0x7859CCC
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Select<ulong>
	|
	|-RVA: 0x7859DDC Offset: 0x7859DDC VA: 0x7859DDC
	|-Enumerable.WhereSelectEnumerableIterator<object, float>.Select<float>
	|
	|-RVA: 0x7859EEC Offset: 0x7859EEC VA: 0x7859EEC
	|-Enumerable.WhereSelectEnumerableIterator<object, uint>.Select<object>
	|
	|-RVA: 0x7859FFC Offset: 0x7859FFC VA: 0x7859FFC
	|-Enumerable.WhereSelectEnumerableIterator<object, uint>.Select<uint>
	|
	|-RVA: 0x785A10C Offset: 0x785A10C VA: 0x785A10C
	|-Enumerable.WhereSelectEnumerableIterator<float, float>.Select<float>
	|
	|-RVA: 0x785A21C Offset: 0x785A21C VA: 0x785A21C
	|-Enumerable.WhereSelectEnumerableIterator<uint, object>.Select<byte>
	|
	|-RVA: 0x785A32C Offset: 0x785A32C VA: 0x785A32C
	|-Enumerable.WhereSelectEnumerableIterator<uint, object>.Select<int>
	|
	|-RVA: 0x785A43C Offset: 0x785A43C VA: 0x785A43C
	|-Enumerable.WhereSelectEnumerableIterator<uint, object>.Select<long>
	|
	|-RVA: 0x785A54C Offset: 0x785A54C VA: 0x785A54C
	|-Enumerable.WhereSelectEnumerableIterator<uint, object>.Select<object>
	|
	|-RVA: 0x785A65C Offset: 0x785A65C VA: 0x785A65C
	|-Enumerable.WhereSelectEnumerableIterator<uint, object>.Select<sbyte>
	|
	|-RVA: 0x785A76C Offset: 0x785A76C VA: 0x785A76C
	|-Enumerable.WhereSelectEnumerableIterator<uint, object>.Select<float>
	|
	|-RVA: 0x785A87C Offset: 0x785A87C VA: 0x785A87C
	|-Enumerable.WhereSelectEnumerableIterator<uint, object>.Select<uint>
	|
	|-RVA: 0x785A98C Offset: 0x785A98C VA: 0x785A98C
	|-Enumerable.WhereSelectEnumerableIterator<uint, object>.Select<ulong>
	|
	|-RVA: 0x785AA9C Offset: 0x785AA9C VA: 0x785AA9C
	|-Enumerable.WhereSelectEnumerableIterator<uint, uint>.Select<object>
	|
	|-RVA: 0x785ABAC Offset: 0x785ABAC VA: 0x785ABAC
	|-Enumerable.WhereSelectEnumerableIterator<uint, uint>.Select<uint>
	|
	|-RVA: 0x785ACBC Offset: 0x785ACBC VA: 0x785ACBC
	|-Enumerable.WhereSelectEnumerableIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Select<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public override IEnumerable<TResult> Where(Func<TResult, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8785BF4 Offset: 0x8785BF4 VA: 0x8785BF4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, byte>.Where
	|
	|-RVA: 0x8786318 Offset: 0x8786318 VA: 0x8786318
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, int>.Where
	|
	|-RVA: 0x8786A3C Offset: 0x8786A3C VA: 0x8786A3C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, long>.Where
	|
	|-RVA: 0x878716C Offset: 0x878716C VA: 0x878716C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Where
	|
	|-RVA: 0x8787890 Offset: 0x8787890 VA: 0x8787890
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, sbyte>.Where
	|
	|-RVA: 0x8787FB4 Offset: 0x8787FB4 VA: 0x8787FB4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, float>.Where
	|
	|-RVA: 0x87886D8 Offset: 0x87886D8 VA: 0x87886D8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, uint>.Where
	|
	|-RVA: 0x8788DFC Offset: 0x8788DFC VA: 0x8788DFC
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<HMGPJFPFGNN, object>, ulong>.Where
	|
	|-RVA: 0x87894E0 Offset: 0x87894E0 VA: 0x87894E0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, bool>.Where
	|
	|-RVA: 0x8789BC4 Offset: 0x8789BC4 VA: 0x8789BC4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, byte>.Where
	|
	|-RVA: 0x878A2A8 Offset: 0x878A2A8 VA: 0x878A2A8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, int>.Where
	|
	|-RVA: 0x878A98C Offset: 0x878A98C VA: 0x878A98C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, long>.Where
	|
	|-RVA: 0x878B07C Offset: 0x878B07C VA: 0x878B07C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, object>.Where
	|
	|-RVA: 0x878B760 Offset: 0x878B760 VA: 0x878B760
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, sbyte>.Where
	|
	|-RVA: 0x878BE44 Offset: 0x878BE44 VA: 0x878BE44
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, float>.Where
	|
	|-RVA: 0x878C528 Offset: 0x878C528 VA: 0x878C528
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, uint>.Where
	|
	|-RVA: 0x878CC0C Offset: 0x878CC0C VA: 0x878CC0C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<object, object>, ulong>.Where
	|
	|-RVA: 0x878D2F0 Offset: 0x878D2F0 VA: 0x878D2F0
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, byte>.Where
	|
	|-RVA: 0x878D9D4 Offset: 0x878D9D4 VA: 0x878D9D4
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, int>.Where
	|
	|-RVA: 0x878E0B8 Offset: 0x878E0B8 VA: 0x878E0B8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, long>.Where
	|
	|-RVA: 0x878E7A8 Offset: 0x878E7A8 VA: 0x878E7A8
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, object>.Where
	|
	|-RVA: 0x878EE8C Offset: 0x878EE8C VA: 0x878EE8C
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, sbyte>.Where
	|
	|-RVA: 0x878F570 Offset: 0x878F570 VA: 0x878F570
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, float>.Where
	|
	|-RVA: 0x878FC54 Offset: 0x878FC54 VA: 0x878FC54
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, uint>.Where
	|
	|-RVA: 0x8790338 Offset: 0x8790338 VA: 0x8790338
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, object>, ulong>.Where
	|
	|-RVA: 0x8790A34 Offset: 0x8790A34 VA: 0x8790A34
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, uint>, object>.Where
	|
	|-RVA: 0x8791124 Offset: 0x8791124 VA: 0x8791124
	|-Enumerable.WhereSelectEnumerableIterator<KeyValuePair<uint, uint>, uint>.Where
	|
	|-RVA: 0x8791814 Offset: 0x8791814 VA: 0x8791814
	|-Enumerable.WhereSelectEnumerableIterator<byte, byte>.Where
	|
	|-RVA: 0x8791F04 Offset: 0x8791F04 VA: 0x8791F04
	|-Enumerable.WhereSelectEnumerableIterator<byte, int>.Where
	|
	|-RVA: 0x87925F4 Offset: 0x87925F4 VA: 0x87925F4
	|-Enumerable.WhereSelectEnumerableIterator<byte, long>.Where
	|
	|-RVA: 0x8792CF0 Offset: 0x8792CF0 VA: 0x8792CF0
	|-Enumerable.WhereSelectEnumerableIterator<byte, object>.Where
	|
	|-RVA: 0x87933E0 Offset: 0x87933E0 VA: 0x87933E0
	|-Enumerable.WhereSelectEnumerableIterator<byte, sbyte>.Where
	|
	|-RVA: 0x8793AD0 Offset: 0x8793AD0 VA: 0x8793AD0
	|-Enumerable.WhereSelectEnumerableIterator<byte, float>.Where
	|
	|-RVA: 0x87941C0 Offset: 0x87941C0 VA: 0x87941C0
	|-Enumerable.WhereSelectEnumerableIterator<byte, uint>.Where
	|
	|-RVA: 0x87948B0 Offset: 0x87948B0 VA: 0x87948B0
	|-Enumerable.WhereSelectEnumerableIterator<byte, ulong>.Where
	|
	|-RVA: 0x8794FA0 Offset: 0x8794FA0 VA: 0x8794FA0
	|-Enumerable.WhereSelectEnumerableIterator<int, byte>.Where
	|
	|-RVA: 0x8795690 Offset: 0x8795690 VA: 0x8795690
	|-Enumerable.WhereSelectEnumerableIterator<int, int>.Where
	|
	|-RVA: 0x8795D3C Offset: 0x8795D3C VA: 0x8795D3C
	|-Enumerable.WhereSelectEnumerableIterator<int, long>.Where
	|
	|-RVA: 0x87963F4 Offset: 0x87963F4 VA: 0x87963F4
	|-Enumerable.WhereSelectEnumerableIterator<int, object>.Where
	|
	|-RVA: 0x8796AA0 Offset: 0x8796AA0 VA: 0x8796AA0
	|-Enumerable.WhereSelectEnumerableIterator<int, sbyte>.Where
	|
	|-RVA: 0x879714C Offset: 0x879714C VA: 0x879714C
	|-Enumerable.WhereSelectEnumerableIterator<int, float>.Where
	|
	|-RVA: 0x87977F8 Offset: 0x87977F8 VA: 0x87977F8
	|-Enumerable.WhereSelectEnumerableIterator<int, uint>.Where
	|
	|-RVA: 0x8797EA4 Offset: 0x8797EA4 VA: 0x8797EA4
	|-Enumerable.WhereSelectEnumerableIterator<int, ulong>.Where
	|
	|-RVA: 0x8798550 Offset: 0x8798550 VA: 0x8798550
	|-Enumerable.WhereSelectEnumerableIterator<long, byte>.Where
	|
	|-RVA: 0x8798BFC Offset: 0x8798BFC VA: 0x8798BFC
	|-Enumerable.WhereSelectEnumerableIterator<long, int>.Where
	|
	|-RVA: 0x87992A8 Offset: 0x87992A8 VA: 0x87992A8
	|-Enumerable.WhereSelectEnumerableIterator<long, long>.Where
	|
	|-RVA: 0x8799960 Offset: 0x8799960 VA: 0x8799960
	|-Enumerable.WhereSelectEnumerableIterator<long, object>.Where
	|
	|-RVA: 0x879A00C Offset: 0x879A00C VA: 0x879A00C
	|-Enumerable.WhereSelectEnumerableIterator<long, sbyte>.Where
	|
	|-RVA: 0x879A6B8 Offset: 0x879A6B8 VA: 0x879A6B8
	|-Enumerable.WhereSelectEnumerableIterator<long, float>.Where
	|
	|-RVA: 0x879AD64 Offset: 0x879AD64 VA: 0x879AD64
	|-Enumerable.WhereSelectEnumerableIterator<long, uint>.Where
	|
	|-RVA: 0x879B410 Offset: 0x879B410 VA: 0x879B410
	|-Enumerable.WhereSelectEnumerableIterator<long, ulong>.Where
	|
	|-RVA: 0x879BABC Offset: 0x879BABC VA: 0x879BABC
	|-Enumerable.WhereSelectEnumerableIterator<object, byte>.Where
	|
	|-RVA: 0x879C168 Offset: 0x879C168 VA: 0x879C168
	|-Enumerable.WhereSelectEnumerableIterator<object, int>.Where
	|
	|-RVA: 0x879C814 Offset: 0x879C814 VA: 0x879C814
	|-Enumerable.WhereSelectEnumerableIterator<object, long>.Where
	|
	|-RVA: 0x879CECC Offset: 0x879CECC VA: 0x879CECC
	|-Enumerable.WhereSelectEnumerableIterator<object, object>.Where
	|
	|-RVA: 0x879D578 Offset: 0x879D578 VA: 0x879D578
	|-Enumerable.WhereSelectEnumerableIterator<object, sbyte>.Where
	|
	|-RVA: 0x879DC24 Offset: 0x879DC24 VA: 0x879DC24
	|-Enumerable.WhereSelectEnumerableIterator<object, float>.Where
	|
	|-RVA: 0x879E2D0 Offset: 0x879E2D0 VA: 0x879E2D0
	|-Enumerable.WhereSelectEnumerableIterator<object, uint>.Where
	|
	|-RVA: 0x879E97C Offset: 0x879E97C VA: 0x879E97C
	|-Enumerable.WhereSelectEnumerableIterator<object, ulong>.Where
	|
	|-RVA: 0x879F034 Offset: 0x879F034 VA: 0x879F034
	|-Enumerable.WhereSelectEnumerableIterator<float, float>.Where
	|
	|-RVA: 0x879F6E0 Offset: 0x879F6E0 VA: 0x879F6E0
	|-Enumerable.WhereSelectEnumerableIterator<uint, byte>.Where
	|
	|-RVA: 0x879FD8C Offset: 0x879FD8C VA: 0x879FD8C
	|-Enumerable.WhereSelectEnumerableIterator<uint, int>.Where
	|
	|-RVA: 0x87A0438 Offset: 0x87A0438 VA: 0x87A0438
	|-Enumerable.WhereSelectEnumerableIterator<uint, long>.Where
	|
	|-RVA: 0x87A0AF0 Offset: 0x87A0AF0 VA: 0x87A0AF0
	|-Enumerable.WhereSelectEnumerableIterator<uint, object>.Where
	|
	|-RVA: 0x87A119C Offset: 0x87A119C VA: 0x87A119C
	|-Enumerable.WhereSelectEnumerableIterator<uint, sbyte>.Where
	|
	|-RVA: 0x87A1848 Offset: 0x87A1848 VA: 0x87A1848
	|-Enumerable.WhereSelectEnumerableIterator<uint, float>.Where
	|
	|-RVA: 0x87A1EF4 Offset: 0x87A1EF4 VA: 0x87A1EF4
	|-Enumerable.WhereSelectEnumerableIterator<uint, uint>.Where
	|
	|-RVA: 0x87A25A0 Offset: 0x87A25A0 VA: 0x87A25A0
	|-Enumerable.WhereSelectEnumerableIterator<uint, ulong>.Where
	|
	|-RVA: 0x87A3304 Offset: 0x87A3304 VA: 0x87A3304
	|-Enumerable.WhereSelectEnumerableIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Where
	*/
}

// Dll : System.Core.dll
// Namespace: 
private class WhereSelectArrayIterator<TSource, TResult> : Enumerable.Iterator<TResult> // TypeDefIndex: 43867
{

	// Fields
	private TSource[] source; // 0x0
	private Func<TSource, bool> predicate; // 0x0
	private Func<TSource, TResult> selector; // 0x0
	private int index; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(TSource[] source, Func<TSource, bool> predicate, Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8774FF8 Offset: 0x8774FF8 VA: 0x8774FF8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, byte>..ctor
	|
	|-RVA: 0x87753C4 Offset: 0x87753C4 VA: 0x87753C4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, int>..ctor
	|
	|-RVA: 0x8775790 Offset: 0x8775790 VA: 0x8775790
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, long>..ctor
	|
	|-RVA: 0x8775B5C Offset: 0x8775B5C VA: 0x8775B5C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, object>..ctor
	|
	|-RVA: 0x8775F34 Offset: 0x8775F34 VA: 0x8775F34
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, sbyte>..ctor
	|
	|-RVA: 0x8776300 Offset: 0x8776300 VA: 0x8776300
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, float>..ctor
	|
	|-RVA: 0x87766CC Offset: 0x87766CC VA: 0x87766CC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, uint>..ctor
	|
	|-RVA: 0x8776A98 Offset: 0x8776A98 VA: 0x8776A98
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, ulong>..ctor
	|
	|-RVA: 0x8776E64 Offset: 0x8776E64 VA: 0x8776E64
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, bool>..ctor
	|
	|-RVA: 0x8777224 Offset: 0x8777224 VA: 0x8777224
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, byte>..ctor
	|
	|-RVA: 0x87775E4 Offset: 0x87775E4 VA: 0x87775E4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, int>..ctor
	|
	|-RVA: 0x87779A4 Offset: 0x87779A4 VA: 0x87779A4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, long>..ctor
	|
	|-RVA: 0x8777D64 Offset: 0x8777D64 VA: 0x8777D64
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x8778130 Offset: 0x8778130 VA: 0x8778130
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, sbyte>..ctor
	|
	|-RVA: 0x87784F0 Offset: 0x87784F0 VA: 0x87784F0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, float>..ctor
	|
	|-RVA: 0x87788B0 Offset: 0x87788B0 VA: 0x87788B0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, uint>..ctor
	|
	|-RVA: 0x8778C70 Offset: 0x8778C70 VA: 0x8778C70
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, ulong>..ctor
	|
	|-RVA: 0x8779030 Offset: 0x8779030 VA: 0x8779030
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, byte>..ctor
	|
	|-RVA: 0x87793F0 Offset: 0x87793F0 VA: 0x87793F0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, int>..ctor
	|
	|-RVA: 0x87797B0 Offset: 0x87797B0 VA: 0x87797B0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, long>..ctor
	|
	|-RVA: 0x8779B70 Offset: 0x8779B70 VA: 0x8779B70
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, object>..ctor
	|
	|-RVA: 0x8779F3C Offset: 0x8779F3C VA: 0x8779F3C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, sbyte>..ctor
	|
	|-RVA: 0x877A2FC Offset: 0x877A2FC VA: 0x877A2FC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, float>..ctor
	|
	|-RVA: 0x877A6BC Offset: 0x877A6BC VA: 0x877A6BC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, uint>..ctor
	|
	|-RVA: 0x877AA7C Offset: 0x877AA7C VA: 0x877AA7C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, ulong>..ctor
	|
	|-RVA: 0x877AE3C Offset: 0x877AE3C VA: 0x877AE3C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, uint>, object>..ctor
	|
	|-RVA: 0x877B1F4 Offset: 0x877B1F4 VA: 0x877B1F4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, uint>, uint>..ctor
	|
	|-RVA: 0x877B5A0 Offset: 0x877B5A0 VA: 0x877B5A0
	|-Enumerable.WhereSelectArrayIterator<byte, byte>..ctor
	|
	|-RVA: 0x877B94C Offset: 0x877B94C VA: 0x877B94C
	|-Enumerable.WhereSelectArrayIterator<byte, int>..ctor
	|
	|-RVA: 0x877BCF8 Offset: 0x877BCF8 VA: 0x877BCF8
	|-Enumerable.WhereSelectArrayIterator<byte, long>..ctor
	|
	|-RVA: 0x877C0A4 Offset: 0x877C0A4 VA: 0x877C0A4
	|-Enumerable.WhereSelectArrayIterator<byte, object>..ctor
	|
	|-RVA: 0x877C45C Offset: 0x877C45C VA: 0x877C45C
	|-Enumerable.WhereSelectArrayIterator<byte, sbyte>..ctor
	|
	|-RVA: 0x877C808 Offset: 0x877C808 VA: 0x877C808
	|-Enumerable.WhereSelectArrayIterator<byte, float>..ctor
	|
	|-RVA: 0x877CBB4 Offset: 0x877CBB4 VA: 0x877CBB4
	|-Enumerable.WhereSelectArrayIterator<byte, uint>..ctor
	|
	|-RVA: 0x877CF60 Offset: 0x877CF60 VA: 0x877CF60
	|-Enumerable.WhereSelectArrayIterator<byte, ulong>..ctor
	|
	|-RVA: 0x877D30C Offset: 0x877D30C VA: 0x877D30C
	|-Enumerable.WhereSelectArrayIterator<int, byte>..ctor
	|
	|-RVA: 0x877D6B8 Offset: 0x877D6B8 VA: 0x877D6B8
	|-Enumerable.WhereSelectArrayIterator<int, int>..ctor
	|
	|-RVA: 0x877DA64 Offset: 0x877DA64 VA: 0x877DA64
	|-Enumerable.WhereSelectArrayIterator<int, long>..ctor
	|
	|-RVA: 0x877DE10 Offset: 0x877DE10 VA: 0x877DE10
	|-Enumerable.WhereSelectArrayIterator<int, object>..ctor
	|
	|-RVA: 0x877E1C8 Offset: 0x877E1C8 VA: 0x877E1C8
	|-Enumerable.WhereSelectArrayIterator<int, sbyte>..ctor
	|
	|-RVA: 0x877E574 Offset: 0x877E574 VA: 0x877E574
	|-Enumerable.WhereSelectArrayIterator<int, float>..ctor
	|
	|-RVA: 0x877E920 Offset: 0x877E920 VA: 0x877E920
	|-Enumerable.WhereSelectArrayIterator<int, uint>..ctor
	|
	|-RVA: 0x877ECCC Offset: 0x877ECCC VA: 0x877ECCC
	|-Enumerable.WhereSelectArrayIterator<int, ulong>..ctor
	|
	|-RVA: 0x877F078 Offset: 0x877F078 VA: 0x877F078
	|-Enumerable.WhereSelectArrayIterator<long, byte>..ctor
	|
	|-RVA: 0x877F424 Offset: 0x877F424 VA: 0x877F424
	|-Enumerable.WhereSelectArrayIterator<long, int>..ctor
	|
	|-RVA: 0x877F7D0 Offset: 0x877F7D0 VA: 0x877F7D0
	|-Enumerable.WhereSelectArrayIterator<long, long>..ctor
	|
	|-RVA: 0x877FB7C Offset: 0x877FB7C VA: 0x877FB7C
	|-Enumerable.WhereSelectArrayIterator<long, object>..ctor
	|
	|-RVA: 0x877FF34 Offset: 0x877FF34 VA: 0x877FF34
	|-Enumerable.WhereSelectArrayIterator<long, sbyte>..ctor
	|
	|-RVA: 0x87802E0 Offset: 0x87802E0 VA: 0x87802E0
	|-Enumerable.WhereSelectArrayIterator<long, float>..ctor
	|
	|-RVA: 0x878068C Offset: 0x878068C VA: 0x878068C
	|-Enumerable.WhereSelectArrayIterator<long, uint>..ctor
	|
	|-RVA: 0x8780A38 Offset: 0x8780A38 VA: 0x8780A38
	|-Enumerable.WhereSelectArrayIterator<long, ulong>..ctor
	|
	|-RVA: 0x8780DE4 Offset: 0x8780DE4 VA: 0x8780DE4
	|-Enumerable.WhereSelectArrayIterator<object, byte>..ctor
	|
	|-RVA: 0x8781190 Offset: 0x8781190 VA: 0x8781190
	|-Enumerable.WhereSelectArrayIterator<object, int>..ctor
	|
	|-RVA: 0x878153C Offset: 0x878153C VA: 0x878153C
	|-Enumerable.WhereSelectArrayIterator<object, long>..ctor
	|
	|-RVA: 0x87818E8 Offset: 0x87818E8 VA: 0x87818E8
	|-Enumerable.WhereSelectArrayIterator<object, object>..ctor
	|
	|-RVA: 0x8781CA0 Offset: 0x8781CA0 VA: 0x8781CA0
	|-Enumerable.WhereSelectArrayIterator<object, sbyte>..ctor
	|
	|-RVA: 0x878204C Offset: 0x878204C VA: 0x878204C
	|-Enumerable.WhereSelectArrayIterator<object, float>..ctor
	|
	|-RVA: 0x87823F8 Offset: 0x87823F8 VA: 0x87823F8
	|-Enumerable.WhereSelectArrayIterator<object, uint>..ctor
	|
	|-RVA: 0x87827A4 Offset: 0x87827A4 VA: 0x87827A4
	|-Enumerable.WhereSelectArrayIterator<object, ulong>..ctor
	|
	|-RVA: 0x8782B50 Offset: 0x8782B50 VA: 0x8782B50
	|-Enumerable.WhereSelectArrayIterator<float, float>..ctor
	|
	|-RVA: 0x8782F08 Offset: 0x8782F08 VA: 0x8782F08
	|-Enumerable.WhereSelectArrayIterator<uint, byte>..ctor
	|
	|-RVA: 0x87832B4 Offset: 0x87832B4 VA: 0x87832B4
	|-Enumerable.WhereSelectArrayIterator<uint, int>..ctor
	|
	|-RVA: 0x8783660 Offset: 0x8783660 VA: 0x8783660
	|-Enumerable.WhereSelectArrayIterator<uint, long>..ctor
	|
	|-RVA: 0x8783A0C Offset: 0x8783A0C VA: 0x8783A0C
	|-Enumerable.WhereSelectArrayIterator<uint, object>..ctor
	|
	|-RVA: 0x8783DC4 Offset: 0x8783DC4 VA: 0x8783DC4
	|-Enumerable.WhereSelectArrayIterator<uint, sbyte>..ctor
	|
	|-RVA: 0x8784170 Offset: 0x8784170 VA: 0x8784170
	|-Enumerable.WhereSelectArrayIterator<uint, float>..ctor
	|
	|-RVA: 0x878451C Offset: 0x878451C VA: 0x878451C
	|-Enumerable.WhereSelectArrayIterator<uint, uint>..ctor
	|
	|-RVA: 0x87848C8 Offset: 0x87848C8 VA: 0x87848C8
	|-Enumerable.WhereSelectArrayIterator<uint, ulong>..ctor
	|
	|-RVA: 0x8784C74 Offset: 0x8784C74 VA: 0x8784C74
	|-Enumerable.WhereSelectArrayIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override Enumerable.Iterator<TResult> Clone() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8775078 Offset: 0x8775078 VA: 0x8775078
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, byte>.Clone
	|
	|-RVA: 0x8775444 Offset: 0x8775444 VA: 0x8775444
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, int>.Clone
	|
	|-RVA: 0x8775810 Offset: 0x8775810 VA: 0x8775810
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, long>.Clone
	|
	|-RVA: 0x8775BDC Offset: 0x8775BDC VA: 0x8775BDC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Clone
	|
	|-RVA: 0x8775FB4 Offset: 0x8775FB4 VA: 0x8775FB4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, sbyte>.Clone
	|
	|-RVA: 0x8776380 Offset: 0x8776380 VA: 0x8776380
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, float>.Clone
	|
	|-RVA: 0x877674C Offset: 0x877674C VA: 0x877674C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, uint>.Clone
	|
	|-RVA: 0x8776B18 Offset: 0x8776B18 VA: 0x8776B18
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, ulong>.Clone
	|
	|-RVA: 0x8776EE4 Offset: 0x8776EE4 VA: 0x8776EE4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, bool>.Clone
	|
	|-RVA: 0x87772A4 Offset: 0x87772A4 VA: 0x87772A4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, byte>.Clone
	|
	|-RVA: 0x8777664 Offset: 0x8777664 VA: 0x8777664
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, int>.Clone
	|
	|-RVA: 0x8777A24 Offset: 0x8777A24 VA: 0x8777A24
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, long>.Clone
	|
	|-RVA: 0x8777DE4 Offset: 0x8777DE4 VA: 0x8777DE4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Clone
	|
	|-RVA: 0x87781B0 Offset: 0x87781B0 VA: 0x87781B0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, sbyte>.Clone
	|
	|-RVA: 0x8778570 Offset: 0x8778570 VA: 0x8778570
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, float>.Clone
	|
	|-RVA: 0x8778930 Offset: 0x8778930 VA: 0x8778930
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, uint>.Clone
	|
	|-RVA: 0x8778CF0 Offset: 0x8778CF0 VA: 0x8778CF0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, ulong>.Clone
	|
	|-RVA: 0x87790B0 Offset: 0x87790B0 VA: 0x87790B0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, byte>.Clone
	|
	|-RVA: 0x8779470 Offset: 0x8779470 VA: 0x8779470
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, int>.Clone
	|
	|-RVA: 0x8779830 Offset: 0x8779830 VA: 0x8779830
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, long>.Clone
	|
	|-RVA: 0x8779BF0 Offset: 0x8779BF0 VA: 0x8779BF0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, object>.Clone
	|
	|-RVA: 0x8779FBC Offset: 0x8779FBC VA: 0x8779FBC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, sbyte>.Clone
	|
	|-RVA: 0x877A37C Offset: 0x877A37C VA: 0x877A37C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, float>.Clone
	|
	|-RVA: 0x877A73C Offset: 0x877A73C VA: 0x877A73C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, uint>.Clone
	|
	|-RVA: 0x877AAFC Offset: 0x877AAFC VA: 0x877AAFC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, ulong>.Clone
	|
	|-RVA: 0x877AEBC Offset: 0x877AEBC VA: 0x877AEBC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, uint>, object>.Clone
	|
	|-RVA: 0x877B274 Offset: 0x877B274 VA: 0x877B274
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, uint>, uint>.Clone
	|
	|-RVA: 0x877B620 Offset: 0x877B620 VA: 0x877B620
	|-Enumerable.WhereSelectArrayIterator<byte, byte>.Clone
	|
	|-RVA: 0x877B9CC Offset: 0x877B9CC VA: 0x877B9CC
	|-Enumerable.WhereSelectArrayIterator<byte, int>.Clone
	|
	|-RVA: 0x877BD78 Offset: 0x877BD78 VA: 0x877BD78
	|-Enumerable.WhereSelectArrayIterator<byte, long>.Clone
	|
	|-RVA: 0x877C124 Offset: 0x877C124 VA: 0x877C124
	|-Enumerable.WhereSelectArrayIterator<byte, object>.Clone
	|
	|-RVA: 0x877C4DC Offset: 0x877C4DC VA: 0x877C4DC
	|-Enumerable.WhereSelectArrayIterator<byte, sbyte>.Clone
	|
	|-RVA: 0x877C888 Offset: 0x877C888 VA: 0x877C888
	|-Enumerable.WhereSelectArrayIterator<byte, float>.Clone
	|
	|-RVA: 0x877CC34 Offset: 0x877CC34 VA: 0x877CC34
	|-Enumerable.WhereSelectArrayIterator<byte, uint>.Clone
	|
	|-RVA: 0x877CFE0 Offset: 0x877CFE0 VA: 0x877CFE0
	|-Enumerable.WhereSelectArrayIterator<byte, ulong>.Clone
	|
	|-RVA: 0x877D38C Offset: 0x877D38C VA: 0x877D38C
	|-Enumerable.WhereSelectArrayIterator<int, byte>.Clone
	|
	|-RVA: 0x877D738 Offset: 0x877D738 VA: 0x877D738
	|-Enumerable.WhereSelectArrayIterator<int, int>.Clone
	|
	|-RVA: 0x877DAE4 Offset: 0x877DAE4 VA: 0x877DAE4
	|-Enumerable.WhereSelectArrayIterator<int, long>.Clone
	|
	|-RVA: 0x877DE90 Offset: 0x877DE90 VA: 0x877DE90
	|-Enumerable.WhereSelectArrayIterator<int, object>.Clone
	|
	|-RVA: 0x877E248 Offset: 0x877E248 VA: 0x877E248
	|-Enumerable.WhereSelectArrayIterator<int, sbyte>.Clone
	|
	|-RVA: 0x877E5F4 Offset: 0x877E5F4 VA: 0x877E5F4
	|-Enumerable.WhereSelectArrayIterator<int, float>.Clone
	|
	|-RVA: 0x877E9A0 Offset: 0x877E9A0 VA: 0x877E9A0
	|-Enumerable.WhereSelectArrayIterator<int, uint>.Clone
	|
	|-RVA: 0x877ED4C Offset: 0x877ED4C VA: 0x877ED4C
	|-Enumerable.WhereSelectArrayIterator<int, ulong>.Clone
	|
	|-RVA: 0x877F0F8 Offset: 0x877F0F8 VA: 0x877F0F8
	|-Enumerable.WhereSelectArrayIterator<long, byte>.Clone
	|
	|-RVA: 0x877F4A4 Offset: 0x877F4A4 VA: 0x877F4A4
	|-Enumerable.WhereSelectArrayIterator<long, int>.Clone
	|
	|-RVA: 0x877F850 Offset: 0x877F850 VA: 0x877F850
	|-Enumerable.WhereSelectArrayIterator<long, long>.Clone
	|
	|-RVA: 0x877FBFC Offset: 0x877FBFC VA: 0x877FBFC
	|-Enumerable.WhereSelectArrayIterator<long, object>.Clone
	|
	|-RVA: 0x877FFB4 Offset: 0x877FFB4 VA: 0x877FFB4
	|-Enumerable.WhereSelectArrayIterator<long, sbyte>.Clone
	|
	|-RVA: 0x8780360 Offset: 0x8780360 VA: 0x8780360
	|-Enumerable.WhereSelectArrayIterator<long, float>.Clone
	|
	|-RVA: 0x878070C Offset: 0x878070C VA: 0x878070C
	|-Enumerable.WhereSelectArrayIterator<long, uint>.Clone
	|
	|-RVA: 0x8780AB8 Offset: 0x8780AB8 VA: 0x8780AB8
	|-Enumerable.WhereSelectArrayIterator<long, ulong>.Clone
	|
	|-RVA: 0x8780E64 Offset: 0x8780E64 VA: 0x8780E64
	|-Enumerable.WhereSelectArrayIterator<object, byte>.Clone
	|
	|-RVA: 0x8781210 Offset: 0x8781210 VA: 0x8781210
	|-Enumerable.WhereSelectArrayIterator<object, int>.Clone
	|
	|-RVA: 0x87815BC Offset: 0x87815BC VA: 0x87815BC
	|-Enumerable.WhereSelectArrayIterator<object, long>.Clone
	|
	|-RVA: 0x8781968 Offset: 0x8781968 VA: 0x8781968
	|-Enumerable.WhereSelectArrayIterator<object, object>.Clone
	|
	|-RVA: 0x8781D20 Offset: 0x8781D20 VA: 0x8781D20
	|-Enumerable.WhereSelectArrayIterator<object, sbyte>.Clone
	|
	|-RVA: 0x87820CC Offset: 0x87820CC VA: 0x87820CC
	|-Enumerable.WhereSelectArrayIterator<object, float>.Clone
	|
	|-RVA: 0x8782478 Offset: 0x8782478 VA: 0x8782478
	|-Enumerable.WhereSelectArrayIterator<object, uint>.Clone
	|
	|-RVA: 0x8782824 Offset: 0x8782824 VA: 0x8782824
	|-Enumerable.WhereSelectArrayIterator<object, ulong>.Clone
	|
	|-RVA: 0x8782BD0 Offset: 0x8782BD0 VA: 0x8782BD0
	|-Enumerable.WhereSelectArrayIterator<float, float>.Clone
	|
	|-RVA: 0x8782F88 Offset: 0x8782F88 VA: 0x8782F88
	|-Enumerable.WhereSelectArrayIterator<uint, byte>.Clone
	|
	|-RVA: 0x8783334 Offset: 0x8783334 VA: 0x8783334
	|-Enumerable.WhereSelectArrayIterator<uint, int>.Clone
	|
	|-RVA: 0x87836E0 Offset: 0x87836E0 VA: 0x87836E0
	|-Enumerable.WhereSelectArrayIterator<uint, long>.Clone
	|
	|-RVA: 0x8783A8C Offset: 0x8783A8C VA: 0x8783A8C
	|-Enumerable.WhereSelectArrayIterator<uint, object>.Clone
	|
	|-RVA: 0x8783E44 Offset: 0x8783E44 VA: 0x8783E44
	|-Enumerable.WhereSelectArrayIterator<uint, sbyte>.Clone
	|
	|-RVA: 0x87841F0 Offset: 0x87841F0 VA: 0x87841F0
	|-Enumerable.WhereSelectArrayIterator<uint, float>.Clone
	|
	|-RVA: 0x878459C Offset: 0x878459C VA: 0x878459C
	|-Enumerable.WhereSelectArrayIterator<uint, uint>.Clone
	|
	|-RVA: 0x8784948 Offset: 0x8784948 VA: 0x8784948
	|-Enumerable.WhereSelectArrayIterator<uint, ulong>.Clone
	|
	|-RVA: 0x8784DEC Offset: 0x8784DEC VA: 0x8784DEC
	|-Enumerable.WhereSelectArrayIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public override bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8775190 Offset: 0x8775190 VA: 0x8775190
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, byte>.MoveNext
	|
	|-RVA: 0x877555C Offset: 0x877555C VA: 0x877555C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, int>.MoveNext
	|
	|-RVA: 0x8775928 Offset: 0x8775928 VA: 0x8775928
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, long>.MoveNext
	|
	|-RVA: 0x8775CF4 Offset: 0x8775CF4 VA: 0x8775CF4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.MoveNext
	|
	|-RVA: 0x87760CC Offset: 0x87760CC VA: 0x87760CC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, sbyte>.MoveNext
	|
	|-RVA: 0x8776498 Offset: 0x8776498 VA: 0x8776498
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, float>.MoveNext
	|
	|-RVA: 0x8776864 Offset: 0x8776864 VA: 0x8776864
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, uint>.MoveNext
	|
	|-RVA: 0x8776C30 Offset: 0x8776C30 VA: 0x8776C30
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, ulong>.MoveNext
	|
	|-RVA: 0x8776FFC Offset: 0x8776FFC VA: 0x8776FFC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, bool>.MoveNext
	|
	|-RVA: 0x87773BC Offset: 0x87773BC VA: 0x87773BC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, byte>.MoveNext
	|
	|-RVA: 0x877777C Offset: 0x877777C VA: 0x877777C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, int>.MoveNext
	|
	|-RVA: 0x8777B3C Offset: 0x8777B3C VA: 0x8777B3C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, long>.MoveNext
	|
	|-RVA: 0x8777EFC Offset: 0x8777EFC VA: 0x8777EFC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.MoveNext
	|
	|-RVA: 0x87782C8 Offset: 0x87782C8 VA: 0x87782C8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, sbyte>.MoveNext
	|
	|-RVA: 0x8778688 Offset: 0x8778688 VA: 0x8778688
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, float>.MoveNext
	|
	|-RVA: 0x8778A48 Offset: 0x8778A48 VA: 0x8778A48
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, uint>.MoveNext
	|
	|-RVA: 0x8778E08 Offset: 0x8778E08 VA: 0x8778E08
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, ulong>.MoveNext
	|
	|-RVA: 0x87791C8 Offset: 0x87791C8 VA: 0x87791C8
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, byte>.MoveNext
	|
	|-RVA: 0x8779588 Offset: 0x8779588 VA: 0x8779588
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, int>.MoveNext
	|
	|-RVA: 0x8779948 Offset: 0x8779948 VA: 0x8779948
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, long>.MoveNext
	|
	|-RVA: 0x8779D08 Offset: 0x8779D08 VA: 0x8779D08
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, object>.MoveNext
	|
	|-RVA: 0x877A0D4 Offset: 0x877A0D4 VA: 0x877A0D4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, sbyte>.MoveNext
	|
	|-RVA: 0x877A494 Offset: 0x877A494 VA: 0x877A494
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, float>.MoveNext
	|
	|-RVA: 0x877A854 Offset: 0x877A854 VA: 0x877A854
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, uint>.MoveNext
	|
	|-RVA: 0x877AC14 Offset: 0x877AC14 VA: 0x877AC14
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, ulong>.MoveNext
	|
	|-RVA: 0x877AFD4 Offset: 0x877AFD4 VA: 0x877AFD4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, uint>, object>.MoveNext
	|
	|-RVA: 0x877B38C Offset: 0x877B38C VA: 0x877B38C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, uint>, uint>.MoveNext
	|
	|-RVA: 0x877B738 Offset: 0x877B738 VA: 0x877B738
	|-Enumerable.WhereSelectArrayIterator<byte, byte>.MoveNext
	|
	|-RVA: 0x877BAE4 Offset: 0x877BAE4 VA: 0x877BAE4
	|-Enumerable.WhereSelectArrayIterator<byte, int>.MoveNext
	|
	|-RVA: 0x877BE90 Offset: 0x877BE90 VA: 0x877BE90
	|-Enumerable.WhereSelectArrayIterator<byte, long>.MoveNext
	|
	|-RVA: 0x877C23C Offset: 0x877C23C VA: 0x877C23C
	|-Enumerable.WhereSelectArrayIterator<byte, object>.MoveNext
	|
	|-RVA: 0x877C5F4 Offset: 0x877C5F4 VA: 0x877C5F4
	|-Enumerable.WhereSelectArrayIterator<byte, sbyte>.MoveNext
	|
	|-RVA: 0x877C9A0 Offset: 0x877C9A0 VA: 0x877C9A0
	|-Enumerable.WhereSelectArrayIterator<byte, float>.MoveNext
	|
	|-RVA: 0x877CD4C Offset: 0x877CD4C VA: 0x877CD4C
	|-Enumerable.WhereSelectArrayIterator<byte, uint>.MoveNext
	|
	|-RVA: 0x877D0F8 Offset: 0x877D0F8 VA: 0x877D0F8
	|-Enumerable.WhereSelectArrayIterator<byte, ulong>.MoveNext
	|
	|-RVA: 0x877D4A4 Offset: 0x877D4A4 VA: 0x877D4A4
	|-Enumerable.WhereSelectArrayIterator<int, byte>.MoveNext
	|
	|-RVA: 0x877D850 Offset: 0x877D850 VA: 0x877D850
	|-Enumerable.WhereSelectArrayIterator<int, int>.MoveNext
	|
	|-RVA: 0x877DBFC Offset: 0x877DBFC VA: 0x877DBFC
	|-Enumerable.WhereSelectArrayIterator<int, long>.MoveNext
	|
	|-RVA: 0x877DFA8 Offset: 0x877DFA8 VA: 0x877DFA8
	|-Enumerable.WhereSelectArrayIterator<int, object>.MoveNext
	|
	|-RVA: 0x877E360 Offset: 0x877E360 VA: 0x877E360
	|-Enumerable.WhereSelectArrayIterator<int, sbyte>.MoveNext
	|
	|-RVA: 0x877E70C Offset: 0x877E70C VA: 0x877E70C
	|-Enumerable.WhereSelectArrayIterator<int, float>.MoveNext
	|
	|-RVA: 0x877EAB8 Offset: 0x877EAB8 VA: 0x877EAB8
	|-Enumerable.WhereSelectArrayIterator<int, uint>.MoveNext
	|
	|-RVA: 0x877EE64 Offset: 0x877EE64 VA: 0x877EE64
	|-Enumerable.WhereSelectArrayIterator<int, ulong>.MoveNext
	|
	|-RVA: 0x877F210 Offset: 0x877F210 VA: 0x877F210
	|-Enumerable.WhereSelectArrayIterator<long, byte>.MoveNext
	|
	|-RVA: 0x877F5BC Offset: 0x877F5BC VA: 0x877F5BC
	|-Enumerable.WhereSelectArrayIterator<long, int>.MoveNext
	|
	|-RVA: 0x877F968 Offset: 0x877F968 VA: 0x877F968
	|-Enumerable.WhereSelectArrayIterator<long, long>.MoveNext
	|
	|-RVA: 0x877FD14 Offset: 0x877FD14 VA: 0x877FD14
	|-Enumerable.WhereSelectArrayIterator<long, object>.MoveNext
	|
	|-RVA: 0x87800CC Offset: 0x87800CC VA: 0x87800CC
	|-Enumerable.WhereSelectArrayIterator<long, sbyte>.MoveNext
	|
	|-RVA: 0x8780478 Offset: 0x8780478 VA: 0x8780478
	|-Enumerable.WhereSelectArrayIterator<long, float>.MoveNext
	|
	|-RVA: 0x8780824 Offset: 0x8780824 VA: 0x8780824
	|-Enumerable.WhereSelectArrayIterator<long, uint>.MoveNext
	|
	|-RVA: 0x8780BD0 Offset: 0x8780BD0 VA: 0x8780BD0
	|-Enumerable.WhereSelectArrayIterator<long, ulong>.MoveNext
	|
	|-RVA: 0x8780F7C Offset: 0x8780F7C VA: 0x8780F7C
	|-Enumerable.WhereSelectArrayIterator<object, byte>.MoveNext
	|
	|-RVA: 0x8781328 Offset: 0x8781328 VA: 0x8781328
	|-Enumerable.WhereSelectArrayIterator<object, int>.MoveNext
	|
	|-RVA: 0x87816D4 Offset: 0x87816D4 VA: 0x87816D4
	|-Enumerable.WhereSelectArrayIterator<object, long>.MoveNext
	|
	|-RVA: 0x8781A80 Offset: 0x8781A80 VA: 0x8781A80
	|-Enumerable.WhereSelectArrayIterator<object, object>.MoveNext
	|
	|-RVA: 0x8781E38 Offset: 0x8781E38 VA: 0x8781E38
	|-Enumerable.WhereSelectArrayIterator<object, sbyte>.MoveNext
	|
	|-RVA: 0x87821E4 Offset: 0x87821E4 VA: 0x87821E4
	|-Enumerable.WhereSelectArrayIterator<object, float>.MoveNext
	|
	|-RVA: 0x8782590 Offset: 0x8782590 VA: 0x8782590
	|-Enumerable.WhereSelectArrayIterator<object, uint>.MoveNext
	|
	|-RVA: 0x878293C Offset: 0x878293C VA: 0x878293C
	|-Enumerable.WhereSelectArrayIterator<object, ulong>.MoveNext
	|
	|-RVA: 0x8782CE8 Offset: 0x8782CE8 VA: 0x8782CE8
	|-Enumerable.WhereSelectArrayIterator<float, float>.MoveNext
	|
	|-RVA: 0x87830A0 Offset: 0x87830A0 VA: 0x87830A0
	|-Enumerable.WhereSelectArrayIterator<uint, byte>.MoveNext
	|
	|-RVA: 0x878344C Offset: 0x878344C VA: 0x878344C
	|-Enumerable.WhereSelectArrayIterator<uint, int>.MoveNext
	|
	|-RVA: 0x87837F8 Offset: 0x87837F8 VA: 0x87837F8
	|-Enumerable.WhereSelectArrayIterator<uint, long>.MoveNext
	|
	|-RVA: 0x8783BA4 Offset: 0x8783BA4 VA: 0x8783BA4
	|-Enumerable.WhereSelectArrayIterator<uint, object>.MoveNext
	|
	|-RVA: 0x8783F5C Offset: 0x8783F5C VA: 0x8783F5C
	|-Enumerable.WhereSelectArrayIterator<uint, sbyte>.MoveNext
	|
	|-RVA: 0x8784308 Offset: 0x8784308 VA: 0x8784308
	|-Enumerable.WhereSelectArrayIterator<uint, float>.MoveNext
	|
	|-RVA: 0x87846B4 Offset: 0x87846B4 VA: 0x87846B4
	|-Enumerable.WhereSelectArrayIterator<uint, uint>.MoveNext
	|
	|-RVA: 0x8784A60 Offset: 0x8784A60 VA: 0x8784A60
	|-Enumerable.WhereSelectArrayIterator<uint, ulong>.MoveNext
	|
	|-RVA: 0x8784F70 Offset: 0x8784F70 VA: 0x8784F70
	|-Enumerable.WhereSelectArrayIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7850B70 Offset: 0x7850B70 VA: 0x7850B70
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<byte>
	|
	|-RVA: 0x7850C80 Offset: 0x7850C80 VA: 0x7850C80
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<int>
	|
	|-RVA: 0x7850D90 Offset: 0x7850D90 VA: 0x7850D90
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<long>
	|
	|-RVA: 0x7850EA0 Offset: 0x7850EA0 VA: 0x7850EA0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<object>
	|
	|-RVA: 0x7850FB0 Offset: 0x7850FB0 VA: 0x7850FB0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<sbyte>
	|
	|-RVA: 0x78510C0 Offset: 0x78510C0 VA: 0x78510C0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<float>
	|
	|-RVA: 0x78511D0 Offset: 0x78511D0 VA: 0x78511D0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<uint>
	|
	|-RVA: 0x78512E0 Offset: 0x78512E0 VA: 0x78512E0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<ulong>
	|
	|-RVA: 0x78513F0 Offset: 0x78513F0 VA: 0x78513F0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<byte>
	|
	|-RVA: 0x7851500 Offset: 0x7851500 VA: 0x7851500
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<int>
	|
	|-RVA: 0x7851610 Offset: 0x7851610 VA: 0x7851610
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<long>
	|
	|-RVA: 0x7851720 Offset: 0x7851720 VA: 0x7851720
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<object>
	|
	|-RVA: 0x7851830 Offset: 0x7851830 VA: 0x7851830
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<sbyte>
	|
	|-RVA: 0x7851940 Offset: 0x7851940 VA: 0x7851940
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<float>
	|
	|-RVA: 0x7851A50 Offset: 0x7851A50 VA: 0x7851A50
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<uint>
	|
	|-RVA: 0x7851B60 Offset: 0x7851B60 VA: 0x7851B60
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Select<ulong>
	|
	|-RVA: 0x7851C70 Offset: 0x7851C70 VA: 0x7851C70
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, object>.Select<byte>
	|
	|-RVA: 0x7851D80 Offset: 0x7851D80 VA: 0x7851D80
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, object>.Select<int>
	|
	|-RVA: 0x7851E90 Offset: 0x7851E90 VA: 0x7851E90
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, object>.Select<long>
	|
	|-RVA: 0x7851FA0 Offset: 0x7851FA0 VA: 0x7851FA0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, object>.Select<object>
	|
	|-RVA: 0x78520B0 Offset: 0x78520B0 VA: 0x78520B0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, object>.Select<sbyte>
	|
	|-RVA: 0x78521C0 Offset: 0x78521C0 VA: 0x78521C0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, object>.Select<float>
	|
	|-RVA: 0x78522D0 Offset: 0x78522D0 VA: 0x78522D0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, object>.Select<uint>
	|
	|-RVA: 0x78523E0 Offset: 0x78523E0 VA: 0x78523E0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, object>.Select<ulong>
	|
	|-RVA: 0x78524F0 Offset: 0x78524F0 VA: 0x78524F0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, uint>, uint>.Select<object>
	|
	|-RVA: 0x7852600 Offset: 0x7852600 VA: 0x7852600
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, uint>, uint>.Select<uint>
	|
	|-RVA: 0x7852710 Offset: 0x7852710 VA: 0x7852710
	|-Enumerable.WhereSelectArrayIterator<byte, object>.Select<byte>
	|
	|-RVA: 0x7852820 Offset: 0x7852820 VA: 0x7852820
	|-Enumerable.WhereSelectArrayIterator<byte, object>.Select<int>
	|
	|-RVA: 0x7852930 Offset: 0x7852930 VA: 0x7852930
	|-Enumerable.WhereSelectArrayIterator<byte, object>.Select<long>
	|
	|-RVA: 0x7852A40 Offset: 0x7852A40 VA: 0x7852A40
	|-Enumerable.WhereSelectArrayIterator<byte, object>.Select<object>
	|
	|-RVA: 0x7852B50 Offset: 0x7852B50 VA: 0x7852B50
	|-Enumerable.WhereSelectArrayIterator<byte, object>.Select<sbyte>
	|
	|-RVA: 0x7852C60 Offset: 0x7852C60 VA: 0x7852C60
	|-Enumerable.WhereSelectArrayIterator<byte, object>.Select<float>
	|
	|-RVA: 0x7852D70 Offset: 0x7852D70 VA: 0x7852D70
	|-Enumerable.WhereSelectArrayIterator<byte, object>.Select<uint>
	|
	|-RVA: 0x7852E80 Offset: 0x7852E80 VA: 0x7852E80
	|-Enumerable.WhereSelectArrayIterator<byte, object>.Select<ulong>
	|
	|-RVA: 0x7852F90 Offset: 0x7852F90 VA: 0x7852F90
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<byte>
	|
	|-RVA: 0x78530A0 Offset: 0x78530A0 VA: 0x78530A0
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<int>
	|
	|-RVA: 0x78531B0 Offset: 0x78531B0 VA: 0x78531B0
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<long>
	|
	|-RVA: 0x78532C0 Offset: 0x78532C0 VA: 0x78532C0
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<object>
	|
	|-RVA: 0x78533D0 Offset: 0x78533D0 VA: 0x78533D0
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<sbyte>
	|
	|-RVA: 0x78534E0 Offset: 0x78534E0 VA: 0x78534E0
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<float>
	|
	|-RVA: 0x78535F0 Offset: 0x78535F0 VA: 0x78535F0
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<uint>
	|
	|-RVA: 0x7853700 Offset: 0x7853700 VA: 0x7853700
	|-Enumerable.WhereSelectArrayIterator<int, object>.Select<ulong>
	|
	|-RVA: 0x7853810 Offset: 0x7853810 VA: 0x7853810
	|-Enumerable.WhereSelectArrayIterator<long, object>.Select<byte>
	|
	|-RVA: 0x7853920 Offset: 0x7853920 VA: 0x7853920
	|-Enumerable.WhereSelectArrayIterator<long, object>.Select<int>
	|
	|-RVA: 0x7853A30 Offset: 0x7853A30 VA: 0x7853A30
	|-Enumerable.WhereSelectArrayIterator<long, object>.Select<long>
	|
	|-RVA: 0x7853B40 Offset: 0x7853B40 VA: 0x7853B40
	|-Enumerable.WhereSelectArrayIterator<long, object>.Select<object>
	|
	|-RVA: 0x7853C50 Offset: 0x7853C50 VA: 0x7853C50
	|-Enumerable.WhereSelectArrayIterator<long, object>.Select<sbyte>
	|
	|-RVA: 0x7853D60 Offset: 0x7853D60 VA: 0x7853D60
	|-Enumerable.WhereSelectArrayIterator<long, object>.Select<float>
	|
	|-RVA: 0x7853E70 Offset: 0x7853E70 VA: 0x7853E70
	|-Enumerable.WhereSelectArrayIterator<long, object>.Select<uint>
	|
	|-RVA: 0x7853F80 Offset: 0x7853F80 VA: 0x7853F80
	|-Enumerable.WhereSelectArrayIterator<long, object>.Select<ulong>
	|
	|-RVA: 0x7854090 Offset: 0x7854090 VA: 0x7854090
	|-Enumerable.WhereSelectArrayIterator<object, byte>.Select<object>
	|
	|-RVA: 0x78541A0 Offset: 0x78541A0 VA: 0x78541A0
	|-Enumerable.WhereSelectArrayIterator<object, int>.Select<object>
	|
	|-RVA: 0x78542B0 Offset: 0x78542B0 VA: 0x78542B0
	|-Enumerable.WhereSelectArrayIterator<object, long>.Select<object>
	|
	|-RVA: 0x78543C0 Offset: 0x78543C0 VA: 0x78543C0
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<byte>
	|
	|-RVA: 0x78544D0 Offset: 0x78544D0 VA: 0x78544D0
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<int>
	|
	|-RVA: 0x78545E0 Offset: 0x78545E0 VA: 0x78545E0
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<long>
	|
	|-RVA: 0x78546F0 Offset: 0x78546F0 VA: 0x78546F0
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<object>
	|
	|-RVA: 0x7854800 Offset: 0x7854800 VA: 0x7854800
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<sbyte>
	|
	|-RVA: 0x7854910 Offset: 0x7854910 VA: 0x7854910
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<float>
	|
	|-RVA: 0x7854A20 Offset: 0x7854A20 VA: 0x7854A20
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<uint>
	|
	|-RVA: 0x7854B30 Offset: 0x7854B30 VA: 0x7854B30
	|-Enumerable.WhereSelectArrayIterator<object, object>.Select<ulong>
	|
	|-RVA: 0x7854C40 Offset: 0x7854C40 VA: 0x7854C40
	|-Enumerable.WhereSelectArrayIterator<object, float>.Select<float>
	|
	|-RVA: 0x7854D50 Offset: 0x7854D50 VA: 0x7854D50
	|-Enumerable.WhereSelectArrayIterator<object, uint>.Select<object>
	|
	|-RVA: 0x7854E60 Offset: 0x7854E60 VA: 0x7854E60
	|-Enumerable.WhereSelectArrayIterator<object, uint>.Select<uint>
	|
	|-RVA: 0x7854F70 Offset: 0x7854F70 VA: 0x7854F70
	|-Enumerable.WhereSelectArrayIterator<float, float>.Select<float>
	|
	|-RVA: 0x7855080 Offset: 0x7855080 VA: 0x7855080
	|-Enumerable.WhereSelectArrayIterator<uint, object>.Select<byte>
	|
	|-RVA: 0x7855190 Offset: 0x7855190 VA: 0x7855190
	|-Enumerable.WhereSelectArrayIterator<uint, object>.Select<int>
	|
	|-RVA: 0x78552A0 Offset: 0x78552A0 VA: 0x78552A0
	|-Enumerable.WhereSelectArrayIterator<uint, object>.Select<long>
	|
	|-RVA: 0x78553B0 Offset: 0x78553B0 VA: 0x78553B0
	|-Enumerable.WhereSelectArrayIterator<uint, object>.Select<object>
	|
	|-RVA: 0x78554C0 Offset: 0x78554C0 VA: 0x78554C0
	|-Enumerable.WhereSelectArrayIterator<uint, object>.Select<sbyte>
	|
	|-RVA: 0x78555D0 Offset: 0x78555D0 VA: 0x78555D0
	|-Enumerable.WhereSelectArrayIterator<uint, object>.Select<float>
	|
	|-RVA: 0x78556E0 Offset: 0x78556E0 VA: 0x78556E0
	|-Enumerable.WhereSelectArrayIterator<uint, object>.Select<uint>
	|
	|-RVA: 0x78557F0 Offset: 0x78557F0 VA: 0x78557F0
	|-Enumerable.WhereSelectArrayIterator<uint, object>.Select<ulong>
	|
	|-RVA: 0x7855900 Offset: 0x7855900 VA: 0x7855900
	|-Enumerable.WhereSelectArrayIterator<uint, uint>.Select<object>
	|
	|-RVA: 0x7855A10 Offset: 0x7855A10 VA: 0x7855A10
	|-Enumerable.WhereSelectArrayIterator<uint, uint>.Select<uint>
	|
	|-RVA: 0x7855B20 Offset: 0x7855B20 VA: 0x7855B20
	|-Enumerable.WhereSelectArrayIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Select<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public override IEnumerable<TResult> Where(Func<TResult, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87752C4 Offset: 0x87752C4 VA: 0x87752C4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, byte>.Where
	|
	|-RVA: 0x8775690 Offset: 0x8775690 VA: 0x8775690
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, int>.Where
	|
	|-RVA: 0x8775A5C Offset: 0x8775A5C VA: 0x8775A5C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, long>.Where
	|
	|-RVA: 0x8775E34 Offset: 0x8775E34 VA: 0x8775E34
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Where
	|
	|-RVA: 0x8776200 Offset: 0x8776200 VA: 0x8776200
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, sbyte>.Where
	|
	|-RVA: 0x87765CC Offset: 0x87765CC VA: 0x87765CC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, float>.Where
	|
	|-RVA: 0x8776998 Offset: 0x8776998 VA: 0x8776998
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, uint>.Where
	|
	|-RVA: 0x8776D64 Offset: 0x8776D64 VA: 0x8776D64
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<HMGPJFPFGNN, object>, ulong>.Where
	|
	|-RVA: 0x8777124 Offset: 0x8777124 VA: 0x8777124
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, bool>.Where
	|
	|-RVA: 0x87774E4 Offset: 0x87774E4 VA: 0x87774E4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, byte>.Where
	|
	|-RVA: 0x87778A4 Offset: 0x87778A4 VA: 0x87778A4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, int>.Where
	|
	|-RVA: 0x8777C64 Offset: 0x8777C64 VA: 0x8777C64
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, long>.Where
	|
	|-RVA: 0x8778030 Offset: 0x8778030 VA: 0x8778030
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, object>.Where
	|
	|-RVA: 0x87783F0 Offset: 0x87783F0 VA: 0x87783F0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, sbyte>.Where
	|
	|-RVA: 0x87787B0 Offset: 0x87787B0 VA: 0x87787B0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, float>.Where
	|
	|-RVA: 0x8778B70 Offset: 0x8778B70 VA: 0x8778B70
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, uint>.Where
	|
	|-RVA: 0x8778F30 Offset: 0x8778F30 VA: 0x8778F30
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<object, object>, ulong>.Where
	|
	|-RVA: 0x87792F0 Offset: 0x87792F0 VA: 0x87792F0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, byte>.Where
	|
	|-RVA: 0x87796B0 Offset: 0x87796B0 VA: 0x87796B0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, int>.Where
	|
	|-RVA: 0x8779A70 Offset: 0x8779A70 VA: 0x8779A70
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, long>.Where
	|
	|-RVA: 0x8779E3C Offset: 0x8779E3C VA: 0x8779E3C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, object>.Where
	|
	|-RVA: 0x877A1FC Offset: 0x877A1FC VA: 0x877A1FC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, sbyte>.Where
	|
	|-RVA: 0x877A5BC Offset: 0x877A5BC VA: 0x877A5BC
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, float>.Where
	|
	|-RVA: 0x877A97C Offset: 0x877A97C VA: 0x877A97C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, uint>.Where
	|
	|-RVA: 0x877AD3C Offset: 0x877AD3C VA: 0x877AD3C
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, object>, ulong>.Where
	|
	|-RVA: 0x877B0F4 Offset: 0x877B0F4 VA: 0x877B0F4
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, uint>, object>.Where
	|
	|-RVA: 0x877B4A0 Offset: 0x877B4A0 VA: 0x877B4A0
	|-Enumerable.WhereSelectArrayIterator<KeyValuePair<uint, uint>, uint>.Where
	|
	|-RVA: 0x877B84C Offset: 0x877B84C VA: 0x877B84C
	|-Enumerable.WhereSelectArrayIterator<byte, byte>.Where
	|
	|-RVA: 0x877BBF8 Offset: 0x877BBF8 VA: 0x877BBF8
	|-Enumerable.WhereSelectArrayIterator<byte, int>.Where
	|
	|-RVA: 0x877BFA4 Offset: 0x877BFA4 VA: 0x877BFA4
	|-Enumerable.WhereSelectArrayIterator<byte, long>.Where
	|
	|-RVA: 0x877C35C Offset: 0x877C35C VA: 0x877C35C
	|-Enumerable.WhereSelectArrayIterator<byte, object>.Where
	|
	|-RVA: 0x877C708 Offset: 0x877C708 VA: 0x877C708
	|-Enumerable.WhereSelectArrayIterator<byte, sbyte>.Where
	|
	|-RVA: 0x877CAB4 Offset: 0x877CAB4 VA: 0x877CAB4
	|-Enumerable.WhereSelectArrayIterator<byte, float>.Where
	|
	|-RVA: 0x877CE60 Offset: 0x877CE60 VA: 0x877CE60
	|-Enumerable.WhereSelectArrayIterator<byte, uint>.Where
	|
	|-RVA: 0x877D20C Offset: 0x877D20C VA: 0x877D20C
	|-Enumerable.WhereSelectArrayIterator<byte, ulong>.Where
	|
	|-RVA: 0x877D5B8 Offset: 0x877D5B8 VA: 0x877D5B8
	|-Enumerable.WhereSelectArrayIterator<int, byte>.Where
	|
	|-RVA: 0x877D964 Offset: 0x877D964 VA: 0x877D964
	|-Enumerable.WhereSelectArrayIterator<int, int>.Where
	|
	|-RVA: 0x877DD10 Offset: 0x877DD10 VA: 0x877DD10
	|-Enumerable.WhereSelectArrayIterator<int, long>.Where
	|
	|-RVA: 0x877E0C8 Offset: 0x877E0C8 VA: 0x877E0C8
	|-Enumerable.WhereSelectArrayIterator<int, object>.Where
	|
	|-RVA: 0x877E474 Offset: 0x877E474 VA: 0x877E474
	|-Enumerable.WhereSelectArrayIterator<int, sbyte>.Where
	|
	|-RVA: 0x877E820 Offset: 0x877E820 VA: 0x877E820
	|-Enumerable.WhereSelectArrayIterator<int, float>.Where
	|
	|-RVA: 0x877EBCC Offset: 0x877EBCC VA: 0x877EBCC
	|-Enumerable.WhereSelectArrayIterator<int, uint>.Where
	|
	|-RVA: 0x877EF78 Offset: 0x877EF78 VA: 0x877EF78
	|-Enumerable.WhereSelectArrayIterator<int, ulong>.Where
	|
	|-RVA: 0x877F324 Offset: 0x877F324 VA: 0x877F324
	|-Enumerable.WhereSelectArrayIterator<long, byte>.Where
	|
	|-RVA: 0x877F6D0 Offset: 0x877F6D0 VA: 0x877F6D0
	|-Enumerable.WhereSelectArrayIterator<long, int>.Where
	|
	|-RVA: 0x877FA7C Offset: 0x877FA7C VA: 0x877FA7C
	|-Enumerable.WhereSelectArrayIterator<long, long>.Where
	|
	|-RVA: 0x877FE34 Offset: 0x877FE34 VA: 0x877FE34
	|-Enumerable.WhereSelectArrayIterator<long, object>.Where
	|
	|-RVA: 0x87801E0 Offset: 0x87801E0 VA: 0x87801E0
	|-Enumerable.WhereSelectArrayIterator<long, sbyte>.Where
	|
	|-RVA: 0x878058C Offset: 0x878058C VA: 0x878058C
	|-Enumerable.WhereSelectArrayIterator<long, float>.Where
	|
	|-RVA: 0x8780938 Offset: 0x8780938 VA: 0x8780938
	|-Enumerable.WhereSelectArrayIterator<long, uint>.Where
	|
	|-RVA: 0x8780CE4 Offset: 0x8780CE4 VA: 0x8780CE4
	|-Enumerable.WhereSelectArrayIterator<long, ulong>.Where
	|
	|-RVA: 0x8781090 Offset: 0x8781090 VA: 0x8781090
	|-Enumerable.WhereSelectArrayIterator<object, byte>.Where
	|
	|-RVA: 0x878143C Offset: 0x878143C VA: 0x878143C
	|-Enumerable.WhereSelectArrayIterator<object, int>.Where
	|
	|-RVA: 0x87817E8 Offset: 0x87817E8 VA: 0x87817E8
	|-Enumerable.WhereSelectArrayIterator<object, long>.Where
	|
	|-RVA: 0x8781BA0 Offset: 0x8781BA0 VA: 0x8781BA0
	|-Enumerable.WhereSelectArrayIterator<object, object>.Where
	|
	|-RVA: 0x8781F4C Offset: 0x8781F4C VA: 0x8781F4C
	|-Enumerable.WhereSelectArrayIterator<object, sbyte>.Where
	|
	|-RVA: 0x87822F8 Offset: 0x87822F8 VA: 0x87822F8
	|-Enumerable.WhereSelectArrayIterator<object, float>.Where
	|
	|-RVA: 0x87826A4 Offset: 0x87826A4 VA: 0x87826A4
	|-Enumerable.WhereSelectArrayIterator<object, uint>.Where
	|
	|-RVA: 0x8782A50 Offset: 0x8782A50 VA: 0x8782A50
	|-Enumerable.WhereSelectArrayIterator<object, ulong>.Where
	|
	|-RVA: 0x8782E08 Offset: 0x8782E08 VA: 0x8782E08
	|-Enumerable.WhereSelectArrayIterator<float, float>.Where
	|
	|-RVA: 0x87831B4 Offset: 0x87831B4 VA: 0x87831B4
	|-Enumerable.WhereSelectArrayIterator<uint, byte>.Where
	|
	|-RVA: 0x8783560 Offset: 0x8783560 VA: 0x8783560
	|-Enumerable.WhereSelectArrayIterator<uint, int>.Where
	|
	|-RVA: 0x878390C Offset: 0x878390C VA: 0x878390C
	|-Enumerable.WhereSelectArrayIterator<uint, long>.Where
	|
	|-RVA: 0x8783CC4 Offset: 0x8783CC4 VA: 0x8783CC4
	|-Enumerable.WhereSelectArrayIterator<uint, object>.Where
	|
	|-RVA: 0x8784070 Offset: 0x8784070 VA: 0x8784070
	|-Enumerable.WhereSelectArrayIterator<uint, sbyte>.Where
	|
	|-RVA: 0x878441C Offset: 0x878441C VA: 0x878441C
	|-Enumerable.WhereSelectArrayIterator<uint, float>.Where
	|
	|-RVA: 0x87847C8 Offset: 0x87847C8 VA: 0x87847C8
	|-Enumerable.WhereSelectArrayIterator<uint, uint>.Where
	|
	|-RVA: 0x8784B74 Offset: 0x8784B74 VA: 0x8784B74
	|-Enumerable.WhereSelectArrayIterator<uint, ulong>.Where
	|
	|-RVA: 0x87854EC Offset: 0x87854EC VA: 0x87854EC
	|-Enumerable.WhereSelectArrayIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Where
	*/
}

// Dll : System.Core.dll
// Namespace: 
private class WhereSelectListIterator<TSource, TResult> : Enumerable.Iterator<TResult> // TypeDefIndex: 43868
{

	// Fields
	private List<TSource> source; // 0x0
	private Func<TSource, bool> predicate; // 0x0
	private Func<TSource, TResult> selector; // 0x0
	private List.Enumerator<TSource> enumerator; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(List<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87A33E8 Offset: 0x87A33E8 VA: 0x87A33E8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, byte>..ctor
	|
	|-RVA: 0x87A37F0 Offset: 0x87A37F0 VA: 0x87A37F0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, int>..ctor
	|
	|-RVA: 0x87A3BF8 Offset: 0x87A3BF8 VA: 0x87A3BF8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, long>..ctor
	|
	|-RVA: 0x87A4000 Offset: 0x87A4000 VA: 0x87A4000
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, object>..ctor
	|
	|-RVA: 0x87A4414 Offset: 0x87A4414 VA: 0x87A4414
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, sbyte>..ctor
	|
	|-RVA: 0x87A481C Offset: 0x87A481C VA: 0x87A481C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, float>..ctor
	|
	|-RVA: 0x87A4C24 Offset: 0x87A4C24 VA: 0x87A4C24
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, uint>..ctor
	|
	|-RVA: 0x87A502C Offset: 0x87A502C VA: 0x87A502C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, ulong>..ctor
	|
	|-RVA: 0x87A5434 Offset: 0x87A5434 VA: 0x87A5434
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, bool>..ctor
	|
	|-RVA: 0x87A5824 Offset: 0x87A5824 VA: 0x87A5824
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, byte>..ctor
	|
	|-RVA: 0x87A5C14 Offset: 0x87A5C14 VA: 0x87A5C14
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, int>..ctor
	|
	|-RVA: 0x87A6004 Offset: 0x87A6004 VA: 0x87A6004
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, long>..ctor
	|
	|-RVA: 0x87A63F4 Offset: 0x87A63F4 VA: 0x87A63F4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x87A67F0 Offset: 0x87A67F0 VA: 0x87A67F0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, sbyte>..ctor
	|
	|-RVA: 0x87A6BE0 Offset: 0x87A6BE0 VA: 0x87A6BE0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, float>..ctor
	|
	|-RVA: 0x87A6FD0 Offset: 0x87A6FD0 VA: 0x87A6FD0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, uint>..ctor
	|
	|-RVA: 0x87A73C0 Offset: 0x87A73C0 VA: 0x87A73C0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, ulong>..ctor
	|
	|-RVA: 0x87A77B0 Offset: 0x87A77B0 VA: 0x87A77B0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, byte>..ctor
	|
	|-RVA: 0x87A7BA0 Offset: 0x87A7BA0 VA: 0x87A7BA0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, int>..ctor
	|
	|-RVA: 0x87A7F90 Offset: 0x87A7F90 VA: 0x87A7F90
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, long>..ctor
	|
	|-RVA: 0x87A8380 Offset: 0x87A8380 VA: 0x87A8380
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, object>..ctor
	|
	|-RVA: 0x87A877C Offset: 0x87A877C VA: 0x87A877C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, sbyte>..ctor
	|
	|-RVA: 0x87A8B6C Offset: 0x87A8B6C VA: 0x87A8B6C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, float>..ctor
	|
	|-RVA: 0x87A8F5C Offset: 0x87A8F5C VA: 0x87A8F5C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, uint>..ctor
	|
	|-RVA: 0x87A934C Offset: 0x87A934C VA: 0x87A934C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, ulong>..ctor
	|
	|-RVA: 0x87A973C Offset: 0x87A973C VA: 0x87A973C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, uint>, object>..ctor
	|
	|-RVA: 0x87A9B28 Offset: 0x87A9B28 VA: 0x87A9B28
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, uint>, uint>..ctor
	|
	|-RVA: 0x87A9F08 Offset: 0x87A9F08 VA: 0x87A9F08
	|-Enumerable.WhereSelectListIterator<byte, byte>..ctor
	|
	|-RVA: 0x87AA2E8 Offset: 0x87AA2E8 VA: 0x87AA2E8
	|-Enumerable.WhereSelectListIterator<byte, int>..ctor
	|
	|-RVA: 0x87AA6C8 Offset: 0x87AA6C8 VA: 0x87AA6C8
	|-Enumerable.WhereSelectListIterator<byte, long>..ctor
	|
	|-RVA: 0x87AAAA8 Offset: 0x87AAAA8 VA: 0x87AAAA8
	|-Enumerable.WhereSelectListIterator<byte, object>..ctor
	|
	|-RVA: 0x87AAE94 Offset: 0x87AAE94 VA: 0x87AAE94
	|-Enumerable.WhereSelectListIterator<byte, sbyte>..ctor
	|
	|-RVA: 0x87AB274 Offset: 0x87AB274 VA: 0x87AB274
	|-Enumerable.WhereSelectListIterator<byte, float>..ctor
	|
	|-RVA: 0x87AB654 Offset: 0x87AB654 VA: 0x87AB654
	|-Enumerable.WhereSelectListIterator<byte, uint>..ctor
	|
	|-RVA: 0x87ABA34 Offset: 0x87ABA34 VA: 0x87ABA34
	|-Enumerable.WhereSelectListIterator<byte, ulong>..ctor
	|
	|-RVA: 0x87ABE14 Offset: 0x87ABE14 VA: 0x87ABE14
	|-Enumerable.WhereSelectListIterator<int, byte>..ctor
	|
	|-RVA: 0x87AC1F4 Offset: 0x87AC1F4 VA: 0x87AC1F4
	|-Enumerable.WhereSelectListIterator<int, int>..ctor
	|
	|-RVA: 0x87AC5D4 Offset: 0x87AC5D4 VA: 0x87AC5D4
	|-Enumerable.WhereSelectListIterator<int, long>..ctor
	|
	|-RVA: 0x87AC9B4 Offset: 0x87AC9B4 VA: 0x87AC9B4
	|-Enumerable.WhereSelectListIterator<int, object>..ctor
	|
	|-RVA: 0x87ACDA0 Offset: 0x87ACDA0 VA: 0x87ACDA0
	|-Enumerable.WhereSelectListIterator<int, sbyte>..ctor
	|
	|-RVA: 0x87AD180 Offset: 0x87AD180 VA: 0x87AD180
	|-Enumerable.WhereSelectListIterator<int, float>..ctor
	|
	|-RVA: 0x87AD560 Offset: 0x87AD560 VA: 0x87AD560
	|-Enumerable.WhereSelectListIterator<int, uint>..ctor
	|
	|-RVA: 0x87AD940 Offset: 0x87AD940 VA: 0x87AD940
	|-Enumerable.WhereSelectListIterator<int, ulong>..ctor
	|
	|-RVA: 0x87ADD20 Offset: 0x87ADD20 VA: 0x87ADD20
	|-Enumerable.WhereSelectListIterator<long, byte>..ctor
	|
	|-RVA: 0x87AE100 Offset: 0x87AE100 VA: 0x87AE100
	|-Enumerable.WhereSelectListIterator<long, int>..ctor
	|
	|-RVA: 0x87AE4E0 Offset: 0x87AE4E0 VA: 0x87AE4E0
	|-Enumerable.WhereSelectListIterator<long, long>..ctor
	|
	|-RVA: 0x87AE8C0 Offset: 0x87AE8C0 VA: 0x87AE8C0
	|-Enumerable.WhereSelectListIterator<long, object>..ctor
	|
	|-RVA: 0x87AECAC Offset: 0x87AECAC VA: 0x87AECAC
	|-Enumerable.WhereSelectListIterator<long, sbyte>..ctor
	|
	|-RVA: 0x87AF08C Offset: 0x87AF08C VA: 0x87AF08C
	|-Enumerable.WhereSelectListIterator<long, float>..ctor
	|
	|-RVA: 0x87AF46C Offset: 0x87AF46C VA: 0x87AF46C
	|-Enumerable.WhereSelectListIterator<long, uint>..ctor
	|
	|-RVA: 0x87AF84C Offset: 0x87AF84C VA: 0x87AF84C
	|-Enumerable.WhereSelectListIterator<long, ulong>..ctor
	|
	|-RVA: 0x87AFC2C Offset: 0x87AFC2C VA: 0x87AFC2C
	|-Enumerable.WhereSelectListIterator<object, byte>..ctor
	|
	|-RVA: 0x87B000C Offset: 0x87B000C VA: 0x87B000C
	|-Enumerable.WhereSelectListIterator<object, int>..ctor
	|
	|-RVA: 0x87B03EC Offset: 0x87B03EC VA: 0x87B03EC
	|-Enumerable.WhereSelectListIterator<object, long>..ctor
	|
	|-RVA: 0x87B07CC Offset: 0x87B07CC VA: 0x87B07CC
	|-Enumerable.WhereSelectListIterator<object, object>..ctor
	|
	|-RVA: 0x87B0BB8 Offset: 0x87B0BB8 VA: 0x87B0BB8
	|-Enumerable.WhereSelectListIterator<object, sbyte>..ctor
	|
	|-RVA: 0x87B0F98 Offset: 0x87B0F98 VA: 0x87B0F98
	|-Enumerable.WhereSelectListIterator<object, float>..ctor
	|
	|-RVA: 0x87B1378 Offset: 0x87B1378 VA: 0x87B1378
	|-Enumerable.WhereSelectListIterator<object, uint>..ctor
	|
	|-RVA: 0x87B1758 Offset: 0x87B1758 VA: 0x87B1758
	|-Enumerable.WhereSelectListIterator<object, ulong>..ctor
	|
	|-RVA: 0x87B1B38 Offset: 0x87B1B38 VA: 0x87B1B38
	|-Enumerable.WhereSelectListIterator<float, float>..ctor
	|
	|-RVA: 0x87B1F24 Offset: 0x87B1F24 VA: 0x87B1F24
	|-Enumerable.WhereSelectListIterator<uint, byte>..ctor
	|
	|-RVA: 0x87B2304 Offset: 0x87B2304 VA: 0x87B2304
	|-Enumerable.WhereSelectListIterator<uint, int>..ctor
	|
	|-RVA: 0x87B26E4 Offset: 0x87B26E4 VA: 0x87B26E4
	|-Enumerable.WhereSelectListIterator<uint, long>..ctor
	|
	|-RVA: 0x87B2AC4 Offset: 0x87B2AC4 VA: 0x87B2AC4
	|-Enumerable.WhereSelectListIterator<uint, object>..ctor
	|
	|-RVA: 0x87B2EB0 Offset: 0x87B2EB0 VA: 0x87B2EB0
	|-Enumerable.WhereSelectListIterator<uint, sbyte>..ctor
	|
	|-RVA: 0x87B3290 Offset: 0x87B3290 VA: 0x87B3290
	|-Enumerable.WhereSelectListIterator<uint, float>..ctor
	|
	|-RVA: 0x87B3670 Offset: 0x87B3670 VA: 0x87B3670
	|-Enumerable.WhereSelectListIterator<uint, uint>..ctor
	|
	|-RVA: 0x87B3A50 Offset: 0x87B3A50 VA: 0x87B3A50
	|-Enumerable.WhereSelectListIterator<uint, ulong>..ctor
	|
	|-RVA: 0x87B3E30 Offset: 0x87B3E30 VA: 0x87B3E30
	|-Enumerable.WhereSelectListIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public override Enumerable.Iterator<TResult> Clone() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87A3468 Offset: 0x87A3468 VA: 0x87A3468
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, byte>.Clone
	|
	|-RVA: 0x87A3870 Offset: 0x87A3870 VA: 0x87A3870
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, int>.Clone
	|
	|-RVA: 0x87A3C78 Offset: 0x87A3C78 VA: 0x87A3C78
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, long>.Clone
	|
	|-RVA: 0x87A4080 Offset: 0x87A4080 VA: 0x87A4080
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Clone
	|
	|-RVA: 0x87A4494 Offset: 0x87A4494 VA: 0x87A4494
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, sbyte>.Clone
	|
	|-RVA: 0x87A489C Offset: 0x87A489C VA: 0x87A489C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, float>.Clone
	|
	|-RVA: 0x87A4CA4 Offset: 0x87A4CA4 VA: 0x87A4CA4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, uint>.Clone
	|
	|-RVA: 0x87A50AC Offset: 0x87A50AC VA: 0x87A50AC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, ulong>.Clone
	|
	|-RVA: 0x87A54B4 Offset: 0x87A54B4 VA: 0x87A54B4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, bool>.Clone
	|
	|-RVA: 0x87A58A4 Offset: 0x87A58A4 VA: 0x87A58A4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, byte>.Clone
	|
	|-RVA: 0x87A5C94 Offset: 0x87A5C94 VA: 0x87A5C94
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, int>.Clone
	|
	|-RVA: 0x87A6084 Offset: 0x87A6084 VA: 0x87A6084
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, long>.Clone
	|
	|-RVA: 0x87A6474 Offset: 0x87A6474 VA: 0x87A6474
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Clone
	|
	|-RVA: 0x87A6870 Offset: 0x87A6870 VA: 0x87A6870
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, sbyte>.Clone
	|
	|-RVA: 0x87A6C60 Offset: 0x87A6C60 VA: 0x87A6C60
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, float>.Clone
	|
	|-RVA: 0x87A7050 Offset: 0x87A7050 VA: 0x87A7050
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, uint>.Clone
	|
	|-RVA: 0x87A7440 Offset: 0x87A7440 VA: 0x87A7440
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, ulong>.Clone
	|
	|-RVA: 0x87A7830 Offset: 0x87A7830 VA: 0x87A7830
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, byte>.Clone
	|
	|-RVA: 0x87A7C20 Offset: 0x87A7C20 VA: 0x87A7C20
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, int>.Clone
	|
	|-RVA: 0x87A8010 Offset: 0x87A8010 VA: 0x87A8010
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, long>.Clone
	|
	|-RVA: 0x87A8400 Offset: 0x87A8400 VA: 0x87A8400
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, object>.Clone
	|
	|-RVA: 0x87A87FC Offset: 0x87A87FC VA: 0x87A87FC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, sbyte>.Clone
	|
	|-RVA: 0x87A8BEC Offset: 0x87A8BEC VA: 0x87A8BEC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, float>.Clone
	|
	|-RVA: 0x87A8FDC Offset: 0x87A8FDC VA: 0x87A8FDC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, uint>.Clone
	|
	|-RVA: 0x87A93CC Offset: 0x87A93CC VA: 0x87A93CC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, ulong>.Clone
	|
	|-RVA: 0x87A97BC Offset: 0x87A97BC VA: 0x87A97BC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, uint>, object>.Clone
	|
	|-RVA: 0x87A9BA8 Offset: 0x87A9BA8 VA: 0x87A9BA8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, uint>, uint>.Clone
	|
	|-RVA: 0x87A9F88 Offset: 0x87A9F88 VA: 0x87A9F88
	|-Enumerable.WhereSelectListIterator<byte, byte>.Clone
	|
	|-RVA: 0x87AA368 Offset: 0x87AA368 VA: 0x87AA368
	|-Enumerable.WhereSelectListIterator<byte, int>.Clone
	|
	|-RVA: 0x87AA748 Offset: 0x87AA748 VA: 0x87AA748
	|-Enumerable.WhereSelectListIterator<byte, long>.Clone
	|
	|-RVA: 0x87AAB28 Offset: 0x87AAB28 VA: 0x87AAB28
	|-Enumerable.WhereSelectListIterator<byte, object>.Clone
	|
	|-RVA: 0x87AAF14 Offset: 0x87AAF14 VA: 0x87AAF14
	|-Enumerable.WhereSelectListIterator<byte, sbyte>.Clone
	|
	|-RVA: 0x87AB2F4 Offset: 0x87AB2F4 VA: 0x87AB2F4
	|-Enumerable.WhereSelectListIterator<byte, float>.Clone
	|
	|-RVA: 0x87AB6D4 Offset: 0x87AB6D4 VA: 0x87AB6D4
	|-Enumerable.WhereSelectListIterator<byte, uint>.Clone
	|
	|-RVA: 0x87ABAB4 Offset: 0x87ABAB4 VA: 0x87ABAB4
	|-Enumerable.WhereSelectListIterator<byte, ulong>.Clone
	|
	|-RVA: 0x87ABE94 Offset: 0x87ABE94 VA: 0x87ABE94
	|-Enumerable.WhereSelectListIterator<int, byte>.Clone
	|
	|-RVA: 0x87AC274 Offset: 0x87AC274 VA: 0x87AC274
	|-Enumerable.WhereSelectListIterator<int, int>.Clone
	|
	|-RVA: 0x87AC654 Offset: 0x87AC654 VA: 0x87AC654
	|-Enumerable.WhereSelectListIterator<int, long>.Clone
	|
	|-RVA: 0x87ACA34 Offset: 0x87ACA34 VA: 0x87ACA34
	|-Enumerable.WhereSelectListIterator<int, object>.Clone
	|
	|-RVA: 0x87ACE20 Offset: 0x87ACE20 VA: 0x87ACE20
	|-Enumerable.WhereSelectListIterator<int, sbyte>.Clone
	|
	|-RVA: 0x87AD200 Offset: 0x87AD200 VA: 0x87AD200
	|-Enumerable.WhereSelectListIterator<int, float>.Clone
	|
	|-RVA: 0x87AD5E0 Offset: 0x87AD5E0 VA: 0x87AD5E0
	|-Enumerable.WhereSelectListIterator<int, uint>.Clone
	|
	|-RVA: 0x87AD9C0 Offset: 0x87AD9C0 VA: 0x87AD9C0
	|-Enumerable.WhereSelectListIterator<int, ulong>.Clone
	|
	|-RVA: 0x87ADDA0 Offset: 0x87ADDA0 VA: 0x87ADDA0
	|-Enumerable.WhereSelectListIterator<long, byte>.Clone
	|
	|-RVA: 0x87AE180 Offset: 0x87AE180 VA: 0x87AE180
	|-Enumerable.WhereSelectListIterator<long, int>.Clone
	|
	|-RVA: 0x87AE560 Offset: 0x87AE560 VA: 0x87AE560
	|-Enumerable.WhereSelectListIterator<long, long>.Clone
	|
	|-RVA: 0x87AE940 Offset: 0x87AE940 VA: 0x87AE940
	|-Enumerable.WhereSelectListIterator<long, object>.Clone
	|
	|-RVA: 0x87AED2C Offset: 0x87AED2C VA: 0x87AED2C
	|-Enumerable.WhereSelectListIterator<long, sbyte>.Clone
	|
	|-RVA: 0x87AF10C Offset: 0x87AF10C VA: 0x87AF10C
	|-Enumerable.WhereSelectListIterator<long, float>.Clone
	|
	|-RVA: 0x87AF4EC Offset: 0x87AF4EC VA: 0x87AF4EC
	|-Enumerable.WhereSelectListIterator<long, uint>.Clone
	|
	|-RVA: 0x87AF8CC Offset: 0x87AF8CC VA: 0x87AF8CC
	|-Enumerable.WhereSelectListIterator<long, ulong>.Clone
	|
	|-RVA: 0x87AFCAC Offset: 0x87AFCAC VA: 0x87AFCAC
	|-Enumerable.WhereSelectListIterator<object, byte>.Clone
	|
	|-RVA: 0x87B008C Offset: 0x87B008C VA: 0x87B008C
	|-Enumerable.WhereSelectListIterator<object, int>.Clone
	|
	|-RVA: 0x87B046C Offset: 0x87B046C VA: 0x87B046C
	|-Enumerable.WhereSelectListIterator<object, long>.Clone
	|
	|-RVA: 0x87B084C Offset: 0x87B084C VA: 0x87B084C
	|-Enumerable.WhereSelectListIterator<object, object>.Clone
	|
	|-RVA: 0x87B0C38 Offset: 0x87B0C38 VA: 0x87B0C38
	|-Enumerable.WhereSelectListIterator<object, sbyte>.Clone
	|
	|-RVA: 0x87B1018 Offset: 0x87B1018 VA: 0x87B1018
	|-Enumerable.WhereSelectListIterator<object, float>.Clone
	|
	|-RVA: 0x87B13F8 Offset: 0x87B13F8 VA: 0x87B13F8
	|-Enumerable.WhereSelectListIterator<object, uint>.Clone
	|
	|-RVA: 0x87B17D8 Offset: 0x87B17D8 VA: 0x87B17D8
	|-Enumerable.WhereSelectListIterator<object, ulong>.Clone
	|
	|-RVA: 0x87B1BB8 Offset: 0x87B1BB8 VA: 0x87B1BB8
	|-Enumerable.WhereSelectListIterator<float, float>.Clone
	|
	|-RVA: 0x87B1FA4 Offset: 0x87B1FA4 VA: 0x87B1FA4
	|-Enumerable.WhereSelectListIterator<uint, byte>.Clone
	|
	|-RVA: 0x87B2384 Offset: 0x87B2384 VA: 0x87B2384
	|-Enumerable.WhereSelectListIterator<uint, int>.Clone
	|
	|-RVA: 0x87B2764 Offset: 0x87B2764 VA: 0x87B2764
	|-Enumerable.WhereSelectListIterator<uint, long>.Clone
	|
	|-RVA: 0x87B2B44 Offset: 0x87B2B44 VA: 0x87B2B44
	|-Enumerable.WhereSelectListIterator<uint, object>.Clone
	|
	|-RVA: 0x87B2F30 Offset: 0x87B2F30 VA: 0x87B2F30
	|-Enumerable.WhereSelectListIterator<uint, sbyte>.Clone
	|
	|-RVA: 0x87B3310 Offset: 0x87B3310 VA: 0x87B3310
	|-Enumerable.WhereSelectListIterator<uint, float>.Clone
	|
	|-RVA: 0x87B36F0 Offset: 0x87B36F0 VA: 0x87B36F0
	|-Enumerable.WhereSelectListIterator<uint, uint>.Clone
	|
	|-RVA: 0x87B3AD0 Offset: 0x87B3AD0 VA: 0x87B3AD0
	|-Enumerable.WhereSelectListIterator<uint, ulong>.Clone
	|
	|-RVA: 0x87B3FA8 Offset: 0x87B3FA8 VA: 0x87B3FA8
	|-Enumerable.WhereSelectListIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public override bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87A3580 Offset: 0x87A3580 VA: 0x87A3580
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, byte>.MoveNext
	|
	|-RVA: 0x87A3988 Offset: 0x87A3988 VA: 0x87A3988
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, int>.MoveNext
	|
	|-RVA: 0x87A3D90 Offset: 0x87A3D90 VA: 0x87A3D90
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, long>.MoveNext
	|
	|-RVA: 0x87A4198 Offset: 0x87A4198 VA: 0x87A4198
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.MoveNext
	|
	|-RVA: 0x87A45AC Offset: 0x87A45AC VA: 0x87A45AC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, sbyte>.MoveNext
	|
	|-RVA: 0x87A49B4 Offset: 0x87A49B4 VA: 0x87A49B4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, float>.MoveNext
	|
	|-RVA: 0x87A4DBC Offset: 0x87A4DBC VA: 0x87A4DBC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, uint>.MoveNext
	|
	|-RVA: 0x87A51C4 Offset: 0x87A51C4 VA: 0x87A51C4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, ulong>.MoveNext
	|
	|-RVA: 0x87A55CC Offset: 0x87A55CC VA: 0x87A55CC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, bool>.MoveNext
	|
	|-RVA: 0x87A59BC Offset: 0x87A59BC VA: 0x87A59BC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, byte>.MoveNext
	|
	|-RVA: 0x87A5DAC Offset: 0x87A5DAC VA: 0x87A5DAC
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, int>.MoveNext
	|
	|-RVA: 0x87A619C Offset: 0x87A619C VA: 0x87A619C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, long>.MoveNext
	|
	|-RVA: 0x87A658C Offset: 0x87A658C VA: 0x87A658C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.MoveNext
	|
	|-RVA: 0x87A6988 Offset: 0x87A6988 VA: 0x87A6988
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, sbyte>.MoveNext
	|
	|-RVA: 0x87A6D78 Offset: 0x87A6D78 VA: 0x87A6D78
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, float>.MoveNext
	|
	|-RVA: 0x87A7168 Offset: 0x87A7168 VA: 0x87A7168
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, uint>.MoveNext
	|
	|-RVA: 0x87A7558 Offset: 0x87A7558 VA: 0x87A7558
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, ulong>.MoveNext
	|
	|-RVA: 0x87A7948 Offset: 0x87A7948 VA: 0x87A7948
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, byte>.MoveNext
	|
	|-RVA: 0x87A7D38 Offset: 0x87A7D38 VA: 0x87A7D38
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, int>.MoveNext
	|
	|-RVA: 0x87A8128 Offset: 0x87A8128 VA: 0x87A8128
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, long>.MoveNext
	|
	|-RVA: 0x87A8518 Offset: 0x87A8518 VA: 0x87A8518
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, object>.MoveNext
	|
	|-RVA: 0x87A8914 Offset: 0x87A8914 VA: 0x87A8914
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, sbyte>.MoveNext
	|
	|-RVA: 0x87A8D04 Offset: 0x87A8D04 VA: 0x87A8D04
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, float>.MoveNext
	|
	|-RVA: 0x87A90F4 Offset: 0x87A90F4 VA: 0x87A90F4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, uint>.MoveNext
	|
	|-RVA: 0x87A94E4 Offset: 0x87A94E4 VA: 0x87A94E4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, ulong>.MoveNext
	|
	|-RVA: 0x87A98D4 Offset: 0x87A98D4 VA: 0x87A98D4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, uint>, object>.MoveNext
	|
	|-RVA: 0x87A9CC0 Offset: 0x87A9CC0 VA: 0x87A9CC0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, uint>, uint>.MoveNext
	|
	|-RVA: 0x87AA0A0 Offset: 0x87AA0A0 VA: 0x87AA0A0
	|-Enumerable.WhereSelectListIterator<byte, byte>.MoveNext
	|
	|-RVA: 0x87AA480 Offset: 0x87AA480 VA: 0x87AA480
	|-Enumerable.WhereSelectListIterator<byte, int>.MoveNext
	|
	|-RVA: 0x87AA860 Offset: 0x87AA860 VA: 0x87AA860
	|-Enumerable.WhereSelectListIterator<byte, long>.MoveNext
	|
	|-RVA: 0x87AAC40 Offset: 0x87AAC40 VA: 0x87AAC40
	|-Enumerable.WhereSelectListIterator<byte, object>.MoveNext
	|
	|-RVA: 0x87AB02C Offset: 0x87AB02C VA: 0x87AB02C
	|-Enumerable.WhereSelectListIterator<byte, sbyte>.MoveNext
	|
	|-RVA: 0x87AB40C Offset: 0x87AB40C VA: 0x87AB40C
	|-Enumerable.WhereSelectListIterator<byte, float>.MoveNext
	|
	|-RVA: 0x87AB7EC Offset: 0x87AB7EC VA: 0x87AB7EC
	|-Enumerable.WhereSelectListIterator<byte, uint>.MoveNext
	|
	|-RVA: 0x87ABBCC Offset: 0x87ABBCC VA: 0x87ABBCC
	|-Enumerable.WhereSelectListIterator<byte, ulong>.MoveNext
	|
	|-RVA: 0x87ABFAC Offset: 0x87ABFAC VA: 0x87ABFAC
	|-Enumerable.WhereSelectListIterator<int, byte>.MoveNext
	|
	|-RVA: 0x87AC38C Offset: 0x87AC38C VA: 0x87AC38C
	|-Enumerable.WhereSelectListIterator<int, int>.MoveNext
	|
	|-RVA: 0x87AC76C Offset: 0x87AC76C VA: 0x87AC76C
	|-Enumerable.WhereSelectListIterator<int, long>.MoveNext
	|
	|-RVA: 0x87ACB4C Offset: 0x87ACB4C VA: 0x87ACB4C
	|-Enumerable.WhereSelectListIterator<int, object>.MoveNext
	|
	|-RVA: 0x87ACF38 Offset: 0x87ACF38 VA: 0x87ACF38
	|-Enumerable.WhereSelectListIterator<int, sbyte>.MoveNext
	|
	|-RVA: 0x87AD318 Offset: 0x87AD318 VA: 0x87AD318
	|-Enumerable.WhereSelectListIterator<int, float>.MoveNext
	|
	|-RVA: 0x87AD6F8 Offset: 0x87AD6F8 VA: 0x87AD6F8
	|-Enumerable.WhereSelectListIterator<int, uint>.MoveNext
	|
	|-RVA: 0x87ADAD8 Offset: 0x87ADAD8 VA: 0x87ADAD8
	|-Enumerable.WhereSelectListIterator<int, ulong>.MoveNext
	|
	|-RVA: 0x87ADEB8 Offset: 0x87ADEB8 VA: 0x87ADEB8
	|-Enumerable.WhereSelectListIterator<long, byte>.MoveNext
	|
	|-RVA: 0x87AE298 Offset: 0x87AE298 VA: 0x87AE298
	|-Enumerable.WhereSelectListIterator<long, int>.MoveNext
	|
	|-RVA: 0x87AE678 Offset: 0x87AE678 VA: 0x87AE678
	|-Enumerable.WhereSelectListIterator<long, long>.MoveNext
	|
	|-RVA: 0x87AEA58 Offset: 0x87AEA58 VA: 0x87AEA58
	|-Enumerable.WhereSelectListIterator<long, object>.MoveNext
	|
	|-RVA: 0x87AEE44 Offset: 0x87AEE44 VA: 0x87AEE44
	|-Enumerable.WhereSelectListIterator<long, sbyte>.MoveNext
	|
	|-RVA: 0x87AF224 Offset: 0x87AF224 VA: 0x87AF224
	|-Enumerable.WhereSelectListIterator<long, float>.MoveNext
	|
	|-RVA: 0x87AF604 Offset: 0x87AF604 VA: 0x87AF604
	|-Enumerable.WhereSelectListIterator<long, uint>.MoveNext
	|
	|-RVA: 0x87AF9E4 Offset: 0x87AF9E4 VA: 0x87AF9E4
	|-Enumerable.WhereSelectListIterator<long, ulong>.MoveNext
	|
	|-RVA: 0x87AFDC4 Offset: 0x87AFDC4 VA: 0x87AFDC4
	|-Enumerable.WhereSelectListIterator<object, byte>.MoveNext
	|
	|-RVA: 0x87B01A4 Offset: 0x87B01A4 VA: 0x87B01A4
	|-Enumerable.WhereSelectListIterator<object, int>.MoveNext
	|
	|-RVA: 0x87B0584 Offset: 0x87B0584 VA: 0x87B0584
	|-Enumerable.WhereSelectListIterator<object, long>.MoveNext
	|
	|-RVA: 0x87B0964 Offset: 0x87B0964 VA: 0x87B0964
	|-Enumerable.WhereSelectListIterator<object, object>.MoveNext
	|
	|-RVA: 0x87B0D50 Offset: 0x87B0D50 VA: 0x87B0D50
	|-Enumerable.WhereSelectListIterator<object, sbyte>.MoveNext
	|
	|-RVA: 0x87B1130 Offset: 0x87B1130 VA: 0x87B1130
	|-Enumerable.WhereSelectListIterator<object, float>.MoveNext
	|
	|-RVA: 0x87B1510 Offset: 0x87B1510 VA: 0x87B1510
	|-Enumerable.WhereSelectListIterator<object, uint>.MoveNext
	|
	|-RVA: 0x87B18F0 Offset: 0x87B18F0 VA: 0x87B18F0
	|-Enumerable.WhereSelectListIterator<object, ulong>.MoveNext
	|
	|-RVA: 0x87B1CD0 Offset: 0x87B1CD0 VA: 0x87B1CD0
	|-Enumerable.WhereSelectListIterator<float, float>.MoveNext
	|
	|-RVA: 0x87B20BC Offset: 0x87B20BC VA: 0x87B20BC
	|-Enumerable.WhereSelectListIterator<uint, byte>.MoveNext
	|
	|-RVA: 0x87B249C Offset: 0x87B249C VA: 0x87B249C
	|-Enumerable.WhereSelectListIterator<uint, int>.MoveNext
	|
	|-RVA: 0x87B287C Offset: 0x87B287C VA: 0x87B287C
	|-Enumerable.WhereSelectListIterator<uint, long>.MoveNext
	|
	|-RVA: 0x87B2C5C Offset: 0x87B2C5C VA: 0x87B2C5C
	|-Enumerable.WhereSelectListIterator<uint, object>.MoveNext
	|
	|-RVA: 0x87B3048 Offset: 0x87B3048 VA: 0x87B3048
	|-Enumerable.WhereSelectListIterator<uint, sbyte>.MoveNext
	|
	|-RVA: 0x87B3428 Offset: 0x87B3428 VA: 0x87B3428
	|-Enumerable.WhereSelectListIterator<uint, float>.MoveNext
	|
	|-RVA: 0x87B3808 Offset: 0x87B3808 VA: 0x87B3808
	|-Enumerable.WhereSelectListIterator<uint, uint>.MoveNext
	|
	|-RVA: 0x87B3BE8 Offset: 0x87B3BE8 VA: 0x87B3BE8
	|-Enumerable.WhereSelectListIterator<uint, ulong>.MoveNext
	|
	|-RVA: 0x87B412C Offset: 0x87B412C VA: 0x87B412C
	|-Enumerable.WhereSelectListIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x785AEA8 Offset: 0x785AEA8 VA: 0x785AEA8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<byte>
	|
	|-RVA: 0x785AFB8 Offset: 0x785AFB8 VA: 0x785AFB8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<int>
	|
	|-RVA: 0x785B0C8 Offset: 0x785B0C8 VA: 0x785B0C8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<long>
	|
	|-RVA: 0x785B1D8 Offset: 0x785B1D8 VA: 0x785B1D8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<object>
	|
	|-RVA: 0x785B2E8 Offset: 0x785B2E8 VA: 0x785B2E8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<sbyte>
	|
	|-RVA: 0x785B3F8 Offset: 0x785B3F8 VA: 0x785B3F8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<float>
	|
	|-RVA: 0x785B508 Offset: 0x785B508 VA: 0x785B508
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<uint>
	|
	|-RVA: 0x785B618 Offset: 0x785B618 VA: 0x785B618
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Select<ulong>
	|
	|-RVA: 0x785B728 Offset: 0x785B728 VA: 0x785B728
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<byte>
	|
	|-RVA: 0x785B838 Offset: 0x785B838 VA: 0x785B838
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<int>
	|
	|-RVA: 0x785B948 Offset: 0x785B948 VA: 0x785B948
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<long>
	|
	|-RVA: 0x785BA58 Offset: 0x785BA58 VA: 0x785BA58
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<object>
	|
	|-RVA: 0x785BB68 Offset: 0x785BB68 VA: 0x785BB68
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<sbyte>
	|
	|-RVA: 0x785BC78 Offset: 0x785BC78 VA: 0x785BC78
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<float>
	|
	|-RVA: 0x785BD88 Offset: 0x785BD88 VA: 0x785BD88
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<uint>
	|
	|-RVA: 0x785BE98 Offset: 0x785BE98 VA: 0x785BE98
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Select<ulong>
	|
	|-RVA: 0x785BFA8 Offset: 0x785BFA8 VA: 0x785BFA8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, object>.Select<byte>
	|
	|-RVA: 0x785C0B8 Offset: 0x785C0B8 VA: 0x785C0B8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, object>.Select<int>
	|
	|-RVA: 0x785C1C8 Offset: 0x785C1C8 VA: 0x785C1C8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, object>.Select<long>
	|
	|-RVA: 0x785C2D8 Offset: 0x785C2D8 VA: 0x785C2D8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, object>.Select<object>
	|
	|-RVA: 0x785C3E8 Offset: 0x785C3E8 VA: 0x785C3E8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, object>.Select<sbyte>
	|
	|-RVA: 0x785C4F8 Offset: 0x785C4F8 VA: 0x785C4F8
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, object>.Select<float>
	|
	|-RVA: 0x785C608 Offset: 0x785C608 VA: 0x785C608
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, object>.Select<uint>
	|
	|-RVA: 0x785C718 Offset: 0x785C718 VA: 0x785C718
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, object>.Select<ulong>
	|
	|-RVA: 0x785C828 Offset: 0x785C828 VA: 0x785C828
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, uint>, uint>.Select<object>
	|
	|-RVA: 0x785C938 Offset: 0x785C938 VA: 0x785C938
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, uint>, uint>.Select<uint>
	|
	|-RVA: 0x785CA48 Offset: 0x785CA48 VA: 0x785CA48
	|-Enumerable.WhereSelectListIterator<byte, object>.Select<byte>
	|
	|-RVA: 0x785CB58 Offset: 0x785CB58 VA: 0x785CB58
	|-Enumerable.WhereSelectListIterator<byte, object>.Select<int>
	|
	|-RVA: 0x785CC68 Offset: 0x785CC68 VA: 0x785CC68
	|-Enumerable.WhereSelectListIterator<byte, object>.Select<long>
	|
	|-RVA: 0x785CD78 Offset: 0x785CD78 VA: 0x785CD78
	|-Enumerable.WhereSelectListIterator<byte, object>.Select<object>
	|
	|-RVA: 0x785CE88 Offset: 0x785CE88 VA: 0x785CE88
	|-Enumerable.WhereSelectListIterator<byte, object>.Select<sbyte>
	|
	|-RVA: 0x785CF98 Offset: 0x785CF98 VA: 0x785CF98
	|-Enumerable.WhereSelectListIterator<byte, object>.Select<float>
	|
	|-RVA: 0x785D0A8 Offset: 0x785D0A8 VA: 0x785D0A8
	|-Enumerable.WhereSelectListIterator<byte, object>.Select<uint>
	|
	|-RVA: 0x785D1B8 Offset: 0x785D1B8 VA: 0x785D1B8
	|-Enumerable.WhereSelectListIterator<byte, object>.Select<ulong>
	|
	|-RVA: 0x785D2C8 Offset: 0x785D2C8 VA: 0x785D2C8
	|-Enumerable.WhereSelectListIterator<int, object>.Select<byte>
	|
	|-RVA: 0x785D3D8 Offset: 0x785D3D8 VA: 0x785D3D8
	|-Enumerable.WhereSelectListIterator<int, object>.Select<int>
	|
	|-RVA: 0x785D4E8 Offset: 0x785D4E8 VA: 0x785D4E8
	|-Enumerable.WhereSelectListIterator<int, object>.Select<long>
	|
	|-RVA: 0x785D5F8 Offset: 0x785D5F8 VA: 0x785D5F8
	|-Enumerable.WhereSelectListIterator<int, object>.Select<object>
	|
	|-RVA: 0x785D708 Offset: 0x785D708 VA: 0x785D708
	|-Enumerable.WhereSelectListIterator<int, object>.Select<sbyte>
	|
	|-RVA: 0x785D818 Offset: 0x785D818 VA: 0x785D818
	|-Enumerable.WhereSelectListIterator<int, object>.Select<float>
	|
	|-RVA: 0x785D928 Offset: 0x785D928 VA: 0x785D928
	|-Enumerable.WhereSelectListIterator<int, object>.Select<uint>
	|
	|-RVA: 0x785DA38 Offset: 0x785DA38 VA: 0x785DA38
	|-Enumerable.WhereSelectListIterator<int, object>.Select<ulong>
	|
	|-RVA: 0x785DB48 Offset: 0x785DB48 VA: 0x785DB48
	|-Enumerable.WhereSelectListIterator<long, object>.Select<byte>
	|
	|-RVA: 0x785DC58 Offset: 0x785DC58 VA: 0x785DC58
	|-Enumerable.WhereSelectListIterator<long, object>.Select<int>
	|
	|-RVA: 0x785DD68 Offset: 0x785DD68 VA: 0x785DD68
	|-Enumerable.WhereSelectListIterator<long, object>.Select<long>
	|
	|-RVA: 0x785DE78 Offset: 0x785DE78 VA: 0x785DE78
	|-Enumerable.WhereSelectListIterator<long, object>.Select<object>
	|
	|-RVA: 0x785DF88 Offset: 0x785DF88 VA: 0x785DF88
	|-Enumerable.WhereSelectListIterator<long, object>.Select<sbyte>
	|
	|-RVA: 0x785E098 Offset: 0x785E098 VA: 0x785E098
	|-Enumerable.WhereSelectListIterator<long, object>.Select<float>
	|
	|-RVA: 0x785E1A8 Offset: 0x785E1A8 VA: 0x785E1A8
	|-Enumerable.WhereSelectListIterator<long, object>.Select<uint>
	|
	|-RVA: 0x785E2B8 Offset: 0x785E2B8 VA: 0x785E2B8
	|-Enumerable.WhereSelectListIterator<long, object>.Select<ulong>
	|
	|-RVA: 0x785E3C8 Offset: 0x785E3C8 VA: 0x785E3C8
	|-Enumerable.WhereSelectListIterator<object, byte>.Select<object>
	|
	|-RVA: 0x785E4D8 Offset: 0x785E4D8 VA: 0x785E4D8
	|-Enumerable.WhereSelectListIterator<object, int>.Select<object>
	|
	|-RVA: 0x785E5E8 Offset: 0x785E5E8 VA: 0x785E5E8
	|-Enumerable.WhereSelectListIterator<object, long>.Select<object>
	|
	|-RVA: 0x785E6F8 Offset: 0x785E6F8 VA: 0x785E6F8
	|-Enumerable.WhereSelectListIterator<object, object>.Select<byte>
	|
	|-RVA: 0x785E808 Offset: 0x785E808 VA: 0x785E808
	|-Enumerable.WhereSelectListIterator<object, object>.Select<int>
	|
	|-RVA: 0x785E918 Offset: 0x785E918 VA: 0x785E918
	|-Enumerable.WhereSelectListIterator<object, object>.Select<long>
	|
	|-RVA: 0x785EA28 Offset: 0x785EA28 VA: 0x785EA28
	|-Enumerable.WhereSelectListIterator<object, object>.Select<object>
	|
	|-RVA: 0x785EB38 Offset: 0x785EB38 VA: 0x785EB38
	|-Enumerable.WhereSelectListIterator<object, object>.Select<sbyte>
	|
	|-RVA: 0x785EC48 Offset: 0x785EC48 VA: 0x785EC48
	|-Enumerable.WhereSelectListIterator<object, object>.Select<float>
	|
	|-RVA: 0x785ED58 Offset: 0x785ED58 VA: 0x785ED58
	|-Enumerable.WhereSelectListIterator<object, object>.Select<uint>
	|
	|-RVA: 0x785EE68 Offset: 0x785EE68 VA: 0x785EE68
	|-Enumerable.WhereSelectListIterator<object, object>.Select<ulong>
	|
	|-RVA: 0x785EF78 Offset: 0x785EF78 VA: 0x785EF78
	|-Enumerable.WhereSelectListIterator<object, float>.Select<float>
	|
	|-RVA: 0x785F088 Offset: 0x785F088 VA: 0x785F088
	|-Enumerable.WhereSelectListIterator<object, uint>.Select<object>
	|
	|-RVA: 0x785F198 Offset: 0x785F198 VA: 0x785F198
	|-Enumerable.WhereSelectListIterator<object, uint>.Select<uint>
	|
	|-RVA: 0x785F2A8 Offset: 0x785F2A8 VA: 0x785F2A8
	|-Enumerable.WhereSelectListIterator<float, float>.Select<float>
	|
	|-RVA: 0x785F3B8 Offset: 0x785F3B8 VA: 0x785F3B8
	|-Enumerable.WhereSelectListIterator<uint, object>.Select<byte>
	|
	|-RVA: 0x785F4C8 Offset: 0x785F4C8 VA: 0x785F4C8
	|-Enumerable.WhereSelectListIterator<uint, object>.Select<int>
	|
	|-RVA: 0x785F5D8 Offset: 0x785F5D8 VA: 0x785F5D8
	|-Enumerable.WhereSelectListIterator<uint, object>.Select<long>
	|
	|-RVA: 0x785F6E8 Offset: 0x785F6E8 VA: 0x785F6E8
	|-Enumerable.WhereSelectListIterator<uint, object>.Select<object>
	|
	|-RVA: 0x785F7F8 Offset: 0x785F7F8 VA: 0x785F7F8
	|-Enumerable.WhereSelectListIterator<uint, object>.Select<sbyte>
	|
	|-RVA: 0x785F908 Offset: 0x785F908 VA: 0x785F908
	|-Enumerable.WhereSelectListIterator<uint, object>.Select<float>
	|
	|-RVA: 0x785FA18 Offset: 0x785FA18 VA: 0x785FA18
	|-Enumerable.WhereSelectListIterator<uint, object>.Select<uint>
	|
	|-RVA: 0x785FB28 Offset: 0x785FB28 VA: 0x785FB28
	|-Enumerable.WhereSelectListIterator<uint, object>.Select<ulong>
	|
	|-RVA: 0x785FC38 Offset: 0x785FC38 VA: 0x785FC38
	|-Enumerable.WhereSelectListIterator<uint, uint>.Select<object>
	|
	|-RVA: 0x785FD48 Offset: 0x785FD48 VA: 0x785FD48
	|-Enumerable.WhereSelectListIterator<uint, uint>.Select<uint>
	|
	|-RVA: 0x785FE58 Offset: 0x785FE58 VA: 0x785FE58
	|-Enumerable.WhereSelectListIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Select<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public override IEnumerable<TResult> Where(Func<TResult, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87A3734 Offset: 0x87A3734 VA: 0x87A3734
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, byte>.Where
	|
	|-RVA: 0x87A3B3C Offset: 0x87A3B3C VA: 0x87A3B3C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, int>.Where
	|
	|-RVA: 0x87A3F44 Offset: 0x87A3F44 VA: 0x87A3F44
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, long>.Where
	|
	|-RVA: 0x87A4358 Offset: 0x87A4358 VA: 0x87A4358
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, object>.Where
	|
	|-RVA: 0x87A4760 Offset: 0x87A4760 VA: 0x87A4760
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, sbyte>.Where
	|
	|-RVA: 0x87A4B68 Offset: 0x87A4B68 VA: 0x87A4B68
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, float>.Where
	|
	|-RVA: 0x87A4F70 Offset: 0x87A4F70 VA: 0x87A4F70
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, uint>.Where
	|
	|-RVA: 0x87A5378 Offset: 0x87A5378 VA: 0x87A5378
	|-Enumerable.WhereSelectListIterator<KeyValuePair<HMGPJFPFGNN, object>, ulong>.Where
	|
	|-RVA: 0x87A5768 Offset: 0x87A5768 VA: 0x87A5768
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, bool>.Where
	|
	|-RVA: 0x87A5B58 Offset: 0x87A5B58 VA: 0x87A5B58
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, byte>.Where
	|
	|-RVA: 0x87A5F48 Offset: 0x87A5F48 VA: 0x87A5F48
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, int>.Where
	|
	|-RVA: 0x87A6338 Offset: 0x87A6338 VA: 0x87A6338
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, long>.Where
	|
	|-RVA: 0x87A6734 Offset: 0x87A6734 VA: 0x87A6734
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, object>.Where
	|
	|-RVA: 0x87A6B24 Offset: 0x87A6B24 VA: 0x87A6B24
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, sbyte>.Where
	|
	|-RVA: 0x87A6F14 Offset: 0x87A6F14 VA: 0x87A6F14
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, float>.Where
	|
	|-RVA: 0x87A7304 Offset: 0x87A7304 VA: 0x87A7304
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, uint>.Where
	|
	|-RVA: 0x87A76F4 Offset: 0x87A76F4 VA: 0x87A76F4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<object, object>, ulong>.Where
	|
	|-RVA: 0x87A7AE4 Offset: 0x87A7AE4 VA: 0x87A7AE4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, byte>.Where
	|
	|-RVA: 0x87A7ED4 Offset: 0x87A7ED4 VA: 0x87A7ED4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, int>.Where
	|
	|-RVA: 0x87A82C4 Offset: 0x87A82C4 VA: 0x87A82C4
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, long>.Where
	|
	|-RVA: 0x87A86C0 Offset: 0x87A86C0 VA: 0x87A86C0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, object>.Where
	|
	|-RVA: 0x87A8AB0 Offset: 0x87A8AB0 VA: 0x87A8AB0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, sbyte>.Where
	|
	|-RVA: 0x87A8EA0 Offset: 0x87A8EA0 VA: 0x87A8EA0
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, float>.Where
	|
	|-RVA: 0x87A9290 Offset: 0x87A9290 VA: 0x87A9290
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, uint>.Where
	|
	|-RVA: 0x87A9680 Offset: 0x87A9680 VA: 0x87A9680
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, object>, ulong>.Where
	|
	|-RVA: 0x87A9A6C Offset: 0x87A9A6C VA: 0x87A9A6C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, uint>, object>.Where
	|
	|-RVA: 0x87A9E4C Offset: 0x87A9E4C VA: 0x87A9E4C
	|-Enumerable.WhereSelectListIterator<KeyValuePair<uint, uint>, uint>.Where
	|
	|-RVA: 0x87AA22C Offset: 0x87AA22C VA: 0x87AA22C
	|-Enumerable.WhereSelectListIterator<byte, byte>.Where
	|
	|-RVA: 0x87AA60C Offset: 0x87AA60C VA: 0x87AA60C
	|-Enumerable.WhereSelectListIterator<byte, int>.Where
	|
	|-RVA: 0x87AA9EC Offset: 0x87AA9EC VA: 0x87AA9EC
	|-Enumerable.WhereSelectListIterator<byte, long>.Where
	|
	|-RVA: 0x87AADD8 Offset: 0x87AADD8 VA: 0x87AADD8
	|-Enumerable.WhereSelectListIterator<byte, object>.Where
	|
	|-RVA: 0x87AB1B8 Offset: 0x87AB1B8 VA: 0x87AB1B8
	|-Enumerable.WhereSelectListIterator<byte, sbyte>.Where
	|
	|-RVA: 0x87AB598 Offset: 0x87AB598 VA: 0x87AB598
	|-Enumerable.WhereSelectListIterator<byte, float>.Where
	|
	|-RVA: 0x87AB978 Offset: 0x87AB978 VA: 0x87AB978
	|-Enumerable.WhereSelectListIterator<byte, uint>.Where
	|
	|-RVA: 0x87ABD58 Offset: 0x87ABD58 VA: 0x87ABD58
	|-Enumerable.WhereSelectListIterator<byte, ulong>.Where
	|
	|-RVA: 0x87AC138 Offset: 0x87AC138 VA: 0x87AC138
	|-Enumerable.WhereSelectListIterator<int, byte>.Where
	|
	|-RVA: 0x87AC518 Offset: 0x87AC518 VA: 0x87AC518
	|-Enumerable.WhereSelectListIterator<int, int>.Where
	|
	|-RVA: 0x87AC8F8 Offset: 0x87AC8F8 VA: 0x87AC8F8
	|-Enumerable.WhereSelectListIterator<int, long>.Where
	|
	|-RVA: 0x87ACCE4 Offset: 0x87ACCE4 VA: 0x87ACCE4
	|-Enumerable.WhereSelectListIterator<int, object>.Where
	|
	|-RVA: 0x87AD0C4 Offset: 0x87AD0C4 VA: 0x87AD0C4
	|-Enumerable.WhereSelectListIterator<int, sbyte>.Where
	|
	|-RVA: 0x87AD4A4 Offset: 0x87AD4A4 VA: 0x87AD4A4
	|-Enumerable.WhereSelectListIterator<int, float>.Where
	|
	|-RVA: 0x87AD884 Offset: 0x87AD884 VA: 0x87AD884
	|-Enumerable.WhereSelectListIterator<int, uint>.Where
	|
	|-RVA: 0x87ADC64 Offset: 0x87ADC64 VA: 0x87ADC64
	|-Enumerable.WhereSelectListIterator<int, ulong>.Where
	|
	|-RVA: 0x87AE044 Offset: 0x87AE044 VA: 0x87AE044
	|-Enumerable.WhereSelectListIterator<long, byte>.Where
	|
	|-RVA: 0x87AE424 Offset: 0x87AE424 VA: 0x87AE424
	|-Enumerable.WhereSelectListIterator<long, int>.Where
	|
	|-RVA: 0x87AE804 Offset: 0x87AE804 VA: 0x87AE804
	|-Enumerable.WhereSelectListIterator<long, long>.Where
	|
	|-RVA: 0x87AEBF0 Offset: 0x87AEBF0 VA: 0x87AEBF0
	|-Enumerable.WhereSelectListIterator<long, object>.Where
	|
	|-RVA: 0x87AEFD0 Offset: 0x87AEFD0 VA: 0x87AEFD0
	|-Enumerable.WhereSelectListIterator<long, sbyte>.Where
	|
	|-RVA: 0x87AF3B0 Offset: 0x87AF3B0 VA: 0x87AF3B0
	|-Enumerable.WhereSelectListIterator<long, float>.Where
	|
	|-RVA: 0x87AF790 Offset: 0x87AF790 VA: 0x87AF790
	|-Enumerable.WhereSelectListIterator<long, uint>.Where
	|
	|-RVA: 0x87AFB70 Offset: 0x87AFB70 VA: 0x87AFB70
	|-Enumerable.WhereSelectListIterator<long, ulong>.Where
	|
	|-RVA: 0x87AFF50 Offset: 0x87AFF50 VA: 0x87AFF50
	|-Enumerable.WhereSelectListIterator<object, byte>.Where
	|
	|-RVA: 0x87B0330 Offset: 0x87B0330 VA: 0x87B0330
	|-Enumerable.WhereSelectListIterator<object, int>.Where
	|
	|-RVA: 0x87B0710 Offset: 0x87B0710 VA: 0x87B0710
	|-Enumerable.WhereSelectListIterator<object, long>.Where
	|
	|-RVA: 0x87B0AFC Offset: 0x87B0AFC VA: 0x87B0AFC
	|-Enumerable.WhereSelectListIterator<object, object>.Where
	|
	|-RVA: 0x87B0EDC Offset: 0x87B0EDC VA: 0x87B0EDC
	|-Enumerable.WhereSelectListIterator<object, sbyte>.Where
	|
	|-RVA: 0x87B12BC Offset: 0x87B12BC VA: 0x87B12BC
	|-Enumerable.WhereSelectListIterator<object, float>.Where
	|
	|-RVA: 0x87B169C Offset: 0x87B169C VA: 0x87B169C
	|-Enumerable.WhereSelectListIterator<object, uint>.Where
	|
	|-RVA: 0x87B1A7C Offset: 0x87B1A7C VA: 0x87B1A7C
	|-Enumerable.WhereSelectListIterator<object, ulong>.Where
	|
	|-RVA: 0x87B1E68 Offset: 0x87B1E68 VA: 0x87B1E68
	|-Enumerable.WhereSelectListIterator<float, float>.Where
	|
	|-RVA: 0x87B2248 Offset: 0x87B2248 VA: 0x87B2248
	|-Enumerable.WhereSelectListIterator<uint, byte>.Where
	|
	|-RVA: 0x87B2628 Offset: 0x87B2628 VA: 0x87B2628
	|-Enumerable.WhereSelectListIterator<uint, int>.Where
	|
	|-RVA: 0x87B2A08 Offset: 0x87B2A08 VA: 0x87B2A08
	|-Enumerable.WhereSelectListIterator<uint, long>.Where
	|
	|-RVA: 0x87B2DF4 Offset: 0x87B2DF4 VA: 0x87B2DF4
	|-Enumerable.WhereSelectListIterator<uint, object>.Where
	|
	|-RVA: 0x87B31D4 Offset: 0x87B31D4 VA: 0x87B31D4
	|-Enumerable.WhereSelectListIterator<uint, sbyte>.Where
	|
	|-RVA: 0x87B35B4 Offset: 0x87B35B4 VA: 0x87B35B4
	|-Enumerable.WhereSelectListIterator<uint, float>.Where
	|
	|-RVA: 0x87B3994 Offset: 0x87B3994 VA: 0x87B3994
	|-Enumerable.WhereSelectListIterator<uint, uint>.Where
	|
	|-RVA: 0x87B3D74 Offset: 0x87B3D74 VA: 0x87B3D74
	|-Enumerable.WhereSelectListIterator<uint, ulong>.Where
	|
	|-RVA: 0x87B47B0 Offset: 0x87B47B0 VA: 0x87B47B0
	|-Enumerable.WhereSelectListIterator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Where
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SelectIterator>d__5<TSource, TResult> : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator // TypeDefIndex: 43869
{

	// Fields
	private int <>1__state; // 0x0
	private TResult <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private Func<TSource, int, TResult> selector; // 0x0
	public Func<TSource, int, TResult> <>3__selector; // 0x0
	private int <index>5__2; // 0x0
	private IEnumerator<TSource> <>7__wrap2; // 0x0

	// Properties
	private TResult System.Collections.Generic.IEnumerator<TResult>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B55948 Offset: 0x7B55948 VA: 0x7B55948
	|-Enumerable.<SelectIterator>d__5<object, int>..ctor
	|
	|-RVA: 0x7B561F0 Offset: 0x7B561F0 VA: 0x7B561F0
	|-Enumerable.<SelectIterator>d__5<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B55980 Offset: 0x7B55980 VA: 0x7B55980
	|-Enumerable.<SelectIterator>d__5<object, int>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B562CC Offset: 0x7B562CC VA: 0x7B562CC
	|-Enumerable.<SelectIterator>d__5<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B55AA4 Offset: 0x7B55AA4 VA: 0x7B55AA4
	|-Enumerable.<SelectIterator>d__5<object, int>.MoveNext
	|
	|-RVA: 0x7B563A0 Offset: 0x7B563A0 VA: 0x7B563A0
	|-Enumerable.<SelectIterator>d__5<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B55F34 Offset: 0x7B55F34 VA: 0x7B55F34
	|-Enumerable.<SelectIterator>d__5<object, int>.<>m__Finally1
	|
	|-RVA: 0x7B56D94 Offset: 0x7B56D94 VA: 0x7B56D94
	|-Enumerable.<SelectIterator>d__5<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.<>m__Finally1
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 6
	private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B56014 Offset: 0x7B56014 VA: 0x7B56014
	|-Enumerable.<SelectIterator>d__5<object, int>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	|
	|-RVA: 0x7B56F30 Offset: 0x7B56F30 VA: 0x7B56F30
	|-Enumerable.<SelectIterator>d__5<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5601C Offset: 0x7B5601C VA: 0x7B5601C
	|-Enumerable.<SelectIterator>d__5<object, int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B56FBC Offset: 0x7B56FBC VA: 0x7B56FBC
	|-Enumerable.<SelectIterator>d__5<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B56054 Offset: 0x7B56054 VA: 0x7B56054
	|-Enumerable.<SelectIterator>d__5<object, int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B56FF4 Offset: 0x7B56FF4 VA: 0x7B56FF4
	|-Enumerable.<SelectIterator>d__5<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B560A4 Offset: 0x7B560A4 VA: 0x7B560A4
	|-Enumerable.<SelectIterator>d__5<object, int>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	|
	|-RVA: 0x7B570F8 Offset: 0x7B570F8 VA: 0x7B570F8
	|-Enumerable.<SelectIterator>d__5<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B561B0 Offset: 0x7B561B0 VA: 0x7B561B0
	|-Enumerable.<SelectIterator>d__5<object, int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B573D0 Offset: 0x7B573D0 VA: 0x7B573D0
	|-Enumerable.<SelectIterator>d__5<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0<TSource> // TypeDefIndex: 43870
{

	// Fields
	public Func<TSource, bool> predicate1; // 0x0
	public Func<TSource, bool> predicate2; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B39360 Offset: 0x7B39360 VA: 0x7B39360
	|-Enumerable.<>c__DisplayClass6_0<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x7B3942C Offset: 0x7B3942C VA: 0x7B3942C
	|-Enumerable.<>c__DisplayClass6_0<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x7B394F4 Offset: 0x7B394F4 VA: 0x7B394F4
	|-Enumerable.<>c__DisplayClass6_0<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x7B395BC Offset: 0x7B395BC VA: 0x7B395BC
	|-Enumerable.<>c__DisplayClass6_0<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x7B39684 Offset: 0x7B39684 VA: 0x7B39684
	|-Enumerable.<>c__DisplayClass6_0<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x7B3974C Offset: 0x7B3974C VA: 0x7B3974C
	|-Enumerable.<>c__DisplayClass6_0<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x7B397FC Offset: 0x7B397FC VA: 0x7B397FC
	|-Enumerable.<>c__DisplayClass6_0<bool>..ctor
	|
	|-RVA: 0x7B398AC Offset: 0x7B398AC VA: 0x7B398AC
	|-Enumerable.<>c__DisplayClass6_0<byte>..ctor
	|
	|-RVA: 0x7B3995C Offset: 0x7B3995C VA: 0x7B3995C
	|-Enumerable.<>c__DisplayClass6_0<int>..ctor
	|
	|-RVA: 0x7B39A0C Offset: 0x7B39A0C VA: 0x7B39A0C
	|-Enumerable.<>c__DisplayClass6_0<long>..ctor
	|
	|-RVA: 0x7B39ABC Offset: 0x7B39ABC VA: 0x7B39ABC
	|-Enumerable.<>c__DisplayClass6_0<object>..ctor
	|
	|-RVA: 0x7B39B6C Offset: 0x7B39B6C VA: 0x7B39B6C
	|-Enumerable.<>c__DisplayClass6_0<sbyte>..ctor
	|
	|-RVA: 0x7B39C1C Offset: 0x7B39C1C VA: 0x7B39C1C
	|-Enumerable.<>c__DisplayClass6_0<float>..ctor
	|
	|-RVA: 0x7B39CD8 Offset: 0x7B39CD8 VA: 0x7B39CD8
	|-Enumerable.<>c__DisplayClass6_0<uint>..ctor
	|
	|-RVA: 0x7B39D88 Offset: 0x7B39D88 VA: 0x7B39D88
	|-Enumerable.<>c__DisplayClass6_0<ulong>..ctor
	|
	|-RVA: 0x7B39E38 Offset: 0x7B39E38 VA: 0x7B39E38
	|-Enumerable.<>c__DisplayClass6_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal bool <CombinePredicates>b__0(TSource x) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B39368 Offset: 0x7B39368 VA: 0x7B39368
	|-Enumerable.<>c__DisplayClass6_0<KeyValuePair<HMGPJFPFGNN, object>>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B39434 Offset: 0x7B39434 VA: 0x7B39434
	|-Enumerable.<>c__DisplayClass6_0<KeyValuePair<long, object>>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B394FC Offset: 0x7B394FC VA: 0x7B394FC
	|-Enumerable.<>c__DisplayClass6_0<KeyValuePair<object, bool>>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B395C4 Offset: 0x7B395C4 VA: 0x7B395C4
	|-Enumerable.<>c__DisplayClass6_0<KeyValuePair<object, object>>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B3968C Offset: 0x7B3968C VA: 0x7B3968C
	|-Enumerable.<>c__DisplayClass6_0<KeyValuePair<uint, object>>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B39754 Offset: 0x7B39754 VA: 0x7B39754
	|-Enumerable.<>c__DisplayClass6_0<KeyValuePair<uint, uint>>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B39804 Offset: 0x7B39804 VA: 0x7B39804
	|-Enumerable.<>c__DisplayClass6_0<bool>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B398B4 Offset: 0x7B398B4 VA: 0x7B398B4
	|-Enumerable.<>c__DisplayClass6_0<byte>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B39964 Offset: 0x7B39964 VA: 0x7B39964
	|-Enumerable.<>c__DisplayClass6_0<int>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B39A14 Offset: 0x7B39A14 VA: 0x7B39A14
	|-Enumerable.<>c__DisplayClass6_0<long>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B39AC4 Offset: 0x7B39AC4 VA: 0x7B39AC4
	|-Enumerable.<>c__DisplayClass6_0<object>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B39B74 Offset: 0x7B39B74 VA: 0x7B39B74
	|-Enumerable.<>c__DisplayClass6_0<sbyte>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B39C24 Offset: 0x7B39C24 VA: 0x7B39C24
	|-Enumerable.<>c__DisplayClass6_0<float>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B39CE0 Offset: 0x7B39CE0 VA: 0x7B39CE0
	|-Enumerable.<>c__DisplayClass6_0<uint>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B39D90 Offset: 0x7B39D90 VA: 0x7B39D90
	|-Enumerable.<>c__DisplayClass6_0<ulong>.<CombinePredicates>b__0
	|
	|-RVA: 0x7B39E40 Offset: 0x7B39E40 VA: 0x7B39E40
	|-Enumerable.<>c__DisplayClass6_0<__Il2CppFullySharedGenericType>.<CombinePredicates>b__0
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0<TSource, TMiddle, TResult> // TypeDefIndex: 43871
{

	// Fields
	public Func<TMiddle, TResult> selector2; // 0x0
	public Func<TSource, TMiddle> selector1; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3A104 Offset: 0x7B3A104 VA: 0x7B3A104
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, byte>..ctor
	|
	|-RVA: 0x7B3A1B8 Offset: 0x7B3A1B8 VA: 0x7B3A1B8
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, int>..ctor
	|
	|-RVA: 0x7B3A26C Offset: 0x7B3A26C VA: 0x7B3A26C
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, long>..ctor
	|
	|-RVA: 0x7B3A320 Offset: 0x7B3A320 VA: 0x7B3A320
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, object>..ctor
	|
	|-RVA: 0x7B3A3D4 Offset: 0x7B3A3D4 VA: 0x7B3A3D4
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, sbyte>..ctor
	|
	|-RVA: 0x7B3A488 Offset: 0x7B3A488 VA: 0x7B3A488
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, float>..ctor
	|
	|-RVA: 0x7B3A53C Offset: 0x7B3A53C VA: 0x7B3A53C
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, uint>..ctor
	|
	|-RVA: 0x7B3A5F0 Offset: 0x7B3A5F0 VA: 0x7B3A5F0
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, ulong>..ctor
	|
	|-RVA: 0x7B3A6A4 Offset: 0x7B3A6A4 VA: 0x7B3A6A4
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, byte>..ctor
	|
	|-RVA: 0x7B3A750 Offset: 0x7B3A750 VA: 0x7B3A750
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, int>..ctor
	|
	|-RVA: 0x7B3A7FC Offset: 0x7B3A7FC VA: 0x7B3A7FC
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, long>..ctor
	|
	|-RVA: 0x7B3A8A8 Offset: 0x7B3A8A8 VA: 0x7B3A8A8
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, object>..ctor
	|
	|-RVA: 0x7B3A954 Offset: 0x7B3A954 VA: 0x7B3A954
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, sbyte>..ctor
	|
	|-RVA: 0x7B3AA00 Offset: 0x7B3AA00 VA: 0x7B3AA00
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, float>..ctor
	|
	|-RVA: 0x7B3AAAC Offset: 0x7B3AAAC VA: 0x7B3AAAC
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, uint>..ctor
	|
	|-RVA: 0x7B3AB58 Offset: 0x7B3AB58 VA: 0x7B3AB58
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, ulong>..ctor
	|
	|-RVA: 0x7B3AC04 Offset: 0x7B3AC04 VA: 0x7B3AC04
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, byte>..ctor
	|
	|-RVA: 0x7B3ACB0 Offset: 0x7B3ACB0 VA: 0x7B3ACB0
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, int>..ctor
	|
	|-RVA: 0x7B3AD5C Offset: 0x7B3AD5C VA: 0x7B3AD5C
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, long>..ctor
	|
	|-RVA: 0x7B3AE08 Offset: 0x7B3AE08 VA: 0x7B3AE08
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, object>..ctor
	|
	|-RVA: 0x7B3AEB4 Offset: 0x7B3AEB4 VA: 0x7B3AEB4
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, sbyte>..ctor
	|
	|-RVA: 0x7B3AF60 Offset: 0x7B3AF60 VA: 0x7B3AF60
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, float>..ctor
	|
	|-RVA: 0x7B3B00C Offset: 0x7B3B00C VA: 0x7B3B00C
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, uint>..ctor
	|
	|-RVA: 0x7B3B0B8 Offset: 0x7B3B0B8 VA: 0x7B3B0B8
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, ulong>..ctor
	|
	|-RVA: 0x7B3B164 Offset: 0x7B3B164 VA: 0x7B3B164
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, uint>, uint, object>..ctor
	|
	|-RVA: 0x7B3B200 Offset: 0x7B3B200 VA: 0x7B3B200
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, uint>, uint, uint>..ctor
	|
	|-RVA: 0x7B3B29C Offset: 0x7B3B29C VA: 0x7B3B29C
	|-Enumerable.<>c__DisplayClass7_0<byte, object, byte>..ctor
	|
	|-RVA: 0x7B3B338 Offset: 0x7B3B338 VA: 0x7B3B338
	|-Enumerable.<>c__DisplayClass7_0<byte, object, int>..ctor
	|
	|-RVA: 0x7B3B3D4 Offset: 0x7B3B3D4 VA: 0x7B3B3D4
	|-Enumerable.<>c__DisplayClass7_0<byte, object, long>..ctor
	|
	|-RVA: 0x7B3B470 Offset: 0x7B3B470 VA: 0x7B3B470
	|-Enumerable.<>c__DisplayClass7_0<byte, object, object>..ctor
	|
	|-RVA: 0x7B3B50C Offset: 0x7B3B50C VA: 0x7B3B50C
	|-Enumerable.<>c__DisplayClass7_0<byte, object, sbyte>..ctor
	|
	|-RVA: 0x7B3B5A8 Offset: 0x7B3B5A8 VA: 0x7B3B5A8
	|-Enumerable.<>c__DisplayClass7_0<byte, object, float>..ctor
	|
	|-RVA: 0x7B3B644 Offset: 0x7B3B644 VA: 0x7B3B644
	|-Enumerable.<>c__DisplayClass7_0<byte, object, uint>..ctor
	|
	|-RVA: 0x7B3B6E0 Offset: 0x7B3B6E0 VA: 0x7B3B6E0
	|-Enumerable.<>c__DisplayClass7_0<byte, object, ulong>..ctor
	|
	|-RVA: 0x7B3B77C Offset: 0x7B3B77C VA: 0x7B3B77C
	|-Enumerable.<>c__DisplayClass7_0<int, object, byte>..ctor
	|
	|-RVA: 0x7B3B818 Offset: 0x7B3B818 VA: 0x7B3B818
	|-Enumerable.<>c__DisplayClass7_0<int, object, int>..ctor
	|
	|-RVA: 0x7B3B8B4 Offset: 0x7B3B8B4 VA: 0x7B3B8B4
	|-Enumerable.<>c__DisplayClass7_0<int, object, long>..ctor
	|
	|-RVA: 0x7B3B950 Offset: 0x7B3B950 VA: 0x7B3B950
	|-Enumerable.<>c__DisplayClass7_0<int, object, object>..ctor
	|
	|-RVA: 0x7B3B9EC Offset: 0x7B3B9EC VA: 0x7B3B9EC
	|-Enumerable.<>c__DisplayClass7_0<int, object, sbyte>..ctor
	|
	|-RVA: 0x7B3BA88 Offset: 0x7B3BA88 VA: 0x7B3BA88
	|-Enumerable.<>c__DisplayClass7_0<int, object, float>..ctor
	|
	|-RVA: 0x7B3BB24 Offset: 0x7B3BB24 VA: 0x7B3BB24
	|-Enumerable.<>c__DisplayClass7_0<int, object, uint>..ctor
	|
	|-RVA: 0x7B3BBC0 Offset: 0x7B3BBC0 VA: 0x7B3BBC0
	|-Enumerable.<>c__DisplayClass7_0<int, object, ulong>..ctor
	|
	|-RVA: 0x7B3BC5C Offset: 0x7B3BC5C VA: 0x7B3BC5C
	|-Enumerable.<>c__DisplayClass7_0<long, object, byte>..ctor
	|
	|-RVA: 0x7B3BCF8 Offset: 0x7B3BCF8 VA: 0x7B3BCF8
	|-Enumerable.<>c__DisplayClass7_0<long, object, int>..ctor
	|
	|-RVA: 0x7B3BD94 Offset: 0x7B3BD94 VA: 0x7B3BD94
	|-Enumerable.<>c__DisplayClass7_0<long, object, long>..ctor
	|
	|-RVA: 0x7B3BE30 Offset: 0x7B3BE30 VA: 0x7B3BE30
	|-Enumerable.<>c__DisplayClass7_0<long, object, object>..ctor
	|
	|-RVA: 0x7B3BECC Offset: 0x7B3BECC VA: 0x7B3BECC
	|-Enumerable.<>c__DisplayClass7_0<long, object, sbyte>..ctor
	|
	|-RVA: 0x7B3BF68 Offset: 0x7B3BF68 VA: 0x7B3BF68
	|-Enumerable.<>c__DisplayClass7_0<long, object, float>..ctor
	|
	|-RVA: 0x7B3C004 Offset: 0x7B3C004 VA: 0x7B3C004
	|-Enumerable.<>c__DisplayClass7_0<long, object, uint>..ctor
	|
	|-RVA: 0x7B3C0A0 Offset: 0x7B3C0A0 VA: 0x7B3C0A0
	|-Enumerable.<>c__DisplayClass7_0<long, object, ulong>..ctor
	|
	|-RVA: 0x7B3C13C Offset: 0x7B3C13C VA: 0x7B3C13C
	|-Enumerable.<>c__DisplayClass7_0<object, byte, object>..ctor
	|
	|-RVA: 0x7B3C1D8 Offset: 0x7B3C1D8 VA: 0x7B3C1D8
	|-Enumerable.<>c__DisplayClass7_0<object, int, object>..ctor
	|
	|-RVA: 0x7B3C274 Offset: 0x7B3C274 VA: 0x7B3C274
	|-Enumerable.<>c__DisplayClass7_0<object, long, object>..ctor
	|
	|-RVA: 0x7B3C310 Offset: 0x7B3C310 VA: 0x7B3C310
	|-Enumerable.<>c__DisplayClass7_0<object, object, byte>..ctor
	|
	|-RVA: 0x7B3C3AC Offset: 0x7B3C3AC VA: 0x7B3C3AC
	|-Enumerable.<>c__DisplayClass7_0<object, object, int>..ctor
	|
	|-RVA: 0x7B3C448 Offset: 0x7B3C448 VA: 0x7B3C448
	|-Enumerable.<>c__DisplayClass7_0<object, object, long>..ctor
	|
	|-RVA: 0x7B3C4E4 Offset: 0x7B3C4E4 VA: 0x7B3C4E4
	|-Enumerable.<>c__DisplayClass7_0<object, object, object>..ctor
	|
	|-RVA: 0x7B3C580 Offset: 0x7B3C580 VA: 0x7B3C580
	|-Enumerable.<>c__DisplayClass7_0<object, object, sbyte>..ctor
	|
	|-RVA: 0x7B3C61C Offset: 0x7B3C61C VA: 0x7B3C61C
	|-Enumerable.<>c__DisplayClass7_0<object, object, float>..ctor
	|
	|-RVA: 0x7B3C6B8 Offset: 0x7B3C6B8 VA: 0x7B3C6B8
	|-Enumerable.<>c__DisplayClass7_0<object, object, uint>..ctor
	|
	|-RVA: 0x7B3C754 Offset: 0x7B3C754 VA: 0x7B3C754
	|-Enumerable.<>c__DisplayClass7_0<object, object, ulong>..ctor
	|
	|-RVA: 0x7B3C7F0 Offset: 0x7B3C7F0 VA: 0x7B3C7F0
	|-Enumerable.<>c__DisplayClass7_0<object, float, float>..ctor
	|
	|-RVA: 0x7B3C894 Offset: 0x7B3C894 VA: 0x7B3C894
	|-Enumerable.<>c__DisplayClass7_0<object, uint, object>..ctor
	|
	|-RVA: 0x7B3C930 Offset: 0x7B3C930 VA: 0x7B3C930
	|-Enumerable.<>c__DisplayClass7_0<object, uint, uint>..ctor
	|
	|-RVA: 0x7B3C9CC Offset: 0x7B3C9CC VA: 0x7B3C9CC
	|-Enumerable.<>c__DisplayClass7_0<float, float, float>..ctor
	|
	|-RVA: 0x7B3CA70 Offset: 0x7B3CA70 VA: 0x7B3CA70
	|-Enumerable.<>c__DisplayClass7_0<uint, object, byte>..ctor
	|
	|-RVA: 0x7B3CB0C Offset: 0x7B3CB0C VA: 0x7B3CB0C
	|-Enumerable.<>c__DisplayClass7_0<uint, object, int>..ctor
	|
	|-RVA: 0x7B3CBA8 Offset: 0x7B3CBA8 VA: 0x7B3CBA8
	|-Enumerable.<>c__DisplayClass7_0<uint, object, long>..ctor
	|
	|-RVA: 0x7B3CC44 Offset: 0x7B3CC44 VA: 0x7B3CC44
	|-Enumerable.<>c__DisplayClass7_0<uint, object, object>..ctor
	|
	|-RVA: 0x7B3CCE0 Offset: 0x7B3CCE0 VA: 0x7B3CCE0
	|-Enumerable.<>c__DisplayClass7_0<uint, object, sbyte>..ctor
	|
	|-RVA: 0x7B3CD7C Offset: 0x7B3CD7C VA: 0x7B3CD7C
	|-Enumerable.<>c__DisplayClass7_0<uint, object, float>..ctor
	|
	|-RVA: 0x7B3CE18 Offset: 0x7B3CE18 VA: 0x7B3CE18
	|-Enumerable.<>c__DisplayClass7_0<uint, object, uint>..ctor
	|
	|-RVA: 0x7B3CEB4 Offset: 0x7B3CEB4 VA: 0x7B3CEB4
	|-Enumerable.<>c__DisplayClass7_0<uint, object, ulong>..ctor
	|
	|-RVA: 0x7B3CF50 Offset: 0x7B3CF50 VA: 0x7B3CF50
	|-Enumerable.<>c__DisplayClass7_0<uint, uint, object>..ctor
	|
	|-RVA: 0x7B3CFEC Offset: 0x7B3CFEC VA: 0x7B3CFEC
	|-Enumerable.<>c__DisplayClass7_0<uint, uint, uint>..ctor
	|
	|-RVA: 0x7B3D088 Offset: 0x7B3D088 VA: 0x7B3D088
	|-Enumerable.<>c__DisplayClass7_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal TResult <CombineSelectors>b__0(TSource x) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3A10C Offset: 0x7B3A10C VA: 0x7B3A10C
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, byte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3A1C0 Offset: 0x7B3A1C0 VA: 0x7B3A1C0
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, int>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3A274 Offset: 0x7B3A274 VA: 0x7B3A274
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, long>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3A328 Offset: 0x7B3A328 VA: 0x7B3A328
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3A3DC Offset: 0x7B3A3DC VA: 0x7B3A3DC
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, sbyte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3A490 Offset: 0x7B3A490 VA: 0x7B3A490
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, float>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3A544 Offset: 0x7B3A544 VA: 0x7B3A544
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, uint>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3A5F8 Offset: 0x7B3A5F8 VA: 0x7B3A5F8
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<HMGPJFPFGNN, object>, object, ulong>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3A6AC Offset: 0x7B3A6AC VA: 0x7B3A6AC
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, byte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3A758 Offset: 0x7B3A758 VA: 0x7B3A758
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, int>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3A804 Offset: 0x7B3A804 VA: 0x7B3A804
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, long>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3A8B0 Offset: 0x7B3A8B0 VA: 0x7B3A8B0
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3A95C Offset: 0x7B3A95C VA: 0x7B3A95C
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, sbyte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3AA08 Offset: 0x7B3AA08 VA: 0x7B3AA08
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, float>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3AAB4 Offset: 0x7B3AAB4 VA: 0x7B3AAB4
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, uint>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3AB60 Offset: 0x7B3AB60 VA: 0x7B3AB60
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<object, object>, object, ulong>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3AC0C Offset: 0x7B3AC0C VA: 0x7B3AC0C
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, byte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3ACB8 Offset: 0x7B3ACB8 VA: 0x7B3ACB8
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, int>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3AD64 Offset: 0x7B3AD64 VA: 0x7B3AD64
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, long>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3AE10 Offset: 0x7B3AE10 VA: 0x7B3AE10
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3AEBC Offset: 0x7B3AEBC VA: 0x7B3AEBC
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, sbyte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3AF68 Offset: 0x7B3AF68 VA: 0x7B3AF68
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, float>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B014 Offset: 0x7B3B014 VA: 0x7B3B014
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, uint>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B0C0 Offset: 0x7B3B0C0 VA: 0x7B3B0C0
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, object>, object, ulong>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B16C Offset: 0x7B3B16C VA: 0x7B3B16C
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, uint>, uint, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B208 Offset: 0x7B3B208 VA: 0x7B3B208
	|-Enumerable.<>c__DisplayClass7_0<KeyValuePair<uint, uint>, uint, uint>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B2A4 Offset: 0x7B3B2A4 VA: 0x7B3B2A4
	|-Enumerable.<>c__DisplayClass7_0<byte, object, byte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B340 Offset: 0x7B3B340 VA: 0x7B3B340
	|-Enumerable.<>c__DisplayClass7_0<byte, object, int>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B3DC Offset: 0x7B3B3DC VA: 0x7B3B3DC
	|-Enumerable.<>c__DisplayClass7_0<byte, object, long>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B478 Offset: 0x7B3B478 VA: 0x7B3B478
	|-Enumerable.<>c__DisplayClass7_0<byte, object, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B514 Offset: 0x7B3B514 VA: 0x7B3B514
	|-Enumerable.<>c__DisplayClass7_0<byte, object, sbyte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B5B0 Offset: 0x7B3B5B0 VA: 0x7B3B5B0
	|-Enumerable.<>c__DisplayClass7_0<byte, object, float>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B64C Offset: 0x7B3B64C VA: 0x7B3B64C
	|-Enumerable.<>c__DisplayClass7_0<byte, object, uint>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B6E8 Offset: 0x7B3B6E8 VA: 0x7B3B6E8
	|-Enumerable.<>c__DisplayClass7_0<byte, object, ulong>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B784 Offset: 0x7B3B784 VA: 0x7B3B784
	|-Enumerable.<>c__DisplayClass7_0<int, object, byte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B820 Offset: 0x7B3B820 VA: 0x7B3B820
	|-Enumerable.<>c__DisplayClass7_0<int, object, int>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B8BC Offset: 0x7B3B8BC VA: 0x7B3B8BC
	|-Enumerable.<>c__DisplayClass7_0<int, object, long>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B958 Offset: 0x7B3B958 VA: 0x7B3B958
	|-Enumerable.<>c__DisplayClass7_0<int, object, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3B9F4 Offset: 0x7B3B9F4 VA: 0x7B3B9F4
	|-Enumerable.<>c__DisplayClass7_0<int, object, sbyte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3BA90 Offset: 0x7B3BA90 VA: 0x7B3BA90
	|-Enumerable.<>c__DisplayClass7_0<int, object, float>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3BB2C Offset: 0x7B3BB2C VA: 0x7B3BB2C
	|-Enumerable.<>c__DisplayClass7_0<int, object, uint>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3BBC8 Offset: 0x7B3BBC8 VA: 0x7B3BBC8
	|-Enumerable.<>c__DisplayClass7_0<int, object, ulong>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3BC64 Offset: 0x7B3BC64 VA: 0x7B3BC64
	|-Enumerable.<>c__DisplayClass7_0<long, object, byte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3BD00 Offset: 0x7B3BD00 VA: 0x7B3BD00
	|-Enumerable.<>c__DisplayClass7_0<long, object, int>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3BD9C Offset: 0x7B3BD9C VA: 0x7B3BD9C
	|-Enumerable.<>c__DisplayClass7_0<long, object, long>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3BE38 Offset: 0x7B3BE38 VA: 0x7B3BE38
	|-Enumerable.<>c__DisplayClass7_0<long, object, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3BED4 Offset: 0x7B3BED4 VA: 0x7B3BED4
	|-Enumerable.<>c__DisplayClass7_0<long, object, sbyte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3BF70 Offset: 0x7B3BF70 VA: 0x7B3BF70
	|-Enumerable.<>c__DisplayClass7_0<long, object, float>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C00C Offset: 0x7B3C00C VA: 0x7B3C00C
	|-Enumerable.<>c__DisplayClass7_0<long, object, uint>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C0A8 Offset: 0x7B3C0A8 VA: 0x7B3C0A8
	|-Enumerable.<>c__DisplayClass7_0<long, object, ulong>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C144 Offset: 0x7B3C144 VA: 0x7B3C144
	|-Enumerable.<>c__DisplayClass7_0<object, byte, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C1E0 Offset: 0x7B3C1E0 VA: 0x7B3C1E0
	|-Enumerable.<>c__DisplayClass7_0<object, int, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C27C Offset: 0x7B3C27C VA: 0x7B3C27C
	|-Enumerable.<>c__DisplayClass7_0<object, long, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C318 Offset: 0x7B3C318 VA: 0x7B3C318
	|-Enumerable.<>c__DisplayClass7_0<object, object, byte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C3B4 Offset: 0x7B3C3B4 VA: 0x7B3C3B4
	|-Enumerable.<>c__DisplayClass7_0<object, object, int>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C450 Offset: 0x7B3C450 VA: 0x7B3C450
	|-Enumerable.<>c__DisplayClass7_0<object, object, long>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C4EC Offset: 0x7B3C4EC VA: 0x7B3C4EC
	|-Enumerable.<>c__DisplayClass7_0<object, object, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C588 Offset: 0x7B3C588 VA: 0x7B3C588
	|-Enumerable.<>c__DisplayClass7_0<object, object, sbyte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C624 Offset: 0x7B3C624 VA: 0x7B3C624
	|-Enumerable.<>c__DisplayClass7_0<object, object, float>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C6C0 Offset: 0x7B3C6C0 VA: 0x7B3C6C0
	|-Enumerable.<>c__DisplayClass7_0<object, object, uint>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C75C Offset: 0x7B3C75C VA: 0x7B3C75C
	|-Enumerable.<>c__DisplayClass7_0<object, object, ulong>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C7F8 Offset: 0x7B3C7F8 VA: 0x7B3C7F8
	|-Enumerable.<>c__DisplayClass7_0<object, float, float>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C89C Offset: 0x7B3C89C VA: 0x7B3C89C
	|-Enumerable.<>c__DisplayClass7_0<object, uint, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C938 Offset: 0x7B3C938 VA: 0x7B3C938
	|-Enumerable.<>c__DisplayClass7_0<object, uint, uint>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3C9D4 Offset: 0x7B3C9D4 VA: 0x7B3C9D4
	|-Enumerable.<>c__DisplayClass7_0<float, float, float>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3CA78 Offset: 0x7B3CA78 VA: 0x7B3CA78
	|-Enumerable.<>c__DisplayClass7_0<uint, object, byte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3CB14 Offset: 0x7B3CB14 VA: 0x7B3CB14
	|-Enumerable.<>c__DisplayClass7_0<uint, object, int>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3CBB0 Offset: 0x7B3CBB0 VA: 0x7B3CBB0
	|-Enumerable.<>c__DisplayClass7_0<uint, object, long>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3CC4C Offset: 0x7B3CC4C VA: 0x7B3CC4C
	|-Enumerable.<>c__DisplayClass7_0<uint, object, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3CCE8 Offset: 0x7B3CCE8 VA: 0x7B3CCE8
	|-Enumerable.<>c__DisplayClass7_0<uint, object, sbyte>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3CD84 Offset: 0x7B3CD84 VA: 0x7B3CD84
	|-Enumerable.<>c__DisplayClass7_0<uint, object, float>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3CE20 Offset: 0x7B3CE20 VA: 0x7B3CE20
	|-Enumerable.<>c__DisplayClass7_0<uint, object, uint>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3CEBC Offset: 0x7B3CEBC VA: 0x7B3CEBC
	|-Enumerable.<>c__DisplayClass7_0<uint, object, ulong>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3CF58 Offset: 0x7B3CF58 VA: 0x7B3CF58
	|-Enumerable.<>c__DisplayClass7_0<uint, uint, object>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3CFF4 Offset: 0x7B3CFF4 VA: 0x7B3CFF4
	|-Enumerable.<>c__DisplayClass7_0<uint, uint, uint>.<CombineSelectors>b__0
	|
	|-RVA: 0x7B3D090 Offset: 0x7B3D090 VA: 0x7B3D090
	|-Enumerable.<>c__DisplayClass7_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.<CombineSelectors>b__0
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SelectManyIterator>d__17<TSource, TResult> : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator // TypeDefIndex: 43872
{

	// Fields
	private int <>1__state; // 0x0
	private TResult <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private Func<TSource, IEnumerable<TResult>> selector; // 0x0
	public Func<TSource, IEnumerable<TResult>> <>3__selector; // 0x0
	private IEnumerator<TSource> <>7__wrap1; // 0x0
	private IEnumerator<TResult> <>7__wrap2; // 0x0

	// Properties
	private TResult System.Collections.Generic.IEnumerator<TResult>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5744C Offset: 0x7B5744C VA: 0x7B5744C
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<uint, object>, object>..ctor
	|
	|-RVA: 0x7B581AC Offset: 0x7B581AC VA: 0x7B581AC
	|-Enumerable.<SelectManyIterator>d__17<object, object>..ctor
	|
	|-RVA: 0x7B58F04 Offset: 0x7B58F04 VA: 0x7B58F04
	|-Enumerable.<SelectManyIterator>d__17<object, uint>..ctor
	|
	|-RVA: 0x7B59C94 Offset: 0x7B59C94 VA: 0x7B59C94
	|-Enumerable.<SelectManyIterator>d__17<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B57484 Offset: 0x7B57484 VA: 0x7B57484
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<uint, object>, object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B581E4 Offset: 0x7B581E4 VA: 0x7B581E4
	|-Enumerable.<SelectManyIterator>d__17<object, object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B58F3C Offset: 0x7B58F3C VA: 0x7B58F3C
	|-Enumerable.<SelectManyIterator>d__17<object, uint>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B59D70 Offset: 0x7B59D70 VA: 0x7B59D70
	|-Enumerable.<SelectManyIterator>d__17<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B57714 Offset: 0x7B57714 VA: 0x7B57714
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<uint, object>, object>.MoveNext
	|
	|-RVA: 0x7B58474 Offset: 0x7B58474 VA: 0x7B58474
	|-Enumerable.<SelectManyIterator>d__17<object, object>.MoveNext
	|
	|-RVA: 0x7B591CC Offset: 0x7B591CC VA: 0x7B591CC
	|-Enumerable.<SelectManyIterator>d__17<object, uint>.MoveNext
	|
	|-RVA: 0x7B59FD4 Offset: 0x7B59FD4 VA: 0x7B59FD4
	|-Enumerable.<SelectManyIterator>d__17<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B57E58 Offset: 0x7B57E58 VA: 0x7B57E58
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<uint, object>, object>.<>m__Finally1
	|
	|-RVA: 0x7B58BB0 Offset: 0x7B58BB0 VA: 0x7B58BB0
	|-Enumerable.<SelectManyIterator>d__17<object, object>.<>m__Finally1
	|
	|-RVA: 0x7B598F8 Offset: 0x7B598F8 VA: 0x7B598F8
	|-Enumerable.<SelectManyIterator>d__17<object, uint>.<>m__Finally1
	|
	|-RVA: 0x7B5AC60 Offset: 0x7B5AC60 VA: 0x7B5AC60
	|-Enumerable.<SelectManyIterator>d__17<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.<>m__Finally1
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally2() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B57F38 Offset: 0x7B57F38 VA: 0x7B57F38
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<uint, object>, object>.<>m__Finally2
	|
	|-RVA: 0x7B58C90 Offset: 0x7B58C90 VA: 0x7B58C90
	|-Enumerable.<SelectManyIterator>d__17<object, object>.<>m__Finally2
	|
	|-RVA: 0x7B599D8 Offset: 0x7B599D8 VA: 0x7B599D8
	|-Enumerable.<SelectManyIterator>d__17<object, uint>.<>m__Finally2
	|
	|-RVA: 0x7B5ADFC Offset: 0x7B5ADFC VA: 0x7B5ADFC
	|-Enumerable.<SelectManyIterator>d__17<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.<>m__Finally2
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 6
	private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B58018 Offset: 0x7B58018 VA: 0x7B58018
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<uint, object>, object>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	|
	|-RVA: 0x7B58D70 Offset: 0x7B58D70 VA: 0x7B58D70
	|-Enumerable.<SelectManyIterator>d__17<object, object>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	|
	|-RVA: 0x7B59AB8 Offset: 0x7B59AB8 VA: 0x7B59AB8
	|-Enumerable.<SelectManyIterator>d__17<object, uint>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	|
	|-RVA: 0x7B5AF98 Offset: 0x7B5AF98 VA: 0x7B5AF98
	|-Enumerable.<SelectManyIterator>d__17<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B58020 Offset: 0x7B58020 VA: 0x7B58020
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<uint, object>, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B58D78 Offset: 0x7B58D78 VA: 0x7B58D78
	|-Enumerable.<SelectManyIterator>d__17<object, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B59AC0 Offset: 0x7B59AC0 VA: 0x7B59AC0
	|-Enumerable.<SelectManyIterator>d__17<object, uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B5B024 Offset: 0x7B5B024 VA: 0x7B5B024
	|-Enumerable.<SelectManyIterator>d__17<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B58058 Offset: 0x7B58058 VA: 0x7B58058
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<uint, object>, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B58DB0 Offset: 0x7B58DB0 VA: 0x7B58DB0
	|-Enumerable.<SelectManyIterator>d__17<object, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B59AF8 Offset: 0x7B59AF8 VA: 0x7B59AF8
	|-Enumerable.<SelectManyIterator>d__17<object, uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B5B05C Offset: 0x7B5B05C VA: 0x7B5B05C
	|-Enumerable.<SelectManyIterator>d__17<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B58060 Offset: 0x7B58060 VA: 0x7B58060
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<uint, object>, object>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	|
	|-RVA: 0x7B58DB8 Offset: 0x7B58DB8 VA: 0x7B58DB8
	|-Enumerable.<SelectManyIterator>d__17<object, object>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	|
	|-RVA: 0x7B59B48 Offset: 0x7B59B48 VA: 0x7B59B48
	|-Enumerable.<SelectManyIterator>d__17<object, uint>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	|
	|-RVA: 0x7B5B160 Offset: 0x7B5B160 VA: 0x7B5B160
	|-Enumerable.<SelectManyIterator>d__17<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5816C Offset: 0x7B5816C VA: 0x7B5816C
	|-Enumerable.<SelectManyIterator>d__17<KeyValuePair<uint, object>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B58EC4 Offset: 0x7B58EC4 VA: 0x7B58EC4
	|-Enumerable.<SelectManyIterator>d__17<object, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B59C54 Offset: 0x7B59C54 VA: 0x7B59C54
	|-Enumerable.<SelectManyIterator>d__17<object, uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B5B438 Offset: 0x7B5B438 VA: 0x7B5B438
	|-Enumerable.<SelectManyIterator>d__17<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TakeIterator>d__25<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 43873
{

	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private int count; // 0x0
	public int <>3__count; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private IEnumerator<TSource> <>7__wrap1; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5DFDC Offset: 0x7B5DFDC VA: 0x7B5DFDC
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x7B5E84C Offset: 0x7B5E84C VA: 0x7B5E84C
	|-Enumerable.<TakeIterator>d__25<object>..ctor
	|
	|-RVA: 0x7B5F06C Offset: 0x7B5F06C VA: 0x7B5F06C
	|-Enumerable.<TakeIterator>d__25<uint>..ctor
	|
	|-RVA: 0x7B5F8C4 Offset: 0x7B5F8C4 VA: 0x7B5F8C4
	|-Enumerable.<TakeIterator>d__25<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5E014 Offset: 0x7B5E014 VA: 0x7B5E014
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<object, object>>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B5E884 Offset: 0x7B5E884 VA: 0x7B5E884
	|-Enumerable.<TakeIterator>d__25<object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B5F0A4 Offset: 0x7B5F0A4 VA: 0x7B5F0A4
	|-Enumerable.<TakeIterator>d__25<uint>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B5F9A0 Offset: 0x7B5F9A0 VA: 0x7B5F9A0
	|-Enumerable.<TakeIterator>d__25<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5E138 Offset: 0x7B5E138 VA: 0x7B5E138
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x7B5E9A8 Offset: 0x7B5E9A8 VA: 0x7B5E9A8
	|-Enumerable.<TakeIterator>d__25<object>.MoveNext
	|
	|-RVA: 0x7B5F1C8 Offset: 0x7B5F1C8 VA: 0x7B5F1C8
	|-Enumerable.<TakeIterator>d__25<uint>.MoveNext
	|
	|-RVA: 0x7B5FA74 Offset: 0x7B5FA74 VA: 0x7B5FA74
	|-Enumerable.<TakeIterator>d__25<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5E594 Offset: 0x7B5E594 VA: 0x7B5E594
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<object, object>>.<>m__Finally1
	|
	|-RVA: 0x7B5EE00 Offset: 0x7B5EE00 VA: 0x7B5EE00
	|-Enumerable.<TakeIterator>d__25<object>.<>m__Finally1
	|
	|-RVA: 0x7B5F610 Offset: 0x7B5F610 VA: 0x7B5F610
	|-Enumerable.<TakeIterator>d__25<uint>.<>m__Finally1
	|
	|-RVA: 0x7B6023C Offset: 0x7B6023C VA: 0x7B6023C
	|-Enumerable.<TakeIterator>d__25<__Il2CppFullySharedGenericType>.<>m__Finally1
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5E674 Offset: 0x7B5E674 VA: 0x7B5E674
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<object, object>>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B5EEE0 Offset: 0x7B5EEE0 VA: 0x7B5EEE0
	|-Enumerable.<TakeIterator>d__25<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B5F6F0 Offset: 0x7B5F6F0 VA: 0x7B5F6F0
	|-Enumerable.<TakeIterator>d__25<uint>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B603D8 Offset: 0x7B603D8 VA: 0x7B603D8
	|-Enumerable.<TakeIterator>d__25<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5E680 Offset: 0x7B5E680 VA: 0x7B5E680
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B5EEE8 Offset: 0x7B5EEE8 VA: 0x7B5EEE8
	|-Enumerable.<TakeIterator>d__25<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B5F6F8 Offset: 0x7B5F6F8 VA: 0x7B5F6F8
	|-Enumerable.<TakeIterator>d__25<uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B60464 Offset: 0x7B60464 VA: 0x7B60464
	|-Enumerable.<TakeIterator>d__25<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5E6B8 Offset: 0x7B5E6B8 VA: 0x7B5E6B8
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B5EF20 Offset: 0x7B5EF20 VA: 0x7B5EF20
	|-Enumerable.<TakeIterator>d__25<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B5F730 Offset: 0x7B5F730 VA: 0x7B5F730
	|-Enumerable.<TakeIterator>d__25<uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B6049C Offset: 0x7B6049C VA: 0x7B6049C
	|-Enumerable.<TakeIterator>d__25<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5E708 Offset: 0x7B5E708 VA: 0x7B5E708
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<object, object>>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B5EF28 Offset: 0x7B5EF28 VA: 0x7B5EF28
	|-Enumerable.<TakeIterator>d__25<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B5F780 Offset: 0x7B5F780 VA: 0x7B5F780
	|-Enumerable.<TakeIterator>d__25<uint>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B605A0 Offset: 0x7B605A0 VA: 0x7B605A0
	|-Enumerable.<TakeIterator>d__25<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5E80C Offset: 0x7B5E80C VA: 0x7B5E80C
	|-Enumerable.<TakeIterator>d__25<KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B5F02C Offset: 0x7B5F02C VA: 0x7B5F02C
	|-Enumerable.<TakeIterator>d__25<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B5F884 Offset: 0x7B5F884 VA: 0x7B5F884
	|-Enumerable.<TakeIterator>d__25<uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B60878 Offset: 0x7B60878 VA: 0x7B60878
	|-Enumerable.<TakeIterator>d__25<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SkipIterator>d__31<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 43874
{

	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private int count; // 0x0
	public int <>3__count; // 0x0
	private IEnumerator<TSource> <e>5__2; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5B4B4 Offset: 0x7B5B4B4 VA: 0x7B5B4B4
	|-Enumerable.<SkipIterator>d__31<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x7B5BDA0 Offset: 0x7B5BDA0 VA: 0x7B5BDA0
	|-Enumerable.<SkipIterator>d__31<object>..ctor
	|
	|-RVA: 0x7B5C638 Offset: 0x7B5C638 VA: 0x7B5C638
	|-Enumerable.<SkipIterator>d__31<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5B4EC Offset: 0x7B5B4EC VA: 0x7B5B4EC
	|-Enumerable.<SkipIterator>d__31<KeyValuePair<object, object>>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B5BDD8 Offset: 0x7B5BDD8 VA: 0x7B5BDD8
	|-Enumerable.<SkipIterator>d__31<object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B5C714 Offset: 0x7B5C714 VA: 0x7B5C714
	|-Enumerable.<SkipIterator>d__31<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5B610 Offset: 0x7B5B610 VA: 0x7B5B610
	|-Enumerable.<SkipIterator>d__31<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x7B5BEFC Offset: 0x7B5BEFC VA: 0x7B5BEFC
	|-Enumerable.<SkipIterator>d__31<object>.MoveNext
	|
	|-RVA: 0x7B5C7E8 Offset: 0x7B5C7E8 VA: 0x7B5C7E8
	|-Enumerable.<SkipIterator>d__31<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5BAE8 Offset: 0x7B5BAE8 VA: 0x7B5BAE8
	|-Enumerable.<SkipIterator>d__31<KeyValuePair<object, object>>.<>m__Finally1
	|
	|-RVA: 0x7B5C3CC Offset: 0x7B5C3CC VA: 0x7B5C3CC
	|-Enumerable.<SkipIterator>d__31<object>.<>m__Finally1
	|
	|-RVA: 0x7B5D098 Offset: 0x7B5D098 VA: 0x7B5D098
	|-Enumerable.<SkipIterator>d__31<__Il2CppFullySharedGenericType>.<>m__Finally1
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5BBC8 Offset: 0x7B5BBC8 VA: 0x7B5BBC8
	|-Enumerable.<SkipIterator>d__31<KeyValuePair<object, object>>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B5C4AC Offset: 0x7B5C4AC VA: 0x7B5C4AC
	|-Enumerable.<SkipIterator>d__31<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B5D234 Offset: 0x7B5D234 VA: 0x7B5D234
	|-Enumerable.<SkipIterator>d__31<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5BBD4 Offset: 0x7B5BBD4 VA: 0x7B5BBD4
	|-Enumerable.<SkipIterator>d__31<KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B5C4B4 Offset: 0x7B5C4B4 VA: 0x7B5C4B4
	|-Enumerable.<SkipIterator>d__31<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B5D2C0 Offset: 0x7B5D2C0 VA: 0x7B5D2C0
	|-Enumerable.<SkipIterator>d__31<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5BC0C Offset: 0x7B5BC0C VA: 0x7B5BC0C
	|-Enumerable.<SkipIterator>d__31<KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B5C4EC Offset: 0x7B5C4EC VA: 0x7B5C4EC
	|-Enumerable.<SkipIterator>d__31<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B5D2F8 Offset: 0x7B5D2F8 VA: 0x7B5D2F8
	|-Enumerable.<SkipIterator>d__31<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5BC5C Offset: 0x7B5BC5C VA: 0x7B5BC5C
	|-Enumerable.<SkipIterator>d__31<KeyValuePair<object, object>>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B5C4F4 Offset: 0x7B5C4F4 VA: 0x7B5C4F4
	|-Enumerable.<SkipIterator>d__31<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B5D3FC Offset: 0x7B5D3FC VA: 0x7B5D3FC
	|-Enumerable.<SkipIterator>d__31<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B5BD60 Offset: 0x7B5BD60 VA: 0x7B5BD60
	|-Enumerable.<SkipIterator>d__31<KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B5C5F8 Offset: 0x7B5C5F8 VA: 0x7B5C5F8
	|-Enumerable.<SkipIterator>d__31<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B5D6D4 Offset: 0x7B5D6D4 VA: 0x7B5D6D4
	|-Enumerable.<SkipIterator>d__31<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ConcatIterator>d__59<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 43875
{

	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEnumerable<TSource> first; // 0x0
	public IEnumerable<TSource> <>3__first; // 0x0
	private IEnumerable<TSource> second; // 0x0
	public IEnumerable<TSource> <>3__second; // 0x0
	private IEnumerator<TSource> <>7__wrap1; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3EA20 Offset: 0x7B3EA20 VA: 0x7B3EA20
	|-Enumerable.<ConcatIterator>d__59<object>..ctor
	|
	|-RVA: 0x7B3F6C0 Offset: 0x7B3F6C0 VA: 0x7B3F6C0
	|-Enumerable.<ConcatIterator>d__59<uint>..ctor
	|
	|-RVA: 0x7B40380 Offset: 0x7B40380 VA: 0x7B40380
	|-Enumerable.<ConcatIterator>d__59<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3EA58 Offset: 0x7B3EA58 VA: 0x7B3EA58
	|-Enumerable.<ConcatIterator>d__59<object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B3F6F8 Offset: 0x7B3F6F8 VA: 0x7B3F6F8
	|-Enumerable.<ConcatIterator>d__59<uint>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4045C Offset: 0x7B4045C VA: 0x7B4045C
	|-Enumerable.<ConcatIterator>d__59<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3EC4C Offset: 0x7B3EC4C VA: 0x7B3EC4C
	|-Enumerable.<ConcatIterator>d__59<object>.MoveNext
	|
	|-RVA: 0x7B3F8EC Offset: 0x7B3F8EC VA: 0x7B3F8EC
	|-Enumerable.<ConcatIterator>d__59<uint>.MoveNext
	|
	|-RVA: 0x7B405A4 Offset: 0x7B405A4 VA: 0x7B405A4
	|-Enumerable.<ConcatIterator>d__59<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3F36C Offset: 0x7B3F36C VA: 0x7B3F36C
	|-Enumerable.<ConcatIterator>d__59<object>.<>m__Finally1
	|
	|-RVA: 0x7B3FFE4 Offset: 0x7B3FFE4 VA: 0x7B3FFE4
	|-Enumerable.<ConcatIterator>d__59<uint>.<>m__Finally1
	|
	|-RVA: 0x7B411C4 Offset: 0x7B411C4 VA: 0x7B411C4
	|-Enumerable.<ConcatIterator>d__59<__Il2CppFullySharedGenericType>.<>m__Finally1
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally2() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3F44C Offset: 0x7B3F44C VA: 0x7B3F44C
	|-Enumerable.<ConcatIterator>d__59<object>.<>m__Finally2
	|
	|-RVA: 0x7B400C4 Offset: 0x7B400C4 VA: 0x7B400C4
	|-Enumerable.<ConcatIterator>d__59<uint>.<>m__Finally2
	|
	|-RVA: 0x7B41360 Offset: 0x7B41360 VA: 0x7B41360
	|-Enumerable.<ConcatIterator>d__59<__Il2CppFullySharedGenericType>.<>m__Finally2
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3F52C Offset: 0x7B3F52C VA: 0x7B3F52C
	|-Enumerable.<ConcatIterator>d__59<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B401A4 Offset: 0x7B401A4 VA: 0x7B401A4
	|-Enumerable.<ConcatIterator>d__59<uint>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B414FC Offset: 0x7B414FC VA: 0x7B414FC
	|-Enumerable.<ConcatIterator>d__59<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3F534 Offset: 0x7B3F534 VA: 0x7B3F534
	|-Enumerable.<ConcatIterator>d__59<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B401AC Offset: 0x7B401AC VA: 0x7B401AC
	|-Enumerable.<ConcatIterator>d__59<uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B41588 Offset: 0x7B41588 VA: 0x7B41588
	|-Enumerable.<ConcatIterator>d__59<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3F56C Offset: 0x7B3F56C VA: 0x7B3F56C
	|-Enumerable.<ConcatIterator>d__59<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B401E4 Offset: 0x7B401E4 VA: 0x7B401E4
	|-Enumerable.<ConcatIterator>d__59<uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B415C0 Offset: 0x7B415C0 VA: 0x7B415C0
	|-Enumerable.<ConcatIterator>d__59<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3F574 Offset: 0x7B3F574 VA: 0x7B3F574
	|-Enumerable.<ConcatIterator>d__59<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B40234 Offset: 0x7B40234 VA: 0x7B40234
	|-Enumerable.<ConcatIterator>d__59<uint>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B416C4 Offset: 0x7B416C4 VA: 0x7B416C4
	|-Enumerable.<ConcatIterator>d__59<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3F680 Offset: 0x7B3F680 VA: 0x7B3F680
	|-Enumerable.<ConcatIterator>d__59<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B40340 Offset: 0x7B40340 VA: 0x7B40340
	|-Enumerable.<ConcatIterator>d__59<uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B4199C Offset: 0x7B4199C VA: 0x7B4199C
	|-Enumerable.<ConcatIterator>d__59<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DistinctIterator>d__68<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 43876
{

	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEqualityComparer<TSource> comparer; // 0x0
	public IEqualityComparer<TSource> <>3__comparer; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private Set<TSource> <set>5__2; // 0x0
	private IEnumerator<TSource> <>7__wrap2; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B434EC Offset: 0x7B434EC VA: 0x7B434EC
	|-Enumerable.<DistinctIterator>d__68<long>..ctor
	|
	|-RVA: 0x7B43DF0 Offset: 0x7B43DF0 VA: 0x7B43DF0
	|-Enumerable.<DistinctIterator>d__68<object>..ctor
	|
	|-RVA: 0x7B446BC Offset: 0x7B446BC VA: 0x7B446BC
	|-Enumerable.<DistinctIterator>d__68<uint>..ctor
	|
	|-RVA: 0x7B44FBC Offset: 0x7B44FBC VA: 0x7B44FBC
	|-Enumerable.<DistinctIterator>d__68<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B43524 Offset: 0x7B43524 VA: 0x7B43524
	|-Enumerable.<DistinctIterator>d__68<long>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B43E28 Offset: 0x7B43E28 VA: 0x7B43E28
	|-Enumerable.<DistinctIterator>d__68<object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B446F4 Offset: 0x7B446F4 VA: 0x7B446F4
	|-Enumerable.<DistinctIterator>d__68<uint>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B45098 Offset: 0x7B45098 VA: 0x7B45098
	|-Enumerable.<DistinctIterator>d__68<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B43648 Offset: 0x7B43648 VA: 0x7B43648
	|-Enumerable.<DistinctIterator>d__68<long>.MoveNext
	|
	|-RVA: 0x7B43F4C Offset: 0x7B43F4C VA: 0x7B43F4C
	|-Enumerable.<DistinctIterator>d__68<object>.MoveNext
	|
	|-RVA: 0x7B44818 Offset: 0x7B44818 VA: 0x7B44818
	|-Enumerable.<DistinctIterator>d__68<uint>.MoveNext
	|
	|-RVA: 0x7B4516C Offset: 0x7B4516C VA: 0x7B4516C
	|-Enumerable.<DistinctIterator>d__68<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B43B34 Offset: 0x7B43B34 VA: 0x7B43B34
	|-Enumerable.<DistinctIterator>d__68<long>.<>m__Finally1
	|
	|-RVA: 0x7B44448 Offset: 0x7B44448 VA: 0x7B44448
	|-Enumerable.<DistinctIterator>d__68<object>.<>m__Finally1
	|
	|-RVA: 0x7B44D00 Offset: 0x7B44D00 VA: 0x7B44D00
	|-Enumerable.<DistinctIterator>d__68<uint>.<>m__Finally1
	|
	|-RVA: 0x7B45B0C Offset: 0x7B45B0C VA: 0x7B45B0C
	|-Enumerable.<DistinctIterator>d__68<__Il2CppFullySharedGenericType>.<>m__Finally1
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B43C14 Offset: 0x7B43C14 VA: 0x7B43C14
	|-Enumerable.<DistinctIterator>d__68<long>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B44528 Offset: 0x7B44528 VA: 0x7B44528
	|-Enumerable.<DistinctIterator>d__68<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B44DE0 Offset: 0x7B44DE0 VA: 0x7B44DE0
	|-Enumerable.<DistinctIterator>d__68<uint>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B45CA8 Offset: 0x7B45CA8 VA: 0x7B45CA8
	|-Enumerable.<DistinctIterator>d__68<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B43C1C Offset: 0x7B43C1C VA: 0x7B43C1C
	|-Enumerable.<DistinctIterator>d__68<long>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B44530 Offset: 0x7B44530 VA: 0x7B44530
	|-Enumerable.<DistinctIterator>d__68<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B44DE8 Offset: 0x7B44DE8 VA: 0x7B44DE8
	|-Enumerable.<DistinctIterator>d__68<uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B45D34 Offset: 0x7B45D34 VA: 0x7B45D34
	|-Enumerable.<DistinctIterator>d__68<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B43C54 Offset: 0x7B43C54 VA: 0x7B43C54
	|-Enumerable.<DistinctIterator>d__68<long>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B44568 Offset: 0x7B44568 VA: 0x7B44568
	|-Enumerable.<DistinctIterator>d__68<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B44E20 Offset: 0x7B44E20 VA: 0x7B44E20
	|-Enumerable.<DistinctIterator>d__68<uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B45D6C Offset: 0x7B45D6C VA: 0x7B45D6C
	|-Enumerable.<DistinctIterator>d__68<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B43CA4 Offset: 0x7B43CA4 VA: 0x7B43CA4
	|-Enumerable.<DistinctIterator>d__68<long>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B44570 Offset: 0x7B44570 VA: 0x7B44570
	|-Enumerable.<DistinctIterator>d__68<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B44E70 Offset: 0x7B44E70 VA: 0x7B44E70
	|-Enumerable.<DistinctIterator>d__68<uint>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B45E70 Offset: 0x7B45E70 VA: 0x7B45E70
	|-Enumerable.<DistinctIterator>d__68<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B43DB0 Offset: 0x7B43DB0 VA: 0x7B43DB0
	|-Enumerable.<DistinctIterator>d__68<long>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B4467C Offset: 0x7B4467C VA: 0x7B4467C
	|-Enumerable.<DistinctIterator>d__68<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B44F7C Offset: 0x7B44F7C VA: 0x7B44F7C
	|-Enumerable.<DistinctIterator>d__68<uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B46148 Offset: 0x7B46148 VA: 0x7B46148
	|-Enumerable.<DistinctIterator>d__68<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UnionIterator>d__71<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 43877
{

	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEqualityComparer<TSource> comparer; // 0x0
	public IEqualityComparer<TSource> <>3__comparer; // 0x0
	private IEnumerable<TSource> first; // 0x0
	public IEnumerable<TSource> <>3__first; // 0x0
	private IEnumerable<TSource> second; // 0x0
	public IEnumerable<TSource> <>3__second; // 0x0
	private Set<TSource> <set>5__2; // 0x0
	private IEnumerator<TSource> <>7__wrap2; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B608F4 Offset: 0x7B608F4 VA: 0x7B608F4
	|-Enumerable.<UnionIterator>d__71<long>..ctor
	|
	|-RVA: 0x7B616F0 Offset: 0x7B616F0 VA: 0x7B616F0
	|-Enumerable.<UnionIterator>d__71<object>..ctor
	|
	|-RVA: 0x7B624C8 Offset: 0x7B624C8 VA: 0x7B624C8
	|-Enumerable.<UnionIterator>d__71<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B6092C Offset: 0x7B6092C VA: 0x7B6092C
	|-Enumerable.<UnionIterator>d__71<long>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B61728 Offset: 0x7B61728 VA: 0x7B61728
	|-Enumerable.<UnionIterator>d__71<object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B625A4 Offset: 0x7B625A4 VA: 0x7B625A4
	|-Enumerable.<UnionIterator>d__71<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B60B20 Offset: 0x7B60B20 VA: 0x7B60B20
	|-Enumerable.<UnionIterator>d__71<long>.MoveNext
	|
	|-RVA: 0x7B6191C Offset: 0x7B6191C VA: 0x7B6191C
	|-Enumerable.<UnionIterator>d__71<object>.MoveNext
	|
	|-RVA: 0x7B626EC Offset: 0x7B626EC VA: 0x7B626EC
	|-Enumerable.<UnionIterator>d__71<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B61344 Offset: 0x7B61344 VA: 0x7B61344
	|-Enumerable.<UnionIterator>d__71<long>.<>m__Finally1
	|
	|-RVA: 0x7B62164 Offset: 0x7B62164 VA: 0x7B62164
	|-Enumerable.<UnionIterator>d__71<object>.<>m__Finally1
	|
	|-RVA: 0x7B636A4 Offset: 0x7B636A4 VA: 0x7B636A4
	|-Enumerable.<UnionIterator>d__71<__Il2CppFullySharedGenericType>.<>m__Finally1
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally2() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B61424 Offset: 0x7B61424 VA: 0x7B61424
	|-Enumerable.<UnionIterator>d__71<long>.<>m__Finally2
	|
	|-RVA: 0x7B62244 Offset: 0x7B62244 VA: 0x7B62244
	|-Enumerable.<UnionIterator>d__71<object>.<>m__Finally2
	|
	|-RVA: 0x7B63840 Offset: 0x7B63840 VA: 0x7B63840
	|-Enumerable.<UnionIterator>d__71<__Il2CppFullySharedGenericType>.<>m__Finally2
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B61504 Offset: 0x7B61504 VA: 0x7B61504
	|-Enumerable.<UnionIterator>d__71<long>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B62324 Offset: 0x7B62324 VA: 0x7B62324
	|-Enumerable.<UnionIterator>d__71<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B639DC Offset: 0x7B639DC VA: 0x7B639DC
	|-Enumerable.<UnionIterator>d__71<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B6150C Offset: 0x7B6150C VA: 0x7B6150C
	|-Enumerable.<UnionIterator>d__71<long>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B6232C Offset: 0x7B6232C VA: 0x7B6232C
	|-Enumerable.<UnionIterator>d__71<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B63A68 Offset: 0x7B63A68 VA: 0x7B63A68
	|-Enumerable.<UnionIterator>d__71<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B61544 Offset: 0x7B61544 VA: 0x7B61544
	|-Enumerable.<UnionIterator>d__71<long>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B62364 Offset: 0x7B62364 VA: 0x7B62364
	|-Enumerable.<UnionIterator>d__71<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B63AA0 Offset: 0x7B63AA0 VA: 0x7B63AA0
	|-Enumerable.<UnionIterator>d__71<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B61594 Offset: 0x7B61594 VA: 0x7B61594
	|-Enumerable.<UnionIterator>d__71<long>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B6236C Offset: 0x7B6236C VA: 0x7B6236C
	|-Enumerable.<UnionIterator>d__71<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B63BA4 Offset: 0x7B63BA4 VA: 0x7B63BA4
	|-Enumerable.<UnionIterator>d__71<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B616B0 Offset: 0x7B616B0 VA: 0x7B616B0
	|-Enumerable.<UnionIterator>d__71<long>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B62488 Offset: 0x7B62488 VA: 0x7B62488
	|-Enumerable.<UnionIterator>d__71<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B63F00 Offset: 0x7B63F00 VA: 0x7B63F00
	|-Enumerable.<UnionIterator>d__71<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IntersectIterator>d__74<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 43878
{

	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEqualityComparer<TSource> comparer; // 0x0
	public IEqualityComparer<TSource> <>3__comparer; // 0x0
	private IEnumerable<TSource> second; // 0x0
	public IEnumerable<TSource> <>3__second; // 0x0
	private IEnumerable<TSource> first; // 0x0
	public IEnumerable<TSource> <>3__first; // 0x0
	private Set<TSource> <set>5__2; // 0x0
	private IEnumerator<TSource> <>7__wrap2; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B50384 Offset: 0x7B50384 VA: 0x7B50384
	|-Enumerable.<IntersectIterator>d__74<object>..ctor
	|
	|-RVA: 0x7B50FA8 Offset: 0x7B50FA8 VA: 0x7B50FA8
	|-Enumerable.<IntersectIterator>d__74<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B503BC Offset: 0x7B503BC VA: 0x7B503BC
	|-Enumerable.<IntersectIterator>d__74<object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B51084 Offset: 0x7B51084 VA: 0x7B51084
	|-Enumerable.<IntersectIterator>d__74<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B504E0 Offset: 0x7B504E0 VA: 0x7B504E0
	|-Enumerable.<IntersectIterator>d__74<object>.MoveNext
	|
	|-RVA: 0x7B51158 Offset: 0x7B51158 VA: 0x7B51158
	|-Enumerable.<IntersectIterator>d__74<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B50D24 Offset: 0x7B50D24 VA: 0x7B50D24
	|-Enumerable.<IntersectIterator>d__74<object>.<>m__Finally1
	|
	|-RVA: 0x7B51F74 Offset: 0x7B51F74 VA: 0x7B51F74
	|-Enumerable.<IntersectIterator>d__74<__Il2CppFullySharedGenericType>.<>m__Finally1
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B50E04 Offset: 0x7B50E04 VA: 0x7B50E04
	|-Enumerable.<IntersectIterator>d__74<object>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B52110 Offset: 0x7B52110 VA: 0x7B52110
	|-Enumerable.<IntersectIterator>d__74<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B50E0C Offset: 0x7B50E0C VA: 0x7B50E0C
	|-Enumerable.<IntersectIterator>d__74<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B5219C Offset: 0x7B5219C VA: 0x7B5219C
	|-Enumerable.<IntersectIterator>d__74<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B50E44 Offset: 0x7B50E44 VA: 0x7B50E44
	|-Enumerable.<IntersectIterator>d__74<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B521D4 Offset: 0x7B521D4 VA: 0x7B521D4
	|-Enumerable.<IntersectIterator>d__74<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B50E4C Offset: 0x7B50E4C VA: 0x7B50E4C
	|-Enumerable.<IntersectIterator>d__74<object>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B522D8 Offset: 0x7B522D8 VA: 0x7B522D8
	|-Enumerable.<IntersectIterator>d__74<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B50F68 Offset: 0x7B50F68 VA: 0x7B50F68
	|-Enumerable.<IntersectIterator>d__74<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B52634 Offset: 0x7B52634 VA: 0x7B52634
	|-Enumerable.<IntersectIterator>d__74<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ExceptIterator>d__77<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 43879
{

	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEqualityComparer<TSource> comparer; // 0x0
	public IEqualityComparer<TSource> <>3__comparer; // 0x0
	private IEnumerable<TSource> second; // 0x0
	public IEnumerable<TSource> <>3__second; // 0x0
	private IEnumerable<TSource> first; // 0x0
	public IEnumerable<TSource> <>3__first; // 0x0
	private Set<TSource> <set>5__2; // 0x0
	private IEnumerator<TSource> <>7__wrap2; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B461C4 Offset: 0x7B461C4 VA: 0x7B461C4
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x7B46E44 Offset: 0x7B46E44 VA: 0x7B46E44
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x7B47AC4 Offset: 0x7B47AC4 VA: 0x7B47AC4
	|-Enumerable.<ExceptIterator>d__77<long>..ctor
	|
	|-RVA: 0x7B48720 Offset: 0x7B48720 VA: 0x7B48720
	|-Enumerable.<ExceptIterator>d__77<uint>..ctor
	|
	|-RVA: 0x7B49378 Offset: 0x7B49378 VA: 0x7B49378
	|-Enumerable.<ExceptIterator>d__77<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B461FC Offset: 0x7B461FC VA: 0x7B461FC
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, bool>>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B46E7C Offset: 0x7B46E7C VA: 0x7B46E7C
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, object>>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B47AFC Offset: 0x7B47AFC VA: 0x7B47AFC
	|-Enumerable.<ExceptIterator>d__77<long>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B48758 Offset: 0x7B48758 VA: 0x7B48758
	|-Enumerable.<ExceptIterator>d__77<uint>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B49454 Offset: 0x7B49454 VA: 0x7B49454
	|-Enumerable.<ExceptIterator>d__77<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B46320 Offset: 0x7B46320 VA: 0x7B46320
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, bool>>.MoveNext
	|
	|-RVA: 0x7B46FA0 Offset: 0x7B46FA0 VA: 0x7B46FA0
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x7B47C20 Offset: 0x7B47C20 VA: 0x7B47C20
	|-Enumerable.<ExceptIterator>d__77<long>.MoveNext
	|
	|-RVA: 0x7B4887C Offset: 0x7B4887C VA: 0x7B4887C
	|-Enumerable.<ExceptIterator>d__77<uint>.MoveNext
	|
	|-RVA: 0x7B49528 Offset: 0x7B49528 VA: 0x7B49528
	|-Enumerable.<ExceptIterator>d__77<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B46B74 Offset: 0x7B46B74 VA: 0x7B46B74
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, bool>>.<>m__Finally1
	|
	|-RVA: 0x7B477F4 Offset: 0x7B477F4 VA: 0x7B477F4
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, object>>.<>m__Finally1
	|
	|-RVA: 0x7B48454 Offset: 0x7B48454 VA: 0x7B48454
	|-Enumerable.<ExceptIterator>d__77<long>.<>m__Finally1
	|
	|-RVA: 0x7B490AC Offset: 0x7B490AC VA: 0x7B490AC
	|-Enumerable.<ExceptIterator>d__77<uint>.<>m__Finally1
	|
	|-RVA: 0x7B4A318 Offset: 0x7B4A318 VA: 0x7B4A318
	|-Enumerable.<ExceptIterator>d__77<__Il2CppFullySharedGenericType>.<>m__Finally1
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B46C54 Offset: 0x7B46C54 VA: 0x7B46C54
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, bool>>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B478D4 Offset: 0x7B478D4 VA: 0x7B478D4
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, object>>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B48534 Offset: 0x7B48534 VA: 0x7B48534
	|-Enumerable.<ExceptIterator>d__77<long>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B4918C Offset: 0x7B4918C VA: 0x7B4918C
	|-Enumerable.<ExceptIterator>d__77<uint>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B4A4B4 Offset: 0x7B4A4B4 VA: 0x7B4A4B4
	|-Enumerable.<ExceptIterator>d__77<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B46C60 Offset: 0x7B46C60 VA: 0x7B46C60
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B478E0 Offset: 0x7B478E0 VA: 0x7B478E0
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4853C Offset: 0x7B4853C VA: 0x7B4853C
	|-Enumerable.<ExceptIterator>d__77<long>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B49194 Offset: 0x7B49194 VA: 0x7B49194
	|-Enumerable.<ExceptIterator>d__77<uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4A540 Offset: 0x7B4A540 VA: 0x7B4A540
	|-Enumerable.<ExceptIterator>d__77<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B46C98 Offset: 0x7B46C98 VA: 0x7B46C98
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B47918 Offset: 0x7B47918 VA: 0x7B47918
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B48574 Offset: 0x7B48574 VA: 0x7B48574
	|-Enumerable.<ExceptIterator>d__77<long>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B491CC Offset: 0x7B491CC VA: 0x7B491CC
	|-Enumerable.<ExceptIterator>d__77<uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4A578 Offset: 0x7B4A578 VA: 0x7B4A578
	|-Enumerable.<ExceptIterator>d__77<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B46CE8 Offset: 0x7B46CE8 VA: 0x7B46CE8
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, bool>>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B47968 Offset: 0x7B47968 VA: 0x7B47968
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, object>>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B485C4 Offset: 0x7B485C4 VA: 0x7B485C4
	|-Enumerable.<ExceptIterator>d__77<long>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B4921C Offset: 0x7B4921C VA: 0x7B4921C
	|-Enumerable.<ExceptIterator>d__77<uint>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B4A67C Offset: 0x7B4A67C VA: 0x7B4A67C
	|-Enumerable.<ExceptIterator>d__77<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B46E04 Offset: 0x7B46E04 VA: 0x7B46E04
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, bool>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B47A84 Offset: 0x7B47A84 VA: 0x7B47A84
	|-Enumerable.<ExceptIterator>d__77<KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B486E0 Offset: 0x7B486E0 VA: 0x7B486E0
	|-Enumerable.<ExceptIterator>d__77<long>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B49338 Offset: 0x7B49338 VA: 0x7B49338
	|-Enumerable.<ExceptIterator>d__77<uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B4A9D8 Offset: 0x7B4A9D8 VA: 0x7B4A9D8
	|-Enumerable.<ExceptIterator>d__77<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ReverseIterator>d__79<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 43880
{

	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private Buffer<TSource> <buffer>5__2; // 0x0
	private int <i>5__3; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B54968 Offset: 0x7B54968 VA: 0x7B54968
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x7B54C6C Offset: 0x7B54C6C VA: 0x7B54C6C
	|-Enumerable.<ReverseIterator>d__79<ulong>..ctor
	|
	|-RVA: 0x7B54F60 Offset: 0x7B54F60 VA: 0x7B54F60
	|-Enumerable.<ReverseIterator>d__79<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B549A0 Offset: 0x7B549A0 VA: 0x7B549A0
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<uint, object>>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B54CA4 Offset: 0x7B54CA4 VA: 0x7B54CA4
	|-Enumerable.<ReverseIterator>d__79<ulong>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B5503C Offset: 0x7B5503C VA: 0x7B5503C
	|-Enumerable.<ReverseIterator>d__79<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B549A4 Offset: 0x7B549A4 VA: 0x7B549A4
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<uint, object>>.MoveNext
	|
	|-RVA: 0x7B54CA8 Offset: 0x7B54CA8 VA: 0x7B54CA8
	|-Enumerable.<ReverseIterator>d__79<ulong>.MoveNext
	|
	|-RVA: 0x7B55040 Offset: 0x7B55040 VA: 0x7B55040
	|-Enumerable.<ReverseIterator>d__79<__Il2CppFullySharedGenericType>.MoveNext
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B54A9C Offset: 0x7B54A9C VA: 0x7B54A9C
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<uint, object>>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B54D94 Offset: 0x7B54D94 VA: 0x7B54D94
	|-Enumerable.<ReverseIterator>d__79<ulong>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B554B8 Offset: 0x7B554B8 VA: 0x7B554B8
	|-Enumerable.<ReverseIterator>d__79<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B54AA8 Offset: 0x7B54AA8 VA: 0x7B54AA8
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<uint, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B54D9C Offset: 0x7B54D9C VA: 0x7B54D9C
	|-Enumerable.<ReverseIterator>d__79<ulong>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B55544 Offset: 0x7B55544 VA: 0x7B55544
	|-Enumerable.<ReverseIterator>d__79<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B54AE0 Offset: 0x7B54AE0 VA: 0x7B54AE0
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<uint, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B54DD4 Offset: 0x7B54DD4 VA: 0x7B54DD4
	|-Enumerable.<ReverseIterator>d__79<ulong>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B5557C Offset: 0x7B5557C VA: 0x7B5557C
	|-Enumerable.<ReverseIterator>d__79<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B54B30 Offset: 0x7B54B30 VA: 0x7B54B30
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<uint, object>>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B54E24 Offset: 0x7B54E24 VA: 0x7B54E24
	|-Enumerable.<ReverseIterator>d__79<ulong>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B55680 Offset: 0x7B55680 VA: 0x7B55680
	|-Enumerable.<ReverseIterator>d__79<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B54C2C Offset: 0x7B54C2C VA: 0x7B54C2C
	|-Enumerable.<ReverseIterator>d__79<KeyValuePair<uint, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B54F20 Offset: 0x7B54F20 VA: 0x7B54F20
	|-Enumerable.<ReverseIterator>d__79<ulong>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B558CC Offset: 0x7B558CC VA: 0x7B558CC
	|-Enumerable.<ReverseIterator>d__79<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DefaultIfEmptyIterator>d__95<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator // TypeDefIndex: 43881
{

	// Fields
	private int <>1__state; // 0x0
	private TSource <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEnumerable<TSource> source; // 0x0
	public IEnumerable<TSource> <>3__source; // 0x0
	private TSource defaultValue; // 0x0
	public TSource <>3__defaultValue; // 0x0
	private IEnumerator<TSource> <e>5__2; // 0x0

	// Properties
	private TSource System.Collections.Generic.IEnumerator<TSource>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B41A18 Offset: 0x7B41A18 VA: 0x7B41A18
	|-Enumerable.<DefaultIfEmptyIterator>d__95<float>..ctor
	|
	|-RVA: 0x7B42314 Offset: 0x7B42314 VA: 0x7B42314
	|-Enumerable.<DefaultIfEmptyIterator>d__95<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B41A50 Offset: 0x7B41A50 VA: 0x7B41A50
	|-Enumerable.<DefaultIfEmptyIterator>d__95<float>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B423F0 Offset: 0x7B423F0 VA: 0x7B423F0
	|-Enumerable.<DefaultIfEmptyIterator>d__95<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B41B88 Offset: 0x7B41B88 VA: 0x7B41B88
	|-Enumerable.<DefaultIfEmptyIterator>d__95<float>.MoveNext
	|
	|-RVA: 0x7B424D8 Offset: 0x7B424D8 VA: 0x7B424D8
	|-Enumerable.<DefaultIfEmptyIterator>d__95<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B42060 Offset: 0x7B42060 VA: 0x7B42060
	|-Enumerable.<DefaultIfEmptyIterator>d__95<float>.<>m__Finally1
	|
	|-RVA: 0x7B42DCC Offset: 0x7B42DCC VA: 0x7B42DCC
	|-Enumerable.<DefaultIfEmptyIterator>d__95<__Il2CppFullySharedGenericType>.<>m__Finally1
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 6
	private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B42140 Offset: 0x7B42140 VA: 0x7B42140
	|-Enumerable.<DefaultIfEmptyIterator>d__95<float>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	|
	|-RVA: 0x7B42F68 Offset: 0x7B42F68 VA: 0x7B42F68
	|-Enumerable.<DefaultIfEmptyIterator>d__95<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TSource>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B42148 Offset: 0x7B42148 VA: 0x7B42148
	|-Enumerable.<DefaultIfEmptyIterator>d__95<float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B42FF4 Offset: 0x7B42FF4 VA: 0x7B42FF4
	|-Enumerable.<DefaultIfEmptyIterator>d__95<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B42180 Offset: 0x7B42180 VA: 0x7B42180
	|-Enumerable.<DefaultIfEmptyIterator>d__95<float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4302C Offset: 0x7B4302C VA: 0x7B4302C
	|-Enumerable.<DefaultIfEmptyIterator>d__95<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B421D0 Offset: 0x7B421D0 VA: 0x7B421D0
	|-Enumerable.<DefaultIfEmptyIterator>d__95<float>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	|
	|-RVA: 0x7B43130 Offset: 0x7B43130 VA: 0x7B43130
	|-Enumerable.<DefaultIfEmptyIterator>d__95<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TSource>.GetEnumerator
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B422D4 Offset: 0x7B422D4 VA: 0x7B422D4
	|-Enumerable.<DefaultIfEmptyIterator>d__95<float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B43470 Offset: 0x7B43470 VA: 0x7B43470
	|-Enumerable.<DefaultIfEmptyIterator>d__95<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OfTypeIterator>d__97<TResult> : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator // TypeDefIndex: 43882
{

	// Fields
	private int <>1__state; // 0x0
	private TResult <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private IEnumerable source; // 0x0
	public IEnumerable <>3__source; // 0x0
	private IEnumerator <>7__wrap1; // 0x0

	// Properties
	private TResult System.Collections.Generic.IEnumerator<TResult>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B526B0 Offset: 0x7B526B0 VA: 0x7B526B0
	|-Enumerable.<OfTypeIterator>d__97<object>..ctor
	|
	|-RVA: 0x7B52E18 Offset: 0x7B52E18 VA: 0x7B52E18
	|-Enumerable.<OfTypeIterator>d__97<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B526E8 Offset: 0x7B526E8 VA: 0x7B526E8
	|-Enumerable.<OfTypeIterator>d__97<object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B52EF4 Offset: 0x7B52EF4 VA: 0x7B52EF4
	|-Enumerable.<OfTypeIterator>d__97<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B52738 Offset: 0x7B52738 VA: 0x7B52738
	|-Enumerable.<OfTypeIterator>d__97<object>.MoveNext
	|
	|-RVA: 0x7B52FC8 Offset: 0x7B52FC8 VA: 0x7B52FC8
	|-Enumerable.<OfTypeIterator>d__97<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void <>m__Finally1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B52BA8 Offset: 0x7B52BA8 VA: 0x7B52BA8
	|-Enumerable.<OfTypeIterator>d__97<object>.<>m__Finally1
	|
	|-RVA: 0x7B536FC Offset: 0x7B536FC VA: 0x7B536FC
	|-Enumerable.<OfTypeIterator>d__97<__Il2CppFullySharedGenericType>.<>m__Finally1
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 6
	private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B52C94 Offset: 0x7B52C94 VA: 0x7B52C94
	|-Enumerable.<OfTypeIterator>d__97<object>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	|
	|-RVA: 0x7B53868 Offset: 0x7B53868 VA: 0x7B53868
	|-Enumerable.<OfTypeIterator>d__97<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B52C9C Offset: 0x7B52C9C VA: 0x7B52C9C
	|-Enumerable.<OfTypeIterator>d__97<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B538F4 Offset: 0x7B538F4 VA: 0x7B538F4
	|-Enumerable.<OfTypeIterator>d__97<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B52CD4 Offset: 0x7B52CD4 VA: 0x7B52CD4
	|-Enumerable.<OfTypeIterator>d__97<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B5392C Offset: 0x7B5392C VA: 0x7B5392C
	|-Enumerable.<OfTypeIterator>d__97<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B52CDC Offset: 0x7B52CDC VA: 0x7B52CDC
	|-Enumerable.<OfTypeIterator>d__97<object>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	|
	|-RVA: 0x7B53A30 Offset: 0x7B53A30 VA: 0x7B53A30
	|-Enumerable.<OfTypeIterator>d__97<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B52DD8 Offset: 0x7B52DD8 VA: 0x7B52DD8
	|-Enumerable.<OfTypeIterator>d__97<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B53C7C Offset: 0x7B53C7C VA: 0x7B53C7C
	|-Enumerable.<OfTypeIterator>d__97<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RepeatIterator>d__117<TResult> : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator // TypeDefIndex: 43883
{

	// Fields
	private int <>1__state; // 0x0
	private TResult <>2__current; // 0x0
	private int <>l__initialThreadId; // 0x0
	private TResult element; // 0x0
	public TResult <>3__element; // 0x0
	private int count; // 0x0
	public int <>3__count; // 0x0
	private int <i>5__2; // 0x0

	// Properties
	private TResult System.Collections.Generic.IEnumerator<TResult>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B53CF8 Offset: 0x7B53CF8 VA: 0x7B53CF8
	|-Enumerable.<RepeatIterator>d__117<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x7B53F8C Offset: 0x7B53F8C VA: 0x7B53F8C
	|-Enumerable.<RepeatIterator>d__117<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B53D30 Offset: 0x7B53D30 VA: 0x7B53D30
	|-Enumerable.<RepeatIterator>d__117<HMGPJFPFGNN>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B54068 Offset: 0x7B54068 VA: 0x7B54068
	|-Enumerable.<RepeatIterator>d__117<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B53D34 Offset: 0x7B53D34 VA: 0x7B53D34
	|-Enumerable.<RepeatIterator>d__117<HMGPJFPFGNN>.MoveNext
	|
	|-RVA: 0x7B5406C Offset: 0x7B5406C VA: 0x7B5406C
	|-Enumerable.<RepeatIterator>d__117<__Il2CppFullySharedGenericType>.MoveNext
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 6
	private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B53DA4 Offset: 0x7B53DA4 VA: 0x7B53DA4
	|-Enumerable.<RepeatIterator>d__117<HMGPJFPFGNN>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	|
	|-RVA: 0x7B543EC Offset: 0x7B543EC VA: 0x7B543EC
	|-Enumerable.<RepeatIterator>d__117<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TResult>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B53DB8 Offset: 0x7B53DB8 VA: 0x7B53DB8
	|-Enumerable.<RepeatIterator>d__117<HMGPJFPFGNN>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B54478 Offset: 0x7B54478 VA: 0x7B54478
	|-Enumerable.<RepeatIterator>d__117<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B53DF0 Offset: 0x7B53DF0 VA: 0x7B53DF0
	|-Enumerable.<RepeatIterator>d__117<HMGPJFPFGNN>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B544B0 Offset: 0x7B544B0 VA: 0x7B544B0
	|-Enumerable.<RepeatIterator>d__117<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B53E48 Offset: 0x7B53E48 VA: 0x7B53E48
	|-Enumerable.<RepeatIterator>d__117<HMGPJFPFGNN>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	|
	|-RVA: 0x7B545B4 Offset: 0x7B545B4 VA: 0x7B545B4
	|-Enumerable.<RepeatIterator>d__117<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TResult>.GetEnumerator
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B53F4C Offset: 0x7B53F4C VA: 0x7B53F4C
	|-Enumerable.<RepeatIterator>d__117<HMGPJFPFGNN>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B548EC Offset: 0x7B548EC VA: 0x7B548EC
	|-Enumerable.<RepeatIterator>d__117<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}
