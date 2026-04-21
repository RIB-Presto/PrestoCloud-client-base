using Newtonsoft.Json.Linq;
using Presto.Cloud.ApiClient;
using Presto.Cloud.JsonModel;
using System.Reflection;

namespace Presto.Cloud.Client.Base;

internal class PrestoCommunication
{
  private const int MaxComInsertions = 1000;

  CommandLineOptions? m_Options = null;

  public PrestoCommunication(CommandLineOptions options)
  {
    m_Options = options;
  }

  public void CallsExecution()
  {

  }
}
