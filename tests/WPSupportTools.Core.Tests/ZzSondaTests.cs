using WPSupportTools.Core.Execution; using WPSupportTools.Core.Modules.Unilab; using WPSupportTools.Core.Platform;
namespace WPSupportTools.Core.Tests;
public class ZzSondaTests(Xunit.Abstractions.ITestOutputHelper o)
{
    [Fact]
    public async Task Sonda()
    {
        var s = UnilabModule.CreateInstall(PlatformServices.Windows); s.Inputs[UnilabState.License] = "@00000ensaio01";
        o.WriteLine("## antes " + PlatformServices.Windows.Unilab.InstalledVersion());
        var r = await new SequenceRunner(isElevated: true).RunAsync(s, new DelegateRunEventSink(e => o.WriteLine("   " + e)));
        o.WriteLine($"## {r.Outcome}"); foreach (var x in r.Results) o.WriteLine($"## {x.Outcome} {x.Message} {x.ErrorDetail}");
        o.WriteLine("## depois " + PlatformServices.Windows.Unilab.InstalledVersion());
        Assert.StartsWith("2.0.0", PlatformServices.Windows.Unilab.InstalledVersion());
        await Task.Delay(15000);
    }
}
