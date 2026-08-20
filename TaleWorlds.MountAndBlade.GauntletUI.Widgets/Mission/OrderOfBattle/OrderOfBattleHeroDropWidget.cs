using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.OrderOfBattle
{
	// Token: 0x020000F1 RID: 241
	public class OrderOfBattleHeroDropWidget : ButtonWidget
	{
		// Token: 0x06000C66 RID: 3174 RVA: 0x00021FB8 File Offset: 0x000201B8
		public OrderOfBattleHeroDropWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x00021FC1 File Offset: 0x000201C1
		protected override bool OnPreviewDrop()
		{
			this.HandleSoundEvent();
			return true;
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x00021FCA File Offset: 0x000201CA
		protected override void HandleClick()
		{
			this.HandleSoundEvent();
			base.HandleClick();
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x00021FD8 File Offset: 0x000201D8
		private void HandleSoundEvent()
		{
			switch (this.FormationClass)
			{
			case 0:
				break;
			case 1:
				base.EventFired("Infantry", Array.Empty<object>());
				return;
			case 2:
				base.EventFired("Archers", Array.Empty<object>());
				return;
			case 3:
				base.EventFired("Cavalry", Array.Empty<object>());
				return;
			case 4:
				base.EventFired("HorseArchers", Array.Empty<object>());
				return;
			case 5:
				base.EventFired("InfantryArchers", Array.Empty<object>());
				return;
			case 6:
				base.EventFired("CavalryHorseArchers", Array.Empty<object>());
				break;
			default:
				return;
			}
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00022074 File Offset: 0x00020274
		protected override bool OnPreviewDragHover()
		{
			return true;
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x00022077 File Offset: 0x00020277
		// (set) Token: 0x06000C6C RID: 3180 RVA: 0x0002207F File Offset: 0x0002027F
		[DataSourceProperty]
		public int FormationClass
		{
			get
			{
				return this._formationClass;
			}
			set
			{
				if (value != this._formationClass)
				{
					this._formationClass = value;
					base.OnPropertyChanged(value, "FormationClass");
				}
			}
		}

		// Token: 0x04000596 RID: 1430
		private int _formationClass;
	}
}
