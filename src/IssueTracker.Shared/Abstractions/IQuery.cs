namespace IssueTracker.Shared.Abstractions;

public interface IQuery;

public interface IQueryValidation : IQuery, IValidationRequest;