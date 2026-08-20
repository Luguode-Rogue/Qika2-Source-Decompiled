using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Crafting
{
	// Token: 0x0200016C RID: 364
	public class CraftingWeaponTypeIconWidget : Widget
	{
		// Token: 0x06001337 RID: 4919 RVA: 0x00034753 File Offset: 0x00032953
		public CraftingWeaponTypeIconWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x0003475C File Offset: 0x0003295C
		private void UpdateIconVisual()
		{
			base.Sprite = base.Context.SpriteData.GetSprite("Crafting\\WeaponTypes\\" + this.WeaponType);
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001339 RID: 4921 RVA: 0x00034784 File Offset: 0x00032984
		// (set) Token: 0x0600133A RID: 4922 RVA: 0x0003478C File Offset: 0x0003298C
		[Editor(false)]
		public string WeaponType
		{
			get
			{
				return this._weaponType;
			}
			set
			{
				if (value != this._weaponType)
				{
					this._weaponType = value;
					this.UpdateIconVisual();
					base.OnPropertyChanged<string>(value, "WeaponType");
				}
			}
		}

		// Token: 0x040008B7 RID: 2231
		private string _weaponType;
	}
}
