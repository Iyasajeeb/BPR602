
using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.Tests.Common.Entities;

public class EntityTests
{
    [Fact]
    public void Constructor_ShouldGenerateId()
    {
        var entity = new TestEntity();

        Assert.NotEqual(Guid.Empty, entity.Id);
    }

    [Fact]
    public void Constructor_WithExplicitId_ShouldUseProvidedId()
    {
        var id = Guid.NewGuid();

        var entity = new TestEntity(id);

        Assert.Equal(id, entity.Id);
    }

    [Fact]
    public void Constructor_WithEmptyId_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(
            () => new TestEntity(Guid.Empty));
    }

    [Fact]
    public void Entities_WithSameTypeAndId_ShouldBeEqual()
    {
        var id = Guid.NewGuid();

        var first = new TestEntity(id);
        var second = new TestEntity(id);

        Assert.Equal(first, second);
        Assert.True(first == second);
    }

    [Fact]
    public void Entities_WithDifferentIds_ShouldNotBeEqual()
    {
        var first = new TestEntity();
        var second = new TestEntity();

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Entities_WithDifferentTypesAndSameId_ShouldNotBeEqual()
    {
        var id = Guid.NewGuid();

        var first = new TestEntity(id);
        var second = new AnotherTestEntity(id);

        Assert.False(first.Equals(second));
    }

    private sealed class TestEntity : Entity
    {
        public TestEntity()
        {
        }

        public TestEntity(Guid id) : base(id)
        {
        }
    }

    private sealed class AnotherTestEntity : Entity
    {
        public AnotherTestEntity(Guid id) : base(id)
        {
        }
    }
}
