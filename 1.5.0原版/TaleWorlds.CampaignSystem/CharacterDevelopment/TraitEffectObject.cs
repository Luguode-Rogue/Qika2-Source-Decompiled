using System;
using Helpers;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CharacterDevelopment
{
	// Token: 0x020003C6 RID: 966
	public class TraitEffectObject : PropertyObject
	{
		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x060038D9 RID: 14553 RVA: 0x000EA86E File Offset: 0x000E8A6E
		// (set) Token: 0x060038DA RID: 14554 RVA: 0x000EA876 File Offset: 0x000E8A76
		public TraitObject Trait { get; private set; }

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x060038DB RID: 14555 RVA: 0x000EA87F File Offset: 0x000E8A7F
		// (set) Token: 0x060038DC RID: 14556 RVA: 0x000EA887 File Offset: 0x000E8A87
		public EffectIncrementType IncrementType { get; private set; }

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x060038DD RID: 14557 RVA: 0x000EA890 File Offset: 0x000E8A90
		// (set) Token: 0x060038DE RID: 14558 RVA: 0x000EA898 File Offset: 0x000E8A98
		public bool IsPositive { get; private set; }

		// Token: 0x060038DF RID: 14559 RVA: 0x000EA8A1 File Offset: 0x000E8AA1
		public TraitEffectObject(string stringId) : base(stringId)
		{
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x000EA8AC File Offset: 0x000E8AAC
		public void Initialize(string description, TraitObject trait, float[] effectBonuses, bool isPositiveEffect, EffectIncrementType incrementType)
		{
			base.Initialize(new TextObject("{=!}" + base.StringId, null), new TextObject(description, null));
			this.Trait = trait;
			this.IncrementType = incrementType;
			this.IsPositive = isPositiveEffect;
			this._effectBonuses = effectBonuses;
			base.AfterInitialized();
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x000EA900 File Offset: 0x000E8B00
		public float GetBonus(int level)
		{
			return this._effectBonuses[Math.Abs(this.Trait.MinValue) + level];
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x000EA91B File Offset: 0x000E8B1B
		public string GetDescription(int level)
		{
			StringHelpers.SetEffectIncrementTypeTextVariable("VALUE", base.Description, this.GetBonus(level), this.IncrementType);
			return base.Description.ToString();
		}

		// Token: 0x0400116C RID: 4460
		private float[] _effectBonuses;
	}
}
