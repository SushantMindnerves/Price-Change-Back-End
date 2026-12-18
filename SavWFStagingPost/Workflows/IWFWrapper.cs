using CommonLibrary;
using SavWFStagingPost.Models;

namespace SavWFStagingPost.Workflows
{
    interface IWFWrapper
    {
        string processTemplateId { get; set; }
        string processInstanceId { get; set; }

        ERPPostResult PostToErp();

        bool PopulateFromJson(string json);
    }
}
