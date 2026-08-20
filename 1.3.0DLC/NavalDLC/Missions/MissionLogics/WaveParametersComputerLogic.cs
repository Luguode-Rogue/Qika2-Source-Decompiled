using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000DD RID: 221
	public class WaveParametersComputerLogic : MissionLogic
	{
		// Token: 0x0600117A RID: 4474 RVA: 0x000823F8 File Offset: 0x000805F8
		public static WaveParametersComputerLogic.WaterParameters AnalyzeHeightMap(Vec2 waveDirection, Scene scene)
		{
			waveDirection = waveDirection.Normalized();
			float num = float.MaxValue;
			float num2 = float.MinValue;
			float a = 0f;
			float b = 0f;
			List<float> list = new List<float>();
			float num3 = 0f;
			bool flag = false;
			float num4 = 0.15f;
			float num5 = 0f;
			Vec2 vec = new Vec2(a, b);
			float num6 = scene.GetWaterLevelAtPosition(vec, true, false);
			for (int i = 0; i < 1000; i++)
			{
				vec += waveDirection * num4;
				Vec2 position = vec + waveDirection * num4;
				float waterLevelAtPosition = scene.GetWaterLevelAtPosition(vec, true, false);
				float waterLevelAtPosition2 = scene.GetWaterLevelAtPosition(position, true, false);
				if (waterLevelAtPosition > num6 && waterLevelAtPosition > waterLevelAtPosition2)
				{
					if (flag)
					{
						float item = num5 - num3;
						list.Add(item);
						num3 = num5;
					}
					else
					{
						flag = true;
						num3 = num5;
					}
				}
				num6 = waterLevelAtPosition;
				num5 += num4;
				if (waterLevelAtPosition < num)
				{
					num = waterLevelAtPosition;
				}
				if (waterLevelAtPosition > num2)
				{
					num2 = waterLevelAtPosition;
				}
			}
			float num9;
			if (list.Count >= 1)
			{
				float num7 = 0f;
				foreach (float num8 in list)
				{
					num7 += num8;
				}
				num9 = num7 / (float)list.Count;
			}
			else
			{
				num9 = 80f;
			}
			float amplitude = (num2 - num) * 0.5f;
			float num10 = 6.2831855f / num9;
			float omega = MathF.Sqrt(9.806f * num10);
			return new WaveParametersComputerLogic.WaterParameters
			{
				Amplitude = amplitude,
				Wavelength = num9,
				WaveNumber = num10,
				Omega = omega,
				WaveMax = num2,
				WaveMin = num
			};
		}

		// Token: 0x02000272 RID: 626
		public struct WaterParameters
		{
			// Token: 0x0400110B RID: 4363
			public float Amplitude;

			// Token: 0x0400110C RID: 4364
			public float Wavelength;

			// Token: 0x0400110D RID: 4365
			public float WaveNumber;

			// Token: 0x0400110E RID: 4366
			public float Omega;

			// Token: 0x0400110F RID: 4367
			public float WaveMax;

			// Token: 0x04001110 RID: 4368
			public float WaveMin;
		}
	}
}
