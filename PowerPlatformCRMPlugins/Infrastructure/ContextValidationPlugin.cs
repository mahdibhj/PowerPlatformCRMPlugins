
namespace PowerPlatform.Plugins.Infrastructure
{
    public class ContextValidationPlugin
    {
        public string MessageName { get; set; }
        public int PipelineStage { get; set; }
        public bool Synchronous { get; set; }
        public string NamespaceClass { get; set; }
        public string ClassMethod { get; set; }
        public bool FoundContextPlugin { get; set; }
        public EnumPluginContext.NamespaceClass NamespaceClassEnum { get; set;}
    }
}
