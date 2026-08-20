using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CharacterDevelopment
{
	// Token: 0x020003C3 RID: 963
	public sealed class FeatObject : PropertyObject
	{
		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x0600386D RID: 14445 RVA: 0x000EA516 File Offset: 0x000E8716
		public static MBReadOnlyList<FeatObject> All
		{
			get
			{
				return Campaign.Current.AllFeats;
			}
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x0600386E RID: 14446 RVA: 0x000EA522 File Offset: 0x000E8722
		// (set) Token: 0x0600386F RID: 14447 RVA: 0x000EA52A File Offset: 0x000E872A
		public float EffectBonus { get; private set; }

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06003870 RID: 14448 RVA: 0x000EA533 File Offset: 0x000E8733
		// (set) Token: 0x06003871 RID: 14449 RVA: 0x000EA53B File Offset: 0x000E873B
		public FeatObject.AdditionType IncrementType { get; private set; }

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06003872 RID: 14450 RVA: 0x000EA544 File Offset: 0x000E8744
		// (set) Token: 0x06003873 RID: 14451 RVA: 0x000EA54C File Offset: 0x000E874C
		public bool IsPositive { get; private set; }

		// Token: 0x06003874 RID: 14452 RVA: 0x000EA555 File Offset: 0x000E8755
		public FeatObject(string stringId) : base(stringId)
		{
		}

		// Token: 0x06003875 RID: 14453 RVA: 0x000EA55E File Offset: 0x000E875E
		public void Initialize(string name, string description, float effectBonus, bool isPositiveEffect, FeatObject.AdditionType incrementType)
		{
			base.Initialize(new TextObject(name, null), new TextObject(description, null));
			this.EffectBonus = effectBonus;
			this.IncrementType = incrementType;
			this.IsPositive = isPositiveEffect;
			base.AfterInitialized();
		}

		// Token: 0x020007B4 RID: 1972
		public enum AdditionType
		{
			// Token: 0x04001FD2 RID: 8146
			Add,
			// Token: 0x04001FD3 RID: 8147
			AddFactor
		}
	}
}
