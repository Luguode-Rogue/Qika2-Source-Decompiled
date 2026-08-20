using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.Missions.ShipActuators
{
	// Token: 0x02000096 RID: 150
	public class SailWindProfile
	{
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x0004A7A8 File Offset: 0x000489A8
		public static SailWindProfile Instance
		{
			get
			{
				return SailWindProfile._instance;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x0004A7AF File Offset: 0x000489AF
		public static bool IsSailWindProfileInitialized
		{
			get
			{
				return SailWindProfile._instance != null;
			}
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0004A7B9 File Offset: 0x000489B9
		public static void InitializeProfile()
		{
			SailWindProfile._instance = new SailWindProfile();
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0004A7C5 File Offset: 0x000489C5
		public static void InitializeProfileForEditor()
		{
			if (SailWindProfile._instance == null)
			{
				SailWindProfile._instance = new SailWindProfile();
			}
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0004A7D8 File Offset: 0x000489D8
		public static void FinalizeProfile()
		{
			SailWindProfile._instance.Destroy();
			SailWindProfile._instance = null;
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0004A7EC File Offset: 0x000489EC
		private void FillSailProfiles()
		{
			ValueTuple<float, float>[] array = this.GenerateSquareSailWindProfile();
			this._sailWindProfiles[0] = array;
			ValueTuple<float, float>[] array2 = this.GenerateLateenSailWindProfile();
			this._sailWindProfiles[1] = array2;
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0004A819 File Offset: 0x00048A19
		private SailWindProfile()
		{
			this._sailWindProfiles = new ValueTuple<float, float>[2][];
			this.FillSailProfiles();
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0004A834 File Offset: 0x00048A34
		private void Destroy()
		{
			for (int i = 0; i < 2; i++)
			{
				this._sailWindProfiles[i] = null;
			}
			this._sailWindProfiles = null;
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0004A85D File Offset: 0x00048A5D
		public float ComputeSailThrustValue(SailType sailType, Vec2 sailDir, Vec2 desiredThrustDir, Vec2 windDir)
		{
			return Vec2.DotProduct(this.GetSailForceCoefficients(sailType, sailDir, windDir), desiredThrustDir);
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0004A870 File Offset: 0x00048A70
		public Vec2 GetMaximumSailForceCoefficients(SailType sailType)
		{
			float num = -3.1415927f;
			float num2 = -3.1415927f;
			Vec2 result = new Vec2(0f, 0f);
			float num3 = 0.17453292f;
			for (int i = 0; i < 36; i++)
			{
				Vec2 vec = new Vec2(MathF.Cos(num), MathF.Sin(num));
				for (int j = 0; j < 36; j++)
				{
					Vec2 v = new Vec2(MathF.Cos(num2), MathF.Sin(num2));
					float angleOfAttack = SailWindProfile.GetAngleOfAttack(vec, v);
					ValueTuple<float, float> sailCoefs = this.GetSailCoefs(angleOfAttack, sailType);
					Vec2 v2 = v.LeftVec();
					Vec2 vec2 = v * sailCoefs.Item1 + v2 * sailCoefs.Item2;
					if (vec2.LengthSquared >= result.LengthSquared)
					{
						result = vec2;
					}
					num2 += num3;
				}
				num += num3;
			}
			return result;
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0004A94C File Offset: 0x00048B4C
		public Vec2 GetSailForceCoefficients(SailType sailType, Vec2 sailDir, Vec2 windDir)
		{
			float angleOfAttack = SailWindProfile.GetAngleOfAttack(sailDir, windDir);
			ValueTuple<float, float> sailCoefs = this.GetSailCoefs(angleOfAttack, sailType);
			Vec2 v = windDir.LeftVec();
			return windDir * sailCoefs.Item1 + v * sailCoefs.Item2;
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0004A994 File Offset: 0x00048B94
		[return: TupleElementNames(new string[]
		{
			"dragCoef",
			"liftCoef"
		})]
		public ValueTuple<float, float> GetSailCoefs(float angleOfAttackInRadians, SailType sailType)
		{
			float num = ((angleOfAttackInRadians < 0f) ? (angleOfAttackInRadians + 6.2831855f) : angleOfAttackInRadians) * 57.29578f;
			int num2 = (int)(num / 10f) % 36;
			int num3 = (num2 + 1) % 36;
			ValueTuple<float, float>[] array = this._sailWindProfiles[(int)sailType];
			float num4 = num % 10f / 10f;
			float item = (1f - num4) * array[num2].Item1 + num4 * array[num3].Item1;
			float item2 = (1f - num4) * array[num2].Item2 + num4 * array[num3].Item2;
			return new ValueTuple<float, float>(item, item2);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0004AA34 File Offset: 0x00048C34
		[return: TupleElementNames(new string[]
		{
			"dragCoef",
			"liftCoef"
		})]
		private ValueTuple<float, float>[] GenerateLateenSailWindProfile()
		{
			return new ValueTuple<float, float>[]
			{
				new ValueTuple<float, float>(0.02f, 0f),
				new ValueTuple<float, float>(0.06f, 0.08f),
				new ValueTuple<float, float>(0.08f, 0.12f),
				new ValueTuple<float, float>(0.12f, 0.1f),
				new ValueTuple<float, float>(0.13f, 0.08f),
				new ValueTuple<float, float>(0.17f, 0.06f),
				new ValueTuple<float, float>(0.28f, 0.04f),
				new ValueTuple<float, float>(0.41f, 0.03f),
				new ValueTuple<float, float>(0.46f, 0.02f),
				new ValueTuple<float, float>(0.6f, 0f),
				new ValueTuple<float, float>(0.46f, -0.02f),
				new ValueTuple<float, float>(0.41f, -0.03f),
				new ValueTuple<float, float>(0.28f, -0.04f),
				new ValueTuple<float, float>(0.17f, -0.06f),
				new ValueTuple<float, float>(0.13f, -0.08f),
				new ValueTuple<float, float>(0.12f, -0.1f),
				new ValueTuple<float, float>(0.08f, -0.12f),
				new ValueTuple<float, float>(0.06f, -0.08f),
				new ValueTuple<float, float>(0.02f, 0f),
				new ValueTuple<float, float>(0.06f, 0.12f),
				new ValueTuple<float, float>(0.08f, 0.38f),
				new ValueTuple<float, float>(0.14f, 0.36f),
				new ValueTuple<float, float>(0.26f, 0.24f),
				new ValueTuple<float, float>(0.34f, 0.16f),
				new ValueTuple<float, float>(0.56f, 0.12f),
				new ValueTuple<float, float>(0.82f, 0.09f),
				new ValueTuple<float, float>(0.92f, 0.03f),
				new ValueTuple<float, float>(1f, 0f),
				new ValueTuple<float, float>(0.92f, -0.03f),
				new ValueTuple<float, float>(0.82f, -0.09f),
				new ValueTuple<float, float>(0.56f, -0.12f),
				new ValueTuple<float, float>(0.34f, -0.16f),
				new ValueTuple<float, float>(0.26f, -0.24f),
				new ValueTuple<float, float>(0.14f, -0.36f),
				new ValueTuple<float, float>(0.08f, -0.38f),
				new ValueTuple<float, float>(0.06f, -0.12f)
			};
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0004AD7C File Offset: 0x00048F7C
		[return: TupleElementNames(new string[]
		{
			"dragCoef",
			"liftCoef"
		})]
		private ValueTuple<float, float>[] GenerateSquareSailWindProfile()
		{
			return new ValueTuple<float, float>[]
			{
				new ValueTuple<float, float>(1f, 0f),
				new ValueTuple<float, float>(0.94f, -0.03f),
				new ValueTuple<float, float>(0.86f, -0.09f),
				new ValueTuple<float, float>(0.72f, -0.12f),
				new ValueTuple<float, float>(0.52f, -0.16f),
				new ValueTuple<float, float>(0.36f, -0.24f),
				new ValueTuple<float, float>(0.32f, -0.36f),
				new ValueTuple<float, float>(0.18f, -0.38f),
				new ValueTuple<float, float>(0.06f, -0.12f),
				new ValueTuple<float, float>(0.04f, --0f),
				new ValueTuple<float, float>(0.06f, 0.03f),
				new ValueTuple<float, float>(0.18f, 0.07f),
				new ValueTuple<float, float>(0.32f, 0.1f),
				new ValueTuple<float, float>(0.36f, 0.13f),
				new ValueTuple<float, float>(0.52f, 0.13f),
				new ValueTuple<float, float>(0.72f, 0.1f),
				new ValueTuple<float, float>(0.86f, 0.07f),
				new ValueTuple<float, float>(0.94f, 0.03f),
				new ValueTuple<float, float>(1f, 0f),
				new ValueTuple<float, float>(0.94f, -0.03f),
				new ValueTuple<float, float>(0.86f, -0.07f),
				new ValueTuple<float, float>(0.72f, -0.1f),
				new ValueTuple<float, float>(0.52f, -0.13f),
				new ValueTuple<float, float>(0.36f, -0.13f),
				new ValueTuple<float, float>(0.32f, -0.1f),
				new ValueTuple<float, float>(0.18f, -0.07f),
				new ValueTuple<float, float>(0.06f, -0.03f),
				new ValueTuple<float, float>(0.04f, 0f),
				new ValueTuple<float, float>(0.06f, 0.12f),
				new ValueTuple<float, float>(0.18f, 0.38f),
				new ValueTuple<float, float>(0.32f, 0.36f),
				new ValueTuple<float, float>(0.36f, 0.24f),
				new ValueTuple<float, float>(0.52f, 0.16f),
				new ValueTuple<float, float>(0.72f, 0.12f),
				new ValueTuple<float, float>(0.86f, 0.09f),
				new ValueTuple<float, float>(0.94f, 0.03f)
			};
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0004B0C4 File Offset: 0x000492C4
		public static float GetAngleOfAttack(in Vec2 sailDir, in Vec2 windDir)
		{
			Vec2 vec = sailDir;
			Vec3 va = vec.ToVec3(0f);
			vec = windDir;
			ref Vec3 ptr = Vec3.CrossProduct(va, vec.ToVec3(0f));
			float x = Vec2.DotProduct(sailDir, windDir);
			return MathF.Atan2(ptr.z, x);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0004B119 File Offset: 0x00049319
		public static float NormalizeThrustValue(float thrustValue, float minThrustValue, float maxThrustValue)
		{
			if (maxThrustValue == minThrustValue)
			{
				return 0f;
			}
			return (thrustValue - minThrustValue) / (maxThrustValue - minThrustValue);
		}

		// Token: 0x0400062D RID: 1581
		private const int BinCount = 36;

		// Token: 0x0400062E RID: 1582
		private const float BinAngleInDegrees = 10f;

		// Token: 0x0400062F RID: 1583
		private static SailWindProfile _instance;

		// Token: 0x04000630 RID: 1584
		[TupleElementNames(new string[]
		{
			"dragCoef",
			"liftCoef"
		})]
		private ValueTuple<float, float>[][] _sailWindProfiles;
	}
}
