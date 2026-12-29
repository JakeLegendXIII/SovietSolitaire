using MonoGame.Runtime.Browser.WebGL2;
using SovietSolitaire.Engine;
using System.Runtime.Versioning;
using System.Threading.Tasks;

namespace SovietSolitaire.WebGL2
{
	[SupportedOSPlatform("browser")]
	internal static class Program
	{
		private static async Task Main()
		{
			await BrowserGame.RunAsync(new MainGame());
		}
	}
}
