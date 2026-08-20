using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000147 RID: 327
	public struct PlayerDataExperience
	{
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x0000D3F3 File Offset: 0x0000B5F3
		// (set) Token: 0x060008EE RID: 2286 RVA: 0x0000D3FB File Offset: 0x0000B5FB
		public int Experience { get; private set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x0000D404 File Offset: 0x0000B604
		public int Level
		{
			get
			{
				return PlayerDataExperience.CalculateLevelFromExperience(this.Experience);
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x0000D411 File Offset: 0x0000B611
		public int ExperienceToNextLevel
		{
			get
			{
				return PlayerDataExperience.CalculateExperienceFromLevel(this.Level + 1) - this.Experience;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x0000D427 File Offset: 0x0000B627
		public int ExperienceInCurrentLevel
		{
			get
			{
				return this.Experience - PlayerDataExperience.CalculateExperienceFromLevel(this.Level);
			}
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0000D43B File Offset: 0x0000B63B
		static PlayerDataExperience()
		{
			PlayerDataExperience.InitializeXPRequirements();
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0000D449 File Offset: 0x0000B649
		public PlayerDataExperience(int experience)
		{
			this.Experience = experience;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0000D454 File Offset: 0x0000B654
		public static int CalculateLevelFromExperience(int experience)
		{
			int num = 1;
			int i = 0;
			while (i <= experience)
			{
				i += PlayerDataExperience.ExperienceRequiredForLevel(num + 1);
				if (i <= experience)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0000D47F File Offset: 0x0000B67F
		public static int CalculateExperienceFromLevel(int level)
		{
			if (level == 1)
			{
				return 0;
			}
			if (level < PlayerDataExperience._maxLevelForXPRequirementCalculation)
			{
				return PlayerDataExperience._levelToXP[level];
			}
			return PlayerDataExperience.ExperienceRequiredForLevel(level) + PlayerDataExperience.CalculateExperienceFromLevel(level - 1);
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0000D4A6 File Offset: 0x0000B6A6
		public static int ExperienceRequiredForLevel(int level)
		{
			return Convert.ToInt32(Math.Floor(100.0 * Math.Pow((double)(level - 1), 1.03)));
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0000D4D0 File Offset: 0x0000B6D0
		private static void InitializeXPRequirements()
		{
			PlayerDataExperience._levelToXP = new int[PlayerDataExperience._maxLevelForXPRequirementCalculation];
			int num = 0;
			for (int i = 2; i < PlayerDataExperience._maxLevelForXPRequirementCalculation; i++)
			{
				num += PlayerDataExperience.ExperienceRequiredForLevel(i);
				PlayerDataExperience._levelToXP[i] = num;
			}
		}

		// Token: 0x040003DD RID: 989
		private static int[] _levelToXP;

		// Token: 0x040003DE RID: 990
		private static readonly int _maxLevelForXPRequirementCalculation = 30;
	}
}
