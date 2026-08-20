using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace TaleWorlds.Library
{
	// Token: 0x02000094 RID: 148
	public class TestContext
	{
		// Token: 0x0600054B RID: 1355 RVA: 0x00012BEC File Offset: 0x00010DEC
		public void RunTestAux(string commandLine)
		{
			TestCommonBase.BaseInstance.IsTestEnabled = true;
			Debug.SetTestModeEnabled(true);
			string[] array = commandLine.Split(new char[]
			{
				' '
			});
			if (array.Length < 2)
			{
				return;
			}
			int num = -1;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == "/runTest")
				{
					num = i + 1;
				}
			}
			if (num >= array.Length || num == -1)
			{
				return;
			}
			string text = array[num];
			if (text == "OpenSceneOnStartup")
			{
				TestCommonBase.BaseInstance.SceneNameToOpenOnStartup = array[2];
			}
			for (int j = 3; j < array.Length; j++)
			{
				int testRandomSeed;
				int.TryParse(array[j], out testRandomSeed);
				TestCommonBase.BaseInstance.TestRandomSeed = testRandomSeed;
			}
			Debug.Print("commandLine: " + commandLine, 0, Debug.DebugColor.White, 17592186044416UL);
			Debug.Print("p: " + array.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
			Debug.Print("Looking for test: " + text, 0, Debug.DebugColor.Yellow, 17592186044416UL);
			ConstructorInfo asyncRunnerConstructor = this.GetAsyncRunnerConstructor(text);
			object obj = null;
			if (asyncRunnerConstructor != null)
			{
				obj = asyncRunnerConstructor.Invoke(new object[0]);
			}
			this._asyncRunner = (obj as AsyncRunner);
			this._awaitableAsyncRunner = (obj as AwaitableAsyncRunner);
			if (this._asyncRunner != null)
			{
				this._asyncThread = new Thread(delegate()
				{
					this._asyncRunner.Run();
				});
				this._asyncThread.Name = "ManagedAsyncThread";
				this._asyncThread.Start();
			}
			if (this._awaitableAsyncRunner != null)
			{
				this._asyncTask = this._awaitableAsyncRunner.RunAsync();
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00012D88 File Offset: 0x00010F88
		private ConstructorInfo GetAsyncRunnerConstructor(string asyncRunner)
		{
			foreach (Assembly assembly in this.GetAsyncRunnerAssemblies())
			{
				Type[] array;
				try
				{
					array = assembly.GetTypes();
				}
				catch (ReflectionTypeLoadException ex)
				{
					array = (from t in ex.Types
					where t != null
					select t).ToArray<Type>();
				}
				foreach (Type type in array)
				{
					if (type.Name == asyncRunner && (typeof(AsyncRunner).IsAssignableFrom(type) || typeof(AwaitableAsyncRunner).IsAssignableFrom(type)))
					{
						ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, new Type[0], null);
						if (constructor != null)
						{
							return constructor;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00012E78 File Offset: 0x00011078
		private Assembly[] GetAsyncRunnerAssemblies()
		{
			List<Assembly> list = new List<Assembly>();
			Assembly assembly = typeof(AsyncRunner).Assembly;
			foreach (Assembly assembly2 in AppDomain.CurrentDomain.GetAssemblies())
			{
				AssemblyName[] referencedAssemblies = assembly2.GetReferencedAssemblies();
				for (int j = 0; j < referencedAssemblies.Length; j++)
				{
					if (referencedAssemblies[j].ToString() == assembly.GetName().ToString())
					{
						list.Add(assembly2);
						break;
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00012F04 File Offset: 0x00011104
		public void OnApplicationTick(float dt)
		{
			if (this._asyncTask != null && this._asyncTask.Status == TaskStatus.Faulted)
			{
				string text = "ERROR: Mono exception occurred at async Test Run\n";
				Exception innerException = this._asyncTask.Exception.InnerException;
				if (this._asyncTask.Exception.InnerException != null)
				{
					text += this._asyncTask.Exception.InnerException.Message;
					text += "\n";
					text += this._asyncTask.Exception.InnerException.StackTrace;
				}
				this._asyncTask = null;
				Debug.Print(text, 5, Debug.DebugColor.White, 17592186044416UL);
				if (innerException != null)
				{
					ExceptionDispatchInfo.Capture(innerException).Throw();
					return;
				}
				Debug.FailedAssert(text, "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\Base\\TaleWorlds.Library\\TestContext.cs", "OnApplicationTick", 195);
				Debug.DoDelayedexit(5);
			}
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00012FDD File Offset: 0x000111DD
		public void TickTest(float dt)
		{
			if (this._asyncThread != null && this._asyncThread.IsAlive && this._asyncRunner != null)
			{
				this._asyncRunner.SyncTick();
			}
			if (this._awaitableAsyncRunner != null)
			{
				this._awaitableAsyncRunner.OnTick(dt);
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0001301B File Offset: 0x0001121B
		public void FinalizeContext()
		{
			if (this._asyncThread != null)
			{
				this._asyncThread.Join();
			}
			this._asyncThread = null;
			this._asyncRunner = null;
			this._awaitableAsyncRunner = null;
			this._asyncTask = null;
		}

		// Token: 0x040001A7 RID: 423
		private AsyncRunner _asyncRunner;

		// Token: 0x040001A8 RID: 424
		private AwaitableAsyncRunner _awaitableAsyncRunner;

		// Token: 0x040001A9 RID: 425
		private Thread _asyncThread;

		// Token: 0x040001AA RID: 426
		private Task _asyncTask;
	}
}
