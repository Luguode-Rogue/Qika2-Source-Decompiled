using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.GamepadNavigation;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CharacterDeveloper
{
	// Token: 0x0200017C RID: 380
	public class CharacterDeveloperPerksContainerWidget : Widget
	{
		// Token: 0x060013D4 RID: 5076 RVA: 0x00036079 File Offset: 0x00034279
		public CharacterDeveloperPerksContainerWidget(UIContext context) : base(context)
		{
			this._perkWidgets = new List<PerkItemButtonWidget>();
			this._navigationScopes = new List<GamepadNavigationScope>();
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x000360A0 File Offset: 0x000342A0
		private void RefreshScopes()
		{
			foreach (GamepadNavigationScope scope in this._navigationScopes)
			{
				base.GamepadNavigationContext.RemoveNavigationScope(scope);
			}
			this._navigationScopes.Clear();
			GamepadNavigationScope gamepadNavigationScope = this.BuildNewScope(this.FirstScopeID);
			this._navigationScopes.Add(gamepadNavigationScope);
			base.GamepadNavigationContext.AddNavigationScope(gamepadNavigationScope, true);
			int num = -1;
			if (this._perkWidgets.Count > 0)
			{
				num = this._perkWidgets[0].AlternativeType;
			}
			for (int i = 0; i < this._perkWidgets.Count; i++)
			{
				if (this._perkWidgets[i].AlternativeType == 0 || num == 0)
				{
					GamepadNavigationScope gamepadNavigationScope2 = this.BuildNewScope("Scope-" + i);
					this._navigationScopes.Add(gamepadNavigationScope2);
					base.GamepadNavigationContext.AddNavigationScope(gamepadNavigationScope2, true);
				}
				this._perkWidgets[i].GamepadNavigationIndex = 0;
				this._navigationScopes[this._navigationScopes.Count - 1].AddWidget(this._perkWidgets[i]);
				num = this._perkWidgets[i].AlternativeType;
			}
			for (int j = 0; j < this._navigationScopes.Count; j++)
			{
				List<Widget> list = this._navigationScopes[j].NavigatableWidgets.ToList<Widget>();
				list = (from w in list
				orderby ((PerkItemButtonWidget)w).AlternativeType
				select w).ToList<Widget>();
				this._navigationScopes[j].ClearNavigatableWidgets();
				for (int k = 0; k < list.Count; k++)
				{
					list[k].GamepadNavigationIndex = k;
					this._navigationScopes[j].AddWidget(list[k]);
				}
				if (this._navigationScopes[j].NavigatableWidgets.Count > 1)
				{
					this._navigationScopes[j].AlternateMovementStepSize = MathF.Round((float)this._navigationScopes[j].NavigatableWidgets.Count / 2f);
					this._navigationScopes[j].AlternateScopeMovements = GamepadNavigationTypes.Vertical;
				}
				this._navigationScopes[j].DownNavigationScopeID = this.DownScopeID;
				this._navigationScopes[j].UpNavigationScopeID = this.UpScopeID;
				if (j == 0)
				{
					this._navigationScopes[j].LeftNavigationScopeID = this.LeftScopeID;
					if (this._navigationScopes.Count > 1)
					{
						this._navigationScopes[j].RightNavigationScopeID = this._navigationScopes[j + 1].ScopeID;
					}
				}
				else if (j == this._navigationScopes.Count - 1)
				{
					if (this._navigationScopes.Count > 1)
					{
						this._navigationScopes[j].LeftNavigationScopeID = this._navigationScopes[j - 1].ScopeID;
					}
					this._navigationScopes[j].RightNavigationScopeID = this.RightScopeID;
				}
				else if (j > 0 && j < this._navigationScopes.Count - 1)
				{
					this._navigationScopes[j].LeftNavigationScopeID = this._navigationScopes[j - 1].ScopeID;
					this._navigationScopes[j].RightNavigationScopeID = this._navigationScopes[j + 1].ScopeID;
				}
			}
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x0003646C File Offset: 0x0003466C
		protected override void OnLateUpdate(float dt)
		{
			if (!this._initialized || this._lastPerkCount != this._perkWidgets.Count)
			{
				this.RefreshScopes();
				this._initialized = true;
				this._lastPerkCount = this._perkWidgets.Count;
			}
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x000364A7 File Offset: 0x000346A7
		private GamepadNavigationScope BuildNewScope(string scopeID)
		{
			return new GamepadNavigationScope
			{
				ScopeID = scopeID,
				ParentWidget = this,
				ScopeMovements = GamepadNavigationTypes.Horizontal,
				DoNotAutomaticallyFindChildren = true
			};
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x000364CC File Offset: 0x000346CC
		protected override void OnChildAdded(Widget child)
		{
			PerkItemButtonWidget item;
			if ((item = (child as PerkItemButtonWidget)) != null)
			{
				this._perkWidgets.Add(item);
				this._initialized = false;
			}
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x000364F8 File Offset: 0x000346F8
		protected override void OnBeforeChildRemoved(Widget child)
		{
			PerkItemButtonWidget item;
			if ((item = (child as PerkItemButtonWidget)) != null)
			{
				this._perkWidgets.Remove(item);
				this._initialized = false;
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x060013DA RID: 5082 RVA: 0x00036523 File Offset: 0x00034723
		// (set) Token: 0x060013DB RID: 5083 RVA: 0x0003652B File Offset: 0x0003472B
		public string LeftScopeID { get; set; }

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x060013DC RID: 5084 RVA: 0x00036534 File Offset: 0x00034734
		// (set) Token: 0x060013DD RID: 5085 RVA: 0x0003653C File Offset: 0x0003473C
		public string RightScopeID { get; set; }

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x060013DE RID: 5086 RVA: 0x00036545 File Offset: 0x00034745
		// (set) Token: 0x060013DF RID: 5087 RVA: 0x0003654D File Offset: 0x0003474D
		public string DownScopeID { get; set; }

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x060013E0 RID: 5088 RVA: 0x00036556 File Offset: 0x00034756
		// (set) Token: 0x060013E1 RID: 5089 RVA: 0x0003655E File Offset: 0x0003475E
		public string UpScopeID { get; set; }

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x060013E2 RID: 5090 RVA: 0x00036567 File Offset: 0x00034767
		// (set) Token: 0x060013E3 RID: 5091 RVA: 0x0003656F File Offset: 0x0003476F
		public string FirstScopeID { get; set; }

		// Token: 0x040008FE RID: 2302
		private List<GamepadNavigationScope> _navigationScopes;

		// Token: 0x040008FF RID: 2303
		private List<PerkItemButtonWidget> _perkWidgets;

		// Token: 0x04000900 RID: 2304
		private bool _initialized;

		// Token: 0x04000901 RID: 2305
		private int _lastPerkCount = -1;
	}
}
