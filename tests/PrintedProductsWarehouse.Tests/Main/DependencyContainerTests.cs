using PrintedProductsWarehouse.Main.DependencyInjection;

namespace PrintedProductsWarehouse.Tests.Main;

[TestFixture]
public class DependencyContainerTests
{
    private interface IEngine;

    private sealed class Engine : IEngine;

    private sealed class Car(IEngine engine)
    {
        public IEngine Engine { get; } = engine;
    }

    private sealed class Chicken(Egg egg)
    {
        public Egg Egg { get; } = egg;
    }

    private sealed class Egg(Chicken chicken)
    {
        public Chicken Chicken { get; } = chicken;
    }

    [Test]
    public void Singleton_IsCreatedOnceAndShared()
    {
        var created = 0;
        var container = new DependencyContainer().AddSingleton<IEngine>(_ =>
        {
            created++;
            return new Engine();
        });

        var first = container.Resolve<IEngine>();
        var second = container.Resolve<IEngine>();

        Assert.Multiple(() =>
        {
            Assert.That(second, Is.SameAs(first));
            Assert.That(created, Is.EqualTo(1));
        });
    }

    [Test]
    public void Singleton_IsCreatedOnlyWhenRequested()
    {
        var created = false;
        var container = new DependencyContainer().AddSingleton<IEngine>(_ =>
        {
            created = true;
            return new Engine();
        });

        Assert.That(created, Is.False);
        container.Resolve<IEngine>();
        Assert.That(created, Is.True);
    }

    [Test]
    public void Transient_IsCreatedOnEveryRequest()
    {
        var container = new DependencyContainer().AddTransient<IEngine>(_ => new Engine());

        var first = container.Resolve<IEngine>();
        var second = container.Resolve<IEngine>();

        Assert.That(second, Is.Not.SameAs(first));
    }

    [Test]
    public void Instance_IsReturnedAsIs()
    {
        var engine = new Engine();
        var container = new DependencyContainer().AddInstance<IEngine>(engine);

        Assert.That(container.Resolve<IEngine>(), Is.SameAs(engine));
    }

    [Test]
    public void Factory_ResolvesItsDependencies()
    {
        var container = new DependencyContainer()
            .AddSingleton<IEngine>(_ => new Engine())
            .AddTransient(c => new Car(c.Resolve<IEngine>()));

        var car = container.Resolve<Car>();

        Assert.That(car.Engine, Is.SameAs(container.Resolve<IEngine>()));
    }

    [Test]
    public void MissingRegistration_NamesTheTypeAndWhoNeedsIt()
    {
        var container = new DependencyContainer().AddTransient(c => new Car(c.Resolve<IEngine>()));

        var ex = Assert.Throws<DependencyResolutionException>(() => container.Resolve<Car>());

        Assert.That(ex!.Message, Does.Contain("No registration for IEngine").And.Contain("needed by Car"));
    }

    [Test]
    public void CircularDependency_IsReported()
    {
        var container = new DependencyContainer()
            .AddSingleton(c => new Chicken(c.Resolve<Egg>()))
            .AddSingleton(c => new Egg(c.Resolve<Chicken>()));

        var ex = Assert.Throws<DependencyResolutionException>(() => container.Resolve<Chicken>());

        Assert.That(ex!.Message, Does.Contain("Circular dependency: Chicken -> Egg -> Chicken"));
    }

    [Test]
    public void FailedResolution_LeavesContainerUsable()
    {
        var container = new DependencyContainer().AddTransient(c => new Car(c.Resolve<IEngine>()));
        Assert.Throws<DependencyResolutionException>(() => container.Resolve<Car>());

        container.AddSingleton<IEngine>(_ => new Engine());

        Assert.That(container.Resolve<Car>(), Is.Not.Null);
    }

    [Test]
    public void RegisteringTwice_Throws()
    {
        var container = new DependencyContainer().AddSingleton<IEngine>(_ => new Engine());

        Assert.Throws<DependencyResolutionException>(() => container.AddTransient<IEngine>(_ => new Engine()));
    }

    [Test]
    public void IsRegistered_ReflectsRegistrations()
    {
        var container = new DependencyContainer().AddSingleton<IEngine>(_ => new Engine());

        Assert.Multiple(() =>
        {
            Assert.That(container.IsRegistered<IEngine>(), Is.True);
            Assert.That(container.IsRegistered<Car>(), Is.False);
        });
    }
}
