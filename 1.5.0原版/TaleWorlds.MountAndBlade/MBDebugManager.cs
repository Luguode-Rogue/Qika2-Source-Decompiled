using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001C6 RID: 454
	public class MBDebugManager : IDebugManager
	{
		// Token: 0x06001B70 RID: 7024 RVA: 0x00060244 File Offset: 0x0005E444
		void IDebugManager.SetCrashReportCustomString(string customString)
		{
			Utilities.SetCrashReportCustomString(customString);
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x0006024C File Offset: 0x0005E44C
		void IDebugManager.SetCrashReportCustomStack(string customStack)
		{
			Utilities.SetCrashReportCustomStack(customStack);
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x00060254 File Offset: 0x0005E454
		void IDebugManager.ShowWarning(string message)
		{
			MBDebug.ShowWarning(message);
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x0006025C File Offset: 0x0005E45C
		void IDebugManager.ShowError(string message)
		{
			MBDebug.ShowError(message);
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x00060264 File Offset: 0x0005E464
		void IDebugManager.ShowMessageBox(string lpText, string lpCaption, uint uType)
		{
			MBDebug.ShowMessageBox(lpText, lpCaption, uType);
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x0006026F File Offset: 0x0005E46F
		void IDebugManager.Assert(bool condition, string message, string callerFile, string callerMethod, int callerLine)
		{
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x00060271 File Offset: 0x0005E471
		void IDebugManager.SilentAssert(bool condition, string message, bool getDump, string callerFile, string callerMethod, int callerLine)
		{
			MBDebug.SilentAssert(condition, message, getDump, callerFile, callerMethod, callerLine);
		}

		// Token: 0x06001B77 RID: 7031 RVA: 0x00060281 File Offset: 0x0005E481
		void IDebugManager.Print(string message, int logLevel, Debug.DebugColor color, ulong debugFilter)
		{
			MBDebug.Print(message, logLevel, color, debugFilter);
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x0006028D File Offset: 0x0005E48D
		void IDebugManager.PrintError(string error, string stackTrace, ulong debugFilter)
		{
			MBDebug.Print(error, 0, Debug.DebugColor.White, debugFilter);
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x00060299 File Offset: 0x0005E499
		void IDebugManager.PrintWarning(string warning, ulong debugFilter)
		{
			MBDebug.Print(warning, 0, Debug.DebugColor.White, debugFilter);
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x000602A5 File Offset: 0x0005E4A5
		void IDebugManager.DisplayDebugMessage(string message)
		{
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x000602A7 File Offset: 0x0005E4A7
		void IDebugManager.WatchVariable(string name, object value)
		{
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x000602A9 File Offset: 0x0005E4A9
		void IDebugManager.WriteDebugLineOnScreen(string message)
		{
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x000602AB File Offset: 0x0005E4AB
		void IDebugManager.RenderDebugLine(Vec3 position, Vec3 direction, uint color, bool depthCheck, float time)
		{
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x000602AD File Offset: 0x0005E4AD
		void IDebugManager.RenderDebugSphere(Vec3 position, float radius, uint color, bool depthCheck, float time)
		{
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x000602AF File Offset: 0x0005E4AF
		void IDebugManager.RenderDebugFrame(MatrixFrame frame, float lineLength, float time)
		{
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x000602B1 File Offset: 0x0005E4B1
		void IDebugManager.RenderDebugText(float screenX, float screenY, string text, uint color, float time)
		{
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x000602B3 File Offset: 0x0005E4B3
		void IDebugManager.RenderDebugText3D(Vec3 position, string text, uint color, int screenPosOffsetX, int screenPosOffsetY, float time)
		{
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x000602B5 File Offset: 0x0005E4B5
		void IDebugManager.RenderDebugRectWithColor(float left, float bottom, float right, float top, uint color)
		{
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x000602B7 File Offset: 0x0005E4B7
		Vec3 IDebugManager.GetDebugVector()
		{
			return MBDebug.DebugVector;
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x000602BE File Offset: 0x0005E4BE
		void IDebugManager.SetDebugVector(Vec3 value)
		{
			MBDebug.DebugVector = value;
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x000602C6 File Offset: 0x0005E4C6
		void IDebugManager.SetTestModeEnabled(bool testModeEnabled)
		{
			MBDebug.TestModeEnabled = testModeEnabled;
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x000602CE File Offset: 0x0005E4CE
		void IDebugManager.AbortGame()
		{
			MBDebug.AbortGame(5);
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x000602D6 File Offset: 0x0005E4D6
		void IDebugManager.DoDelayedexit(int returnCode)
		{
			Utilities.DoDelayedexit(returnCode);
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x000602DE File Offset: 0x0005E4DE
		void IDebugManager.ReportMemoryBookmark(string message)
		{
		}
	}
}
