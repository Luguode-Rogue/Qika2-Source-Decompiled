using System;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002EB RID: 747
	public class CompressionInfo
	{
		// Token: 0x020005CC RID: 1484
		[EngineStruct("Integer_compression_info", false, null)]
		public struct Integer
		{
			// Token: 0x06003EE5 RID: 16101 RVA: 0x000F7A44 File Offset: 0x000F5C44
			public Integer(int minimumValue, int maximumValue, bool maximumValueGiven)
			{
				this.maximumValue = maximumValue;
				this.minimumValue = minimumValue;
				uint value = (uint)(maximumValue - minimumValue);
				this.numberOfBits = MBMath.GetNumberOfBitsToRepresentNumber(value);
			}

			// Token: 0x06003EE6 RID: 16102 RVA: 0x000F7A6F File Offset: 0x000F5C6F
			public Integer(int minimumValue, int numberOfBits)
			{
				this.minimumValue = minimumValue;
				this.numberOfBits = numberOfBits;
				if (minimumValue == -2147483648 && numberOfBits == 32)
				{
					this.maximumValue = int.MaxValue;
					return;
				}
				this.maximumValue = minimumValue + (1 << numberOfBits) - 1;
			}

			// Token: 0x06003EE7 RID: 16103 RVA: 0x000F7AA8 File Offset: 0x000F5CA8
			public int GetNumBits()
			{
				return this.numberOfBits;
			}

			// Token: 0x06003EE8 RID: 16104 RVA: 0x000F7AB0 File Offset: 0x000F5CB0
			public int GetMaximumValue()
			{
				return this.maximumValue;
			}

			// Token: 0x04001F74 RID: 8052
			[CustomEngineStructMemberData("min_value")]
			private readonly int minimumValue;

			// Token: 0x04001F75 RID: 8053
			[CustomEngineStructMemberData("max_value")]
			private readonly int maximumValue;

			// Token: 0x04001F76 RID: 8054
			[CustomEngineStructMemberData("num_bits")]
			private readonly int numberOfBits;
		}

		// Token: 0x020005CD RID: 1485
		[EngineStruct("Unsigned_integer_compression_info", false, null)]
		public struct UnsignedInteger
		{
			// Token: 0x06003EE9 RID: 16105 RVA: 0x000F7AB8 File Offset: 0x000F5CB8
			public UnsignedInteger(uint minimumValue, uint maximumValue, bool maximumValueGiven)
			{
				this.minimumValue = minimumValue;
				this.maximumValue = maximumValue;
				uint value = maximumValue - minimumValue;
				this.numberOfBits = MBMath.GetNumberOfBitsToRepresentNumber(value);
			}

			// Token: 0x06003EEA RID: 16106 RVA: 0x000F7AE3 File Offset: 0x000F5CE3
			public UnsignedInteger(uint minimumValue, int numberOfBits)
			{
				this.minimumValue = minimumValue;
				this.numberOfBits = numberOfBits;
				if (minimumValue == 0U && numberOfBits == 32)
				{
					this.maximumValue = uint.MaxValue;
					return;
				}
				this.maximumValue = (uint)((ulong)minimumValue + (1UL << numberOfBits) - 1UL);
			}

			// Token: 0x06003EEB RID: 16107 RVA: 0x000F7B17 File Offset: 0x000F5D17
			public int GetNumBits()
			{
				return this.numberOfBits;
			}

			// Token: 0x04001F77 RID: 8055
			[CustomEngineStructMemberData("min_value")]
			private readonly uint minimumValue;

			// Token: 0x04001F78 RID: 8056
			[CustomEngineStructMemberData("max_value")]
			private readonly uint maximumValue;

			// Token: 0x04001F79 RID: 8057
			[CustomEngineStructMemberData("num_bits")]
			private readonly int numberOfBits;
		}

		// Token: 0x020005CE RID: 1486
		[EngineStruct("Integer64_compression_info", false, null)]
		public struct LongInteger
		{
			// Token: 0x06003EEC RID: 16108 RVA: 0x000F7B20 File Offset: 0x000F5D20
			public LongInteger(long minimumValue, long maximumValue, bool maximumValueGiven)
			{
				this.maximumValue = maximumValue;
				this.minimumValue = minimumValue;
				ulong value = (ulong)(maximumValue - minimumValue);
				this.numberOfBits = MBMath.GetNumberOfBitsToRepresentNumber(value);
			}

			// Token: 0x06003EED RID: 16109 RVA: 0x000F7B4C File Offset: 0x000F5D4C
			public LongInteger(long minimumValue, int numberOfBits)
			{
				this.minimumValue = minimumValue;
				this.numberOfBits = numberOfBits;
				if (minimumValue == -9223372036854775808L && numberOfBits == 64)
				{
					this.maximumValue = long.MaxValue;
					return;
				}
				this.maximumValue = minimumValue + (1L << numberOfBits) - 1L;
			}

			// Token: 0x06003EEE RID: 16110 RVA: 0x000F7B9A File Offset: 0x000F5D9A
			public int GetNumBits()
			{
				return this.numberOfBits;
			}

			// Token: 0x04001F7A RID: 8058
			[CustomEngineStructMemberData("min_value")]
			private readonly long minimumValue;

			// Token: 0x04001F7B RID: 8059
			[CustomEngineStructMemberData("max_value")]
			private readonly long maximumValue;

			// Token: 0x04001F7C RID: 8060
			[CustomEngineStructMemberData("num_bits")]
			private readonly int numberOfBits;
		}

		// Token: 0x020005CF RID: 1487
		[EngineStruct("Unsigned_integer64_compression_info", false, null)]
		public struct UnsignedLongInteger
		{
			// Token: 0x06003EEF RID: 16111 RVA: 0x000F7BA4 File Offset: 0x000F5DA4
			public UnsignedLongInteger(ulong minimumValue, ulong maximumValue, bool maximumValueGiven)
			{
				this.minimumValue = minimumValue;
				this.maximumValue = maximumValue;
				ulong value = maximumValue - minimumValue;
				this.numberOfBits = MBMath.GetNumberOfBitsToRepresentNumber(value);
			}

			// Token: 0x06003EF0 RID: 16112 RVA: 0x000F7BCF File Offset: 0x000F5DCF
			public UnsignedLongInteger(ulong minimumValue, int numberOfBits)
			{
				this.minimumValue = minimumValue;
				this.numberOfBits = numberOfBits;
				if (minimumValue == 0UL && numberOfBits == 64)
				{
					this.maximumValue = ulong.MaxValue;
					return;
				}
				this.maximumValue = minimumValue + (1UL << numberOfBits) - 1UL;
			}

			// Token: 0x06003EF1 RID: 16113 RVA: 0x000F7C02 File Offset: 0x000F5E02
			public int GetNumBits()
			{
				return this.numberOfBits;
			}

			// Token: 0x04001F7D RID: 8061
			[CustomEngineStructMemberData("min_value")]
			private readonly ulong minimumValue;

			// Token: 0x04001F7E RID: 8062
			[CustomEngineStructMemberData("max_value")]
			private readonly ulong maximumValue;

			// Token: 0x04001F7F RID: 8063
			[CustomEngineStructMemberData("num_bits")]
			private readonly int numberOfBits;
		}

		// Token: 0x020005D0 RID: 1488
		[EngineStruct("Float_compression_info", false, null)]
		public struct Float
		{
			// Token: 0x17000A97 RID: 2711
			// (get) Token: 0x06003EF2 RID: 16114 RVA: 0x000F7C0A File Offset: 0x000F5E0A
			public static CompressionInfo.Float FullPrecision { get; } = new CompressionInfo.Float(true);

			// Token: 0x06003EF3 RID: 16115 RVA: 0x000F7C14 File Offset: 0x000F5E14
			public Float(float minimumValue, float maximumValue, int numberOfBits)
			{
				this.minimumValue = minimumValue;
				this.maximumValue = maximumValue;
				this.numberOfBits = numberOfBits;
				float num = maximumValue - minimumValue;
				int num2 = (1 << numberOfBits) - 1;
				this.precision = num / (float)num2;
			}

			// Token: 0x06003EF4 RID: 16116 RVA: 0x000F7C50 File Offset: 0x000F5E50
			public Float(float minimumValue, int numberOfBits, float precision)
			{
				this.minimumValue = minimumValue;
				this.precision = precision;
				this.numberOfBits = numberOfBits;
				int num = (1 << numberOfBits) - 1;
				float num2 = precision * (float)num;
				this.maximumValue = num2 + minimumValue;
			}

			// Token: 0x06003EF5 RID: 16117 RVA: 0x000F7C89 File Offset: 0x000F5E89
			private Float(bool isFullPrecision)
			{
				this.minimumValue = float.MinValue;
				this.maximumValue = float.MaxValue;
				this.precision = 0f;
				this.numberOfBits = 32;
			}

			// Token: 0x06003EF6 RID: 16118 RVA: 0x000F7CB4 File Offset: 0x000F5EB4
			public int GetNumBits()
			{
				return this.numberOfBits;
			}

			// Token: 0x06003EF7 RID: 16119 RVA: 0x000F7CBC File Offset: 0x000F5EBC
			public float GetMaximumValue()
			{
				return this.maximumValue;
			}

			// Token: 0x06003EF8 RID: 16120 RVA: 0x000F7CC4 File Offset: 0x000F5EC4
			public float GetMinimumValue()
			{
				return this.minimumValue;
			}

			// Token: 0x06003EF9 RID: 16121 RVA: 0x000F7CCC File Offset: 0x000F5ECC
			public float GetPrecision()
			{
				return this.precision;
			}

			// Token: 0x06003EFA RID: 16122 RVA: 0x000F7CD4 File Offset: 0x000F5ED4
			public void ClampValueAccordingToLimits(ref float x)
			{
				x = MathF.Clamp(x, this.minimumValue, this.maximumValue);
			}

			// Token: 0x04001F81 RID: 8065
			[CustomEngineStructMemberData("min_value")]
			private readonly float minimumValue;

			// Token: 0x04001F82 RID: 8066
			[CustomEngineStructMemberData("max_value")]
			private readonly float maximumValue;

			// Token: 0x04001F83 RID: 8067
			[CustomEngineStructMemberData(true)]
			private readonly float precision;

			// Token: 0x04001F84 RID: 8068
			[CustomEngineStructMemberData("num_bits")]
			private readonly int numberOfBits;
		}
	}
}
