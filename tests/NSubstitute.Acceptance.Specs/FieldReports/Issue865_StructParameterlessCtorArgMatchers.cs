using System.Collections.Generic;
using NUnit.Framework;

namespace NSubstitute.Acceptance.Specs.FieldReports;

/// <summary>
/// Issue from https://github.com/nsubstitute/NSubstitute/issues/865.
/// Argument matchers must treat the dummy value returned by Arg.Any/Arg.Is as the
/// zero-initialized default, even when a struct's parameterless constructor produces
/// a non-default instance via constructor chaining.
/// </summary>
public class Issue865_StructParameterlessCtorArgMatchers
{
    public readonly struct Path<TVisit, TMatch>(IReadOnlyList<TVisit> nodes)
    {
        private readonly IReadOnlyList<TVisit> _nodes = nodes;

        public Path() : this(Array.Empty<TVisit>())
        {
        }
    }

    public interface ITest
    {
        string Do<TParent, TBaseChild, TChild>(Path<Base, TParent> parentPath, Func<TParent, TBaseChild> relation)
            where TParent : Base where TBaseChild : Base where TChild : TBaseChild;
    }

    public abstract class Base;
    public sealed class Parent : Base;
    public sealed class Child : Base;

    public readonly struct StructWithChainedCtor(int value)
    {
        public int Value { get; } = value;

        public StructWithChainedCtor() : this(1)
        {
        }
    }

    public record struct RecordStructWithChainedCtor(int Value)
    {
        public RecordStructWithChainedCtor() : this(1)
        {
        }
    }

    public readonly struct StructWithoutParameterlessCtor(int value)
    {
        public int Value { get; } = value;
    }

    public interface IService
    {
        string Combine(StructWithChainedCtor value, string suffix);
        string Combine(RecordStructWithChainedCtor value, string suffix);
        string Combine(StructWithoutParameterlessCtor value, string suffix);
        string CombineNullable(StructWithChainedCtor? value, string suffix);
        string One(StructWithChainedCtor value);
    }

    [Test]
    public void ArgAny_should_match_readonly_struct_with_chained_parameterless_ctor()
    {
        var testMock = Substitute.For<ITest>();

        testMock.Do<Parent, Base, Child>(Arg.Any<Path<Base, Parent>>(), Arg.Any<Func<Parent, Child>>())
            .Returns("matched");

        var result = testMock.Do<Parent, Base, Child>(new Path<Base, Parent>([new Parent()]), _ => new Child());

        Assert.That(result, Is.EqualTo("matched"));
        testMock.Received().Do<Parent, Base, Child>(Arg.Any<Path<Base, Parent>>(), Arg.Any<Func<Parent, Child>>());
    }

    [Test]
    public void ArgAny_and_Returns_should_work_for_struct_with_chained_parameterless_ctor()
    {
        var service = Substitute.For<IService>();
        service.Combine(Arg.Any<StructWithChainedCtor>(), Arg.Any<string>()).Returns("ok");

        Assert.That(service.Combine(new StructWithChainedCtor(5), "x"), Is.EqualTo("ok"));
        Assert.DoesNotThrow(() => service.One(Arg.Any<StructWithChainedCtor>()));
    }

    [Test]
    public void ArgIs_and_Returns_should_work_for_struct_with_chained_parameterless_ctor()
    {
        var service = Substitute.For<IService>();
        service.Combine(Arg.Is<StructWithChainedCtor>(x => x.Value > 0), Arg.Is<string>(x => x == "x"))
            .Returns("ok");

        Assert.That(service.Combine(new StructWithChainedCtor(5), "x"), Is.EqualTo("ok"));
        Assert.That(service.Combine(new StructWithChainedCtor(0), "x"), Is.EqualTo(string.Empty));
    }

    [Test]
    public void Received_should_work_with_ArgAny_for_struct_with_chained_parameterless_ctor()
    {
        var service = Substitute.For<IService>();
        service.Combine(new StructWithChainedCtor(5), "x");

        service.Received().Combine(Arg.Any<StructWithChainedCtor>(), Arg.Any<string>());
        service.Received().Combine(Arg.Is<StructWithChainedCtor>(x => x.Value == 5), "x");
    }

    [Test]
    public void ArgAny_should_work_for_record_struct_with_chained_parameterless_ctor()
    {
        var service = Substitute.For<IService>();
        service.Combine(Arg.Any<RecordStructWithChainedCtor>(), Arg.Any<string>()).Returns("ok");

        Assert.That(service.Combine(new RecordStructWithChainedCtor(5), "x"), Is.EqualTo("ok"));
        service.Received().Combine(Arg.Any<RecordStructWithChainedCtor>(), Arg.Any<string>());
    }

    [Test]
    public void ArgAny_should_work_for_struct_without_parameterless_ctor()
    {
        var service = Substitute.For<IService>();
        service.Combine(Arg.Any<StructWithoutParameterlessCtor>(), Arg.Any<string>()).Returns("ok");

        Assert.That(service.Combine(new StructWithoutParameterlessCtor(5), "x"), Is.EqualTo("ok"));
        service.Received().Combine(Arg.Any<StructWithoutParameterlessCtor>(), Arg.Any<string>());
    }

    [Test]
    public void ArgAny_should_work_for_nullable_struct_with_chained_parameterless_ctor()
    {
        var service = Substitute.For<IService>();
        service.CombineNullable(Arg.Any<StructWithChainedCtor?>(), Arg.Any<string>()).Returns("ok");

        Assert.That(service.CombineNullable(new StructWithChainedCtor(5), "x"), Is.EqualTo("ok"));
        Assert.That(service.CombineNullable(null, "x"), Is.EqualTo("ok"));
        service.Received().CombineNullable(Arg.Any<StructWithChainedCtor?>(), Arg.Any<string>());
    }
}
