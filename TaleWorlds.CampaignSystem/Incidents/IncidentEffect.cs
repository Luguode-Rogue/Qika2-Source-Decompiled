using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Incidents
{
	// Token: 0x02000236 RID: 566
	public class IncidentEffect
	{
		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06002227 RID: 8743 RVA: 0x00097E21 File Offset: 0x00096021
		// (set) Token: 0x06002228 RID: 8744 RVA: 0x00097E29 File Offset: 0x00096029
		public float ChanceToOccur { get; private set; } = 1f;

		// Token: 0x06002229 RID: 8745 RVA: 0x00097E32 File Offset: 0x00096032
		public IncidentEffect(Func<bool> condition, Func<List<TextObject>> consequence, Func<IncidentEffect, List<TextObject>> hint)
		{
			this._condition = condition;
			this._consequence = consequence;
			this._hint = hint;
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x00097E5A File Offset: 0x0009605A
		public bool Condition()
		{
			return this._condition == null || this._condition();
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x00097E74 File Offset: 0x00096074
		public List<TextObject> Consequence()
		{
			List<TextObject> result = new List<TextObject>();
			if (MBRandom.RandomFloat <= this.ChanceToOccur)
			{
				Func<List<TextObject>> consequence = this._consequence;
				result = ((consequence != null) ? consequence() : null);
				if (this._customInformation != null)
				{
					result = this._customInformation();
				}
			}
			return result;
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x00097EBC File Offset: 0x000960BC
		public List<TextObject> GetHint()
		{
			Func<IncidentEffect, List<TextObject>> hint = this._hint;
			if (hint == null)
			{
				return null;
			}
			return hint(this);
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x00097ED0 File Offset: 0x000960D0
		public IncidentEffect WithChance(float chance)
		{
			this.ChanceToOccur = chance;
			return this;
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x00097EDA File Offset: 0x000960DA
		public IncidentEffect WithCustomInformation(Func<List<TextObject>> customInformation)
		{
			this._customInformation = customInformation;
			return this;
		}

		// Token: 0x0600222F RID: 8751 RVA: 0x00097EE4 File Offset: 0x000960E4
		public IncidentEffect WithHint(Func<IncidentEffect, List<TextObject>> hint)
		{
			this._hint = hint;
			return this;
		}

		// Token: 0x040009E5 RID: 2533
		private readonly Func<bool> _condition;

		// Token: 0x040009E6 RID: 2534
		private readonly Func<List<TextObject>> _consequence;

		// Token: 0x040009E7 RID: 2535
		private Func<IncidentEffect, List<TextObject>> _hint;

		// Token: 0x040009E8 RID: 2536
		private Func<List<TextObject>> _customInformation;
	}
}
