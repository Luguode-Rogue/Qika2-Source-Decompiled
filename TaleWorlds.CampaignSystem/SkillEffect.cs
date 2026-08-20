using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x020000B1 RID: 177
	public sealed class SkillEffect : PropertyObject
	{
		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060013EC RID: 5100 RVA: 0x0005DD1C File Offset: 0x0005BF1C
		public static MBReadOnlyList<SkillEffect> All
		{
			get
			{
				return Campaign.Current.AllSkillEffects;
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060013ED RID: 5101 RVA: 0x0005DD28 File Offset: 0x0005BF28
		// (set) Token: 0x060013EE RID: 5102 RVA: 0x0005DD30 File Offset: 0x0005BF30
		public float Bonus { get; private set; }

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x060013EF RID: 5103 RVA: 0x0005DD39 File Offset: 0x0005BF39
		// (set) Token: 0x060013F0 RID: 5104 RVA: 0x0005DD41 File Offset: 0x0005BF41
		public float BaseValue { get; private set; }

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x060013F1 RID: 5105 RVA: 0x0005DD4A File Offset: 0x0005BF4A
		// (set) Token: 0x060013F2 RID: 5106 RVA: 0x0005DD52 File Offset: 0x0005BF52
		public float LimitMin { get; private set; }

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x0005DD5B File Offset: 0x0005BF5B
		// (set) Token: 0x060013F4 RID: 5108 RVA: 0x0005DD63 File Offset: 0x0005BF63
		public float LimitMax { get; private set; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x060013F5 RID: 5109 RVA: 0x0005DD6C File Offset: 0x0005BF6C
		// (set) Token: 0x060013F6 RID: 5110 RVA: 0x0005DD74 File Offset: 0x0005BF74
		public PartyRole Role { get; private set; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x060013F7 RID: 5111 RVA: 0x0005DD7D File Offset: 0x0005BF7D
		// (set) Token: 0x060013F8 RID: 5112 RVA: 0x0005DD85 File Offset: 0x0005BF85
		public EffectIncrementType IncrementType { get; private set; }

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x060013F9 RID: 5113 RVA: 0x0005DD8E File Offset: 0x0005BF8E
		// (set) Token: 0x060013FA RID: 5114 RVA: 0x0005DD96 File Offset: 0x0005BF96
		public SkillObject EffectedSkill { get; private set; }

		// Token: 0x060013FB RID: 5115 RVA: 0x0005DD9F File Offset: 0x0005BF9F
		public SkillEffect(string stringId) : base(stringId)
		{
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x0005DDA8 File Offset: 0x0005BFA8
		public void Initialize(TextObject description, SkillObject effectedSkill, PartyRole role, float bonus, EffectIncrementType incrementType, float baseValue = 0f, float limitMin = -3.4028235E+38f, float limitMax = 3.4028235E+38f)
		{
			base.Initialize(TextObject.GetEmpty(), description);
			this.Role = role;
			this.Bonus = bonus;
			this.IncrementType = incrementType;
			this.EffectedSkill = effectedSkill;
			this.BaseValue = baseValue;
			this.LimitMin = limitMin;
			this.LimitMax = limitMax;
			base.AfterInitialized();
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x0005DDFD File Offset: 0x0005BFFD
		public float GetSkillEffectValue(int skillLevel)
		{
			return MathF.Clamp(this.BaseValue + this.Bonus * (float)skillLevel, this.LimitMin, this.LimitMax);
		}
	}
}
