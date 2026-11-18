using IssueTracker.Domain.Users;

namespace IssueTracker.Application.Services;

public interface IJwtTokenGenerator
{
    string Generate(User user);
}