
using Moq;
using Shifa.Application.Interfaces.Admin;
using Shifa.Application.Services.Admin;
using Shifa.Domain.Entities.Administration;

namespace Shifa.UnitTests.Admin;

public class AuditLogServiceTests
{
    private readonly Mock<IAuditLogRepository> _repository = new();
    private readonly AuditLogService _service;

    public AuditLogServiceTests()
    {
        _service = new AuditLogService(_repository.Object);
    }

    [Fact]
    public async Task LogAsync_ShouldAddAuditLog()
    {
        var auditLog = new AuditLog
        {
            UserId = 1,
            Action = "UserStatusUpdated",
            EntityName = "User",
            EntityId = "10",
            Details = "IsActive changed to False.",
            Timestamp = DateTime.UtcNow
        };

        await _service.LogAsync(auditLog);

        _repository.Verify(
            x => x.AddAsync(auditLog),
            Times.Once);
    }

    [Fact]
    public async Task LogAsync_ShouldThrowArgumentNullException_WhenAuditLogIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.LogAsync(null!));

        _repository.Verify(
            x => x.AddAsync(It.IsAny<AuditLog>()),
            Times.Never);
    }

    [Fact]
    public async Task LogAsync_ShouldPropagateRepositoryException()
    {
        var auditLog = new AuditLog();

        _repository.Setup(x => x.AddAsync(auditLog))
            .ThrowsAsync(new InvalidOperationException("Database error."));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.LogAsync(auditLog));
    }

    [Fact]
    public async Task GetPagedAsync_ShouldReturnRepositoryResult()
    {
        IReadOnlyList<AuditLog> logs = new List<AuditLog>
        {
            new()
            {
                UserId = 1,
                Action = "UserStatusUpdated",
                EntityName = "User",
                EntityId = "10",
                Timestamp = DateTime.UtcNow
            }
        };

        _repository.Setup(x => x.GetPagedAsync(
                1, 10, "UserStatusUpdated", "User", 1))
            .ReturnsAsync((logs, 1));

        var result = await _service.GetPagedAsync(
            1, 10, "UserStatusUpdated", "User", 1);

        Assert.Same(logs, result.Items);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task GetPagedAsync_ShouldPassNullFiltersToRepository()
    {
        IReadOnlyList<AuditLog> logs = Array.Empty<AuditLog>();

        _repository.Setup(x => x.GetPagedAsync(1, 20, null, null, null))
            .ReturnsAsync((logs, 0));

        var result = await _service.GetPagedAsync(1, 20, null, null, null);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 101)]
    public async Task GetPagedAsync_ShouldThrowArgumentException_WhenPaginationIsInvalid(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetPagedAsync(
                pageNumber, pageSize, null, null, null));

        _repository.Verify(
            x => x.GetPagedAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<int?>()),
            Times.Never);
    }

    [Fact]
    public async Task GetPagedAsync_ShouldPropagateRepositoryException()
    {
        _repository.Setup(x => x.GetPagedAsync(1, 10, null, null, null))
            .ThrowsAsync(new InvalidOperationException("Database error."));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.GetPagedAsync(1, 10, null, null, null));
    }
}
