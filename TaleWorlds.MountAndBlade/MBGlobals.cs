using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001CD RID: 461
	public static class MBGlobals
	{
		// Token: 0x06001BDC RID: 7132 RVA: 0x00060E63 File Offset: 0x0005F063
		public static void InitializeReferences()
		{
			if (!MBGlobals._initialized)
			{
				MBGlobals._actionSets = new Dictionary<string, MBActionSet>();
				MBGlobals._initialized = true;
			}
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x00060E7C File Offset: 0x0005F07C
		public static MBActionSet GetActionSetWithSuffix(Monster monster, bool isFemale, string suffix)
		{
			return MBGlobals.GetActionSet(ActionSetCode.GenerateActionSetNameWithSuffix(monster, isFemale, suffix));
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x00060E8C File Offset: 0x0005F08C
		public static MBActionSet GetActionSet(string actionSetCode)
		{
			MBActionSet actionSet;
			if (!MBGlobals._actionSets.TryGetValue(actionSetCode, out actionSet))
			{
				actionSet = MBActionSet.GetActionSet(actionSetCode);
				if (!actionSet.IsValid)
				{
					Debug.FailedAssert("No action set found with action set code: " + actionSetCode, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Base\\MBGlobals.cs", "GetActionSet", 40);
					throw new Exception("Invalid action set code");
				}
				MBGlobals._actionSets[actionSetCode] = actionSet;
			}
			return actionSet;
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x00060EEC File Offset: 0x0005F0EC
		public static string GetMemberName<T>(Expression<Func<T>> memberExpression)
		{
			return ((MemberExpression)memberExpression.Body).Member.Name;
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x00060F03 File Offset: 0x0005F103
		public static string GetMethodName<T>(Expression<Func<T>> memberExpression)
		{
			return ((MethodCallExpression)memberExpression.Body).Method.Name;
		}

		// Token: 0x04000922 RID: 2338
		public const float Gravity = 9.806f;

		// Token: 0x04000923 RID: 2339
		public static readonly Vec3 GravitationalAcceleration = new Vec3(0f, 0f, -9.806f, -1f);

		// Token: 0x04000924 RID: 2340
		private static bool _initialized;

		// Token: 0x04000925 RID: 2341
		private static Dictionary<string, MBActionSet> _actionSets;
	}
}
