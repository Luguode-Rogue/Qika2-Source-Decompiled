using System;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.GauntletUI
{
	// Token: 0x0200003B RID: 59
	internal class EmptyWidget : Widget
	{
		// Token: 0x060003EE RID: 1006 RVA: 0x0000FEC4 File Offset: 0x0000E0C4
		public EmptyWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000FECD File Offset: 0x0000E0CD
		protected override void OnUpdate(float dt)
		{
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000FECF File Offset: 0x0000E0CF
		protected override void OnParallelUpdate(float dt)
		{
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000FED1 File Offset: 0x0000E0D1
		protected override void OnLateUpdate(float dt)
		{
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000FED3 File Offset: 0x0000E0D3
		public override void UpdateBrushes(float dt)
		{
		}
	}
}
