using System;
using System.Numerics;

namespace TaleWorlds.GauntletUI.BaseTypes
{
	// Token: 0x02000051 RID: 81
	public class BasicContainer : Container
	{
		// Token: 0x06000577 RID: 1399 RVA: 0x00017112 File Offset: 0x00015312
		public BasicContainer(UIContext context) : base(context)
		{
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x0001711B File Offset: 0x0001531B
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x00017123 File Offset: 0x00015323
		public override Predicate<Widget> AcceptDropPredicate { get; set; }

		// Token: 0x0600057A RID: 1402 RVA: 0x0001712C File Offset: 0x0001532C
		public override Vector2 GetDropGizmoPosition(Vector2 draggedWidgetPosition)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00017133 File Offset: 0x00015333
		public override int GetIndexForDrop(Vector2 draggedWidgetPosition)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0001713A File Offset: 0x0001533A
		public override bool IsDragHovering { get; }

		// Token: 0x0600057D RID: 1405 RVA: 0x00017144 File Offset: 0x00015344
		public override void OnChildSelected(Widget widget)
		{
			int intValue = -1;
			for (int i = 0; i < base.ChildCount; i++)
			{
				if (widget == base.GetChild(i))
				{
					intValue = i;
				}
			}
			base.IntValue = intValue;
		}
	}
}
