using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000216 RID: 534
	public struct FormationDeploymentOrder
	{
		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001F4C RID: 8012 RVA: 0x0006D355 File Offset: 0x0006B555
		// (set) Token: 0x06001F4D RID: 8013 RVA: 0x0006D35D File Offset: 0x0006B55D
		public int Key { get; private set; }

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001F4E RID: 8014 RVA: 0x0006D366 File Offset: 0x0006B566
		// (set) Token: 0x06001F4F RID: 8015 RVA: 0x0006D36E File Offset: 0x0006B56E
		public int Offset { get; private set; }

		// Token: 0x06001F50 RID: 8016 RVA: 0x0006D378 File Offset: 0x0006B578
		private FormationDeploymentOrder(FormationClass formationClass, int offset = 0)
		{
			int formationClassPriority = FormationDeploymentOrder.GetFormationClassPriority(formationClass);
			this.Offset = MathF.Max(0, offset);
			this.Key = formationClassPriority + this.Offset * 11;
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x0006D3AA File Offset: 0x0006B5AA
		public static FormationDeploymentOrder GetDeploymentOrder(FormationClass fClass, int offset = 0)
		{
			return new FormationDeploymentOrder(fClass, offset);
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x0006D3B3 File Offset: 0x0006B5B3
		public static FormationDeploymentOrder.DeploymentOrderComparer GetComparer()
		{
			FormationDeploymentOrder.DeploymentOrderComparer result;
			if ((result = FormationDeploymentOrder._comparer) == null)
			{
				result = (FormationDeploymentOrder._comparer = new FormationDeploymentOrder.DeploymentOrderComparer());
			}
			return result;
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x0006D3CC File Offset: 0x0006B5CC
		private static int GetFormationClassPriority(FormationClass fClass)
		{
			switch (fClass)
			{
			case FormationClass.Infantry:
				return 2;
			case FormationClass.Ranged:
				return 5;
			case FormationClass.Cavalry:
				return 4;
			case FormationClass.HorseArcher:
				return 6;
			case FormationClass.NumberOfDefaultFormations:
				return 0;
			case FormationClass.HeavyInfantry:
				return 1;
			case FormationClass.LightCavalry:
				return 7;
			case FormationClass.HeavyCavalry:
				return 3;
			case FormationClass.NumberOfRegularFormations:
				return 9;
			case FormationClass.Bodyguard:
				return 8;
			default:
				return 10;
			}
		}

		// Token: 0x04000ABD RID: 2749
		private static FormationDeploymentOrder.DeploymentOrderComparer _comparer;

		// Token: 0x02000523 RID: 1315
		public class DeploymentOrderComparer : IComparer<FormationDeploymentOrder>
		{
			// Token: 0x06003C70 RID: 15472 RVA: 0x000F2634 File Offset: 0x000F0834
			public int Compare(FormationDeploymentOrder a, FormationDeploymentOrder b)
			{
				return a.Key - b.Key;
			}
		}
	}
}
