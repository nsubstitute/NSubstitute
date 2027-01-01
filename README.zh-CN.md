[English](README.md) | 简体中文

NSubstitute
========
[![Build, Test, and Format verification](https://github.com/nsubstitute/NSubstitute/actions/workflows/test.yml/badge.svg?branch=main)](https://github.com/nsubstitute/NSubstitute/actions/workflows/test.yml)
[![Nuget](https://img.shields.io/nuget/v/NSubstitute.svg)](https://www.nuget.org/packages/NSubstitute)

访问 [NSubstitute 网站](https://nsubstitute.github.io) 了解更多信息。

### 这是什么？

NSubstitute 旨在成为 .NET 模拟（mocking）库的一个友好替代品。

它试图满足我们对一个语法简洁的模拟库的渴望：让我们专注于测试的意图，而不是测试替身的配置。我们努力让最常用的操作显而易见、易于使用，同时让不常见的场景依然可被发现和访问，并且始终尽可能保留自然语言的表达方式。

非常适合测试新手，也适合那些只想用更少的噪音和更少的 lambda 来编写测试的人。

### 安装

* [NSubstitute 包](https://nuget.org/List/Packages/NSubstitute)
* 可选的 Roslyn 分析器（推荐）：
    * 用于 C# 项目：[NSubstitute.Analyzers.CSharp](https://www.nuget.org/packages/NSubstitute.Analyzers.CSharp/)
    * 用于 VB 项目：[NSubstitute.Analyzers.VisualBasic](https://www.nuget.org/packages/NSubstitute.Analyzers.VisualBasic/)

### 获取帮助

如果你对 NSubstitute 有疑问、功能请求或反馈，请在我们的项目站点[提交 issue](https://github.com/nsubstitute/NSubstitute/issues)。欢迎通过项目站点提出任何问题；不过对于 "how-to" 类的问题，你也可以尝试 [StackOverflow](https://stackoverflow.com/tags/nsubstitute) 上的 nsubstitute 标签，那里常常能从更大的编程社区得到非常好的回答。如果你的问题还涉及我们团队可能不太熟悉的其他库（例如 NSubstitute 与 Entity Framework），StackOverflow 尤其有用。

### 基本用法

假设我们有一个简单的计算器接口：

```csharp
public interface ICalculator
{
    int Add(int a, int b);
    string Mode { get; set; }
    event Action PoweringUp;
}
```
<!--
```requiredcode
ICalculator _calculator;
[SetUp]
public void SetUp() { _calculator = Substitute.For<ICalculator>(); }
```
-->

我们可以让 NSubstitute 为该类型创建一个替代实例。我们可以叫它 stub、mock、fake、spy、test double 等等，但既然我们只是想要一个能受我们控制的实例，又何必费那个劲呢？

```csharp
_calculator = Substitute.For<ICalculator>();
```

⚠️ **注意**：NSubstitute 只对接口或类中的 `virtual` 成员正常工作。替身（substitute）非 virtual 成员的类时要小心。更多信息请参阅[创建替代实例](https://nsubstitute.github.io/help/creating-a-substitute/#substituting_infrequently_and_carefully_for_classes)。

现在我们可以让替代实例在调用时返回一个值：

```csharp
_calculator.Add(1, 2).Returns(3);
Assert.That(_calculator.Add(1, 2), Is.EqualTo(3));
```

我们还可以检查替代实例收到了某个调用，而没有收到其他调用：

```csharp
_calculator.Add(1, 2);
_calculator.Received().Add(1, 2);
_calculator.DidNotReceive().Add(5, 7);
```

如果我们的 Received() 断言失败，NSubstitute 会尝试给我们一些关于问题所在的提示：

```
NSubstitute.Exceptions.ReceivedCallsException : Expected to receive a call matching:
    Add(1, 2)
Actually received no matching calls.
Received 2 non-matching calls (non-matching arguments indicated with '*' characters):
    Add(1, *5*)
    Add(*4*, *7*)
```

我们也可以用用于方法的 Returns 语法来处理属性，或者直接使用普通的属性设置器（对于可读写属性）：

```csharp
_calculator.Mode.Returns("DEC");
Assert.That(_calculator.Mode, Is.EqualTo("DEC"));

_calculator.Mode = "HEX";
Assert.That(_calculator.Mode, Is.EqualTo("HEX"));
```

NSubstitute 支持在设置返回值以及断言收到了某个调用时使用参数匹配：

```csharp
_calculator.Add(10, -5);
_calculator.Received().Add(10, Arg.Any<int>());
_calculator.Received().Add(10, Arg.Is<int>(x => x < 0));
```

我们可以使用参数匹配，同时也可以向 Returns() 传入一个函数，让替代实例多做一些事情（可能有点过头，但由你决定）：

```csharp
_calculator
   .Add(Arg.Any<int>(), Arg.Any<int>())
   .Returns(x => (int)x[0] + (int)x[1]);
Assert.That(_calculator.Add(5, 10), Is.EqualTo(15));
```

Returns() 也可以用多个参数调用，来设置一系列返回值。

```csharp
_calculator.Mode.Returns("HEX", "DEC", "BIN");
Assert.That(_calculator.Mode, Is.EqualTo("HEX"));
Assert.That(_calculator.Mode, Is.EqualTo("DEC"));
Assert.That(_calculator.Mode, Is.EqualTo("BIN"));
```

最后，我们可以在替代实例上触发事件（遗憾的是 C# 极大限制了这种语法能被简化到什么程度）：

```csharp
bool eventWasRaised = false;
_calculator.PoweringUp += () => eventWasRaised = true;

_calculator.PoweringUp += Raise.Event<Action>();
Assert.That(eventWasRaised);
```

### 构建

NSubstitute 及其测试可以使用 Visual Studio、Visual Studio Code 或任何支持 .NET 的编辑器进行编译和运行。请注意，有些测试被标记为 `[Pending]`，目前并不打算通过，因此最好在测试运行中排除 Pending 类别的测试。

发布流程 https://github.com/nsubstitute/NSubstitute/wiki/Release-procedure

### 你可能会感兴趣的其他库

* [Moq](https://github.com/Moq/moq4/wiki/Quickstart)：.NET 上最早的 Arrange-Act-Assert 模拟库，也是 NSubstitute 的一大灵感来源。
* [FakeItEasy](https://fakeiteasy.github.io/)：另一个现代的 .NET 模拟库。如果你对 NSubstitute 的语法不感冒，可以试试 FIE！
* [substitute.js](https://github.com/ffMathy/FluffySpoon.JavaScript.Testing)：一个受 NSubstitute 语法启发的 TypeScript 模拟库（npm 上的 `@fluffy-spoon/substitute`）
