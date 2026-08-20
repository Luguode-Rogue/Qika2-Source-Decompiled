using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003A7 RID: 935
	public class EducationState : GameState
	{
		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x060036BA RID: 14010 RVA: 0x000DF011 File Offset: 0x000DD211
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x060036BB RID: 14011 RVA: 0x000DF014 File Offset: 0x000DD214
		// (set) Token: 0x060036BC RID: 14012 RVA: 0x000DF01C File Offset: 0x000DD21C
		public Hero Child { get; private set; }

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x060036BD RID: 14013 RVA: 0x000DF025 File Offset: 0x000DD225
		// (set) Token: 0x060036BE RID: 14014 RVA: 0x000DF02D File Offset: 0x000DD22D
		public IEducationStateHandler Handler
		{
			get
			{
				return this._handler;
			}
			set
			{
				this._handler = value;
			}
		}

		// Token: 0x060036BF RID: 14015 RVA: 0x000DF036 File Offset: 0x000DD236
		public EducationState()
		{
			Debug.FailedAssert("Do not use EducationState with default constructor!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\GameState\\EducationState.cs", ".ctor", 22);
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x000DF054 File Offset: 0x000DD254
		public EducationState(Hero child)
		{
			this.Child = child;
		}

		// Token: 0x04000F5B RID: 3931
		private IEducationStateHandler _handler;
	}
}
