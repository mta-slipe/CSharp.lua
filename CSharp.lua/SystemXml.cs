using System.IO;
using System.Reflection;

namespace CSharpLua {
  internal class SystemXml {
    public static Stream Content => GetFile("CSharpLua.System.xml");

    private static Stream GetFile(string name) {
      var assembly = Assembly.GetExecutingAssembly();
      var stream = assembly.GetManifestResourceStream(name);

      if (stream == null)
        throw new FileNotFoundException($"File \"{name}\" not found in embedded resources.");

      return stream;
    }
  }
}
