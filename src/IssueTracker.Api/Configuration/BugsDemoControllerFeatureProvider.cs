using IssueTracker.Api.Controllers;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace IssueTracker.Api.Configuration;

internal sealed class BugsDemoControllerFeatureProvider : IApplicationFeatureProvider<ControllerFeature>
{
    private static readonly Type[] Kept =
    [
        typeof(BugsController),
        typeof(BugCollaborationController)
    ];

    public void PopulateFeature(IEnumerable<ApplicationPart> parts, ControllerFeature feature)
    {
        var unrelated = feature.Controllers
            .Where(controller => !Kept.Contains(controller.AsType()))
            .ToArray();

        foreach (var controller in unrelated)
        {
            feature.Controllers.Remove(controller);
        }
    }
}