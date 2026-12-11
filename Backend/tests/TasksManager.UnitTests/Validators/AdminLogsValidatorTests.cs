using TasksManager.API.Features.AdminHttpRequestLogs.GetHttpRequestLogsPaged;
using TasksManager.API.Features.AdminLogs.GetLogById;
using TasksManager.API.Features.AdminLogs.GetLogsPaged;
using TasksManager.Database.Enums;

namespace TasksManager.UnitTests.Validators
{
    public class GetLogsPagedValidatorTests
    {
        private readonly GetLogsPagedValidator _validator = new();

        [Fact]
        public void Defaults_Pass() => ValidationAssert.Valid(_validator, new GetLogsPagedQuery());

        [Fact]
        public void PageSizeOver100_Fails() =>
            ValidationAssert.Invalid(_validator, new GetLogsPagedQuery(pageSize: 101), "Page size must be between 1 and 100.");

        [Fact]
        public void SearchOver200_Fails() =>
            ValidationAssert.Invalid(_validator, new GetLogsPagedQuery(search: new string('a', 201)), "Search must be at most 200 characters.");

        [Fact]
        public void UnknownSeverity_Fails() =>
            ValidationAssert.Invalid(_validator, new GetLogsPagedQuery(severity: (LogSeverityEnum)99), "Invalid severity.");

        [Fact]
        public void UnknownType_Fails() =>
            ValidationAssert.Invalid(_validator, new GetLogsPagedQuery(type: (LogTypeEnum)99), "Invalid type.");

        [Fact]
        public void UnknownSubType_Fails() =>
            ValidationAssert.Invalid(_validator, new GetLogsPagedQuery(subType: (LogSubTypeEnum)999), "Invalid subtype.");

        [Fact]
        public void EmptyGuidFilters_Fail()
        {
            ValidationAssert.Invalid(_validator, new GetLogsPagedQuery(responsibleId: Guid.Empty), "Invalid responsible user.");
            ValidationAssert.Invalid(_validator, new GetLogsPagedQuery(affectedUserId: Guid.Empty), "Invalid affected user.");
        }

        [Fact]
        public void NonPositiveBoardOrTaskIds_Fail()
        {
            ValidationAssert.Invalid(_validator, new GetLogsPagedQuery(affectedBoardId: 0), "Invalid board.");
            ValidationAssert.Invalid(_validator, new GetLogsPagedQuery(affectedTaskId: 0), "Invalid task.");
        }

        [Fact]
        public void StartDateAfterEndDate_Fails() =>
            ValidationAssert.Invalid(
                _validator,
                new GetLogsPagedQuery(createdFrom: new DateTime(2026, 2, 1), createdTo: new DateTime(2026, 1, 1)),
                "The start date cannot be later than the end date.");

        [Fact]
        public void StartDateEqualToEndDate_Passes() =>
            ValidationAssert.Valid(
                _validator,
                new GetLogsPagedQuery(createdFrom: new DateTime(2026, 1, 1), createdTo: new DateTime(2026, 1, 1)));

        [Fact]
        public void OnlyOneDate_Passes() =>
            ValidationAssert.Valid(_validator, new GetLogsPagedQuery(createdFrom: new DateTime(2026, 1, 1)));

        [Fact]
        public void UnknownSort_Fails() =>
            ValidationAssert.Invalid(_validator, new GetLogsPagedQuery(sort: (LogSortEnum)99), "Invalid sort order.");
    }

    public class GetLogByIdValidatorTests
    {
        private readonly GetLogByIdValidator _validator = new();

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void NonPositiveId_Fails(long id) =>
            ValidationAssert.Invalid(_validator, new GetLogByIdQuery { Id = id }, "Invalid log.");

        [Fact]
        public void PositiveId_Passes() =>
            ValidationAssert.Valid(_validator, new GetLogByIdQuery { Id = 1 });
    }

    public class GetHttpRequestLogsPagedValidatorTests
    {
        private readonly GetHttpRequestLogsPagedValidator _validator = new();

        [Fact]
        public void Defaults_Pass() => ValidationAssert.Valid(_validator, new GetHttpRequestLogsPagedQuery());

        [Fact]
        public void MethodOver10Characters_Fails() =>
            ValidationAssert.Invalid(_validator, new GetHttpRequestLogsPagedQuery(method: "ABCDEFGHIJK"), "Invalid method.");

        [Theory]
        [InlineData(99)]
        [InlineData(600)]
        public void StatusCodeOutOfRange_Fails(int status) =>
            ValidationAssert.Invalid(_validator, new GetHttpRequestLogsPagedQuery(statusCode: status), "Invalid status code.");

        [Theory]
        [InlineData(100)]
        [InlineData(599)]
        public void StatusCodeLimits_Pass(int status) =>
            ValidationAssert.Valid(_validator, new GetHttpRequestLogsPagedQuery(statusCode: status));

        [Fact]
        public void EmptyUserId_Fails() =>
            ValidationAssert.Invalid(_validator, new GetHttpRequestLogsPagedQuery(userId: Guid.Empty), "Invalid user.");

        [Fact]
        public void StartDateAfterEndDate_Fails() =>
            ValidationAssert.Invalid(
                _validator,
                new GetHttpRequestLogsPagedQuery(createdFrom: new DateTime(2026, 2, 1), createdTo: new DateTime(2026, 1, 1)),
                "The start date cannot be later than the end date.");

        [Fact]
        public void UnknownSort_Fails() =>
            ValidationAssert.Invalid(_validator, new GetHttpRequestLogsPagedQuery(sort: (HttpRequestLogSortEnum)99), "Invalid sort order.");
    }
}
