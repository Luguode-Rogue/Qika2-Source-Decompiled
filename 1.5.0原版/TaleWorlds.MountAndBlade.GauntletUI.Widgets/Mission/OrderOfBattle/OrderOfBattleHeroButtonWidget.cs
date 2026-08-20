using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.OrderOfBattle
{
	// Token: 0x020000EF RID: 239
	public class OrderOfBattleHeroButtonWidget : ButtonWidget
	{
		// Token: 0x06000C52 RID: 3154 RVA: 0x00021C12 File Offset: 0x0001FE12
		public OrderOfBattleHeroButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00021C24 File Offset: 0x0001FE24
		private void UpdateMainHeroHueFactor()
		{
			foreach (BrushLayer brushLayer in base.Brush.Layers)
			{
				brushLayer.HueFactor = (float)(this.IsMainHero ? this.MainHeroHueFactor : 0);
			}
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x00021C8C File Offset: 0x0001FE8C
		private void UpdateMainHeroAcceptEvents()
		{
			base.DoNotAcceptEvents = (this.IsMainHero && !this.CanMainHeroAcceptEvents);
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x00021CA8 File Offset: 0x0001FEA8
		// (set) Token: 0x06000C56 RID: 3158 RVA: 0x00021CB0 File Offset: 0x0001FEB0
		public bool IsMainHero
		{
			get
			{
				return this._isMainHero;
			}
			set
			{
				if (value != this._isMainHero)
				{
					this._isMainHero = value;
					base.OnPropertyChanged(value, "IsMainHero");
					this.UpdateMainHeroHueFactor();
					this.UpdateMainHeroAcceptEvents();
				}
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x00021CDA File Offset: 0x0001FEDA
		// (set) Token: 0x06000C58 RID: 3160 RVA: 0x00021CE2 File Offset: 0x0001FEE2
		public int MainHeroHueFactor
		{
			get
			{
				return this._mainHeroHueFactor;
			}
			set
			{
				if (value != this._mainHeroHueFactor)
				{
					this._mainHeroHueFactor = value;
					base.OnPropertyChanged(value, "MainHeroHueFactor");
					this.UpdateMainHeroHueFactor();
				}
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x00021D06 File Offset: 0x0001FF06
		// (set) Token: 0x06000C5A RID: 3162 RVA: 0x00021D0E File Offset: 0x0001FF0E
		public bool CanMainHeroAcceptEvents
		{
			get
			{
				return this._canMainHeroAcceptEvents;
			}
			set
			{
				if (value != this._canMainHeroAcceptEvents)
				{
					this._canMainHeroAcceptEvents = value;
					base.OnPropertyChanged(value, "CanMainHeroAcceptEvents");
					this.UpdateMainHeroAcceptEvents();
				}
			}
		}

		// Token: 0x0400058E RID: 1422
		private bool _isMainHero;

		// Token: 0x0400058F RID: 1423
		private int _mainHeroHueFactor;

		// Token: 0x04000590 RID: 1424
		private bool _canMainHeroAcceptEvents = true;
	}
}
