


using BrandingMartProjectDomain;
using SharedApplication;
namespace BrandingMartProjectApplication
{

    public record DeleteDisplayFileForPostCommand(Guid DisplayFileForPostID) : ICommand<bool>;
}
