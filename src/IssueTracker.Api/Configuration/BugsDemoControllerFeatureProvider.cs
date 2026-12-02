using IssueTracker.Api.Controllers;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace IssueTracker.Api.Configuration;

internal sealed class BugsDemoControllerFeatureProvider : IApplicationFeatureProvider<ControllerFeature>
{
    public void PopulateFeature(IEnumerable<ApplicationPart> parts, ControllerFeature feature)
    {
        var unrelated = feature.Controllers.Where(controller => controller.AsType() != typeof(BugsController)).ToArray();
        foreach (var controller in unrelated)
        {
            feature.Controllers.Remove(controller);
        }
    }
}
