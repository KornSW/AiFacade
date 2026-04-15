using AI.KornSW.Providers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.ComponentModel;
using System.Reflection;

namespace AI.KornSW {

  [TestClass()]
  public class OpenAiProviderTests {

    [TestMethod()]
    public void OpenAiProviderTest1() {

      DynamicAiServiceFactory.AiOperationsProvider = new OpenAiProvider("???");

      IMeinTool tool = DynamicAiServiceFactory.CreateInstance<IMeinTool>(ImplementationMode.AiGeneratedInmemoryCode);

      int erg = tool.MultipliziereDieDifferenzZweiterZahlenMitSichSelbst(3, 7);

      Assert.AreEqual(16, erg);

    }

  }

  public interface IMeinTool {

      int MultipliziereDieDifferenzZweiterZahlenMitSichSelbst(int ZahlA, int ZahlB);

  }

}
