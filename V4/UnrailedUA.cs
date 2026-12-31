using System;
using System.IO;
using System.Reflection;
using MonoMod.RuntimeDetour;
using MonoMod.Cil;
using Mono.Cecil.Cil;

[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.5.2")]

namespace UnrailedUA {
    public sealed class Bootstrap : AppDomainManager {
        private static ILHook hook;
        private static readonly object sync = new object();
        private static readonly string root = AppDomain.CurrentDomain.BaseDirectory;

        public override void InitializeNewDomain(AppDomainSetup setup) {
            base.InitializeNewDomain(setup);
            Log("InitializeNewDomain: " + AppDomain.CurrentDomain.FriendlyName);
            AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoad;
            foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
                TryPatch(a);
        }

        private static void OnAssemblyLoad(object sender, AssemblyLoadEventArgs args) {
            TryPatch(args.LoadedAssembly);
        }

        private static void TryPatch(Assembly a) {
            if (a.GetName().Name != "UnrailedPC") return;
            lock (sync) {
                if (hook != null) return;
                try {
                    Log("Game assembly loaded: " + a.FullName);
                    MethodBase target = a.ManifestModule.ResolveMethod(0x060026B7);
                    string original = BitConverter.ToString(target.GetMethodBody().GetILAsByteArray());
                    if (target.Name != "p" || target.DeclaringType.FullName != "L.Lg" ||
                        original != "7E-20-00-00-04-73-E7-00-00-0A-28-99-1D-00-06-2A")
                        throw new InvalidOperationException("Unsupported game version: " + original);
                    MethodBase parser = a.ManifestModule.ResolveMethod(0x06001D99);
                    if (!File.Exists(Path.Combine(root, "Content", "text.csv")))
                        throw new FileNotFoundException("Content/text.csv");
                    hook = new ILHook(target, il => {
                        ILCursor c = new ILCursor(il);
                        c.Emit(OpCodes.Call, typeof(Bootstrap).GetMethod("OpenCsv"));
                        c.Emit(OpCodes.Call, parser);
                        c.Emit(OpCodes.Ret);
                    });
                    Log("Hook applied: " + hook.IsApplied + "; valid: " + hook.IsValid);
                } catch (Exception e) { Log("Patch failed: " + e); }
            }
        }

        public static FileStream OpenCsv() {
            string path = Path.Combine(root, "Content", "text.csv");
            Log("Game requested external CSV: " + path);
            return File.OpenRead(path);
        }

        private static void Log(string message) {
            try {
                File.AppendAllText(Path.Combine(root, "UnrailedUA-test.log"),
                    DateTime.Now.ToString("O") + " " + message + Environment.NewLine);
            } catch { }
        }
    }
}
