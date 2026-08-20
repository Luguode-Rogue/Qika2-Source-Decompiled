using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000223 RID: 547
	public class FormationPocket
	{
		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x00074499 File Offset: 0x00072699
		// (set) Token: 0x060020E1 RID: 8417 RVA: 0x000744A1 File Offset: 0x000726A1
		public Func<Agent, int> PriorityFunction { get; private set; }

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x060020E2 RID: 8418 RVA: 0x000744AA File Offset: 0x000726AA
		// (set) Token: 0x060020E3 RID: 8419 RVA: 0x000744B2 File Offset: 0x000726B2
		public int MaxValue { get; private set; }

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060020E4 RID: 8420 RVA: 0x000744BB File Offset: 0x000726BB
		// (set) Token: 0x060020E5 RID: 8421 RVA: 0x000744C3 File Offset: 0x000726C3
		public int TroopCount { get; private set; }

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060020E6 RID: 8422 RVA: 0x000744CC File Offset: 0x000726CC
		// (set) Token: 0x060020E7 RID: 8423 RVA: 0x000744D4 File Offset: 0x000726D4
		public int Index { get; private set; }

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060020E8 RID: 8424 RVA: 0x000744DD File Offset: 0x000726DD
		// (set) Token: 0x060020E9 RID: 8425 RVA: 0x000744E5 File Offset: 0x000726E5
		public int AddedTroopCount { get; private set; }

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060020EA RID: 8426 RVA: 0x000744EE File Offset: 0x000726EE
		// (set) Token: 0x060020EB RID: 8427 RVA: 0x000744F6 File Offset: 0x000726F6
		public int ScoreToSeek { get; private set; }

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060020EC RID: 8428 RVA: 0x000744FF File Offset: 0x000726FF
		// (set) Token: 0x060020ED RID: 8429 RVA: 0x00074507 File Offset: 0x00072707
		public int BestScoreSoFar { get; private set; }

		// Token: 0x060020EE RID: 8430 RVA: 0x00074510 File Offset: 0x00072710
		public FormationPocket(Func<Agent, int> priorityFunction, int maxValue, int troopCount, int index)
		{
			this.PriorityFunction = priorityFunction;
			this.MaxValue = maxValue;
			this.TroopCount = troopCount;
			this.Index = index;
			this.AddedTroopCount = 0;
			this.ScoreToSeek = maxValue;
			this.BestScoreSoFar = 0;
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x0007454C File Offset: 0x0007274C
		public void AddTroop()
		{
			int addedTroopCount = this.AddedTroopCount;
			this.AddedTroopCount = addedTroopCount + 1;
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x00074569 File Offset: 0x00072769
		public bool IsFormationPocketFilled()
		{
			return this.AddedTroopCount >= this.TroopCount;
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x0007457C File Offset: 0x0007277C
		public void UpdateScoreToSeek()
		{
			this.ScoreToSeek = this.BestScoreSoFar;
			this.BestScoreSoFar = 0;
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x00074591 File Offset: 0x00072791
		public void SetBestScoreSoFar(int bestScoreSoFar)
		{
			this.BestScoreSoFar = bestScoreSoFar;
		}
	}
}
