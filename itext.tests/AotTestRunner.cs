/*
    This file is part of the iText (R) project.
    Copyright (c) 1998-2026 Apryse Group NV
    Authors: Apryse Software.

    This program is offered under a commercial and under the AGPL license.
    For commercial licensing, contact us at https://itextpdf.com/sales.  For AGPL licensing, see below.

    AGPL licensing:
    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU Affero General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU Affero General Public License for more details.

    You should have received a copy of the GNU Affero General Public License
    along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using NUnit.Framework.Api;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;
using NUnit.Framework.Internal.Builders;

/// <summary>
/// The entry point of a test project published as a NativeAOT executable: runs the NUnit tests of this assembly
/// and exits with 1 when a test fails. dotnet test does not use it, it runs the tests with its own test host.
/// </summary>
/// <remarks>
/// NUnitLite cannot be used for this: it asks the test assembly for its file, which an assembly compiled into a
/// native executable does not have. So the fixtures are built here with the NUnit builders, which keep the NUnit
/// semantics of attributes like SetUp, TestCaseSource and TestFixtureSource.
/// The fixtures get the test classes as <see cref="NativeTypeInfo"/>, so that TestContext.CurrentContext.TestDirectory,
/// which the tests use to find their resources, is the directory of the executable.
/// Only compiled with -p:AotTests=true, see itext.tests/Directory.Build.props.
/// </remarks>
public static class AotTestRunner {
    // Timeout of a test that has no Timeout attribute of its own: 5 minutes
    private const int DEFAULT_TEST_TIMEOUT_MS = 5 * 60 * 1000;

    // The equality comparers of NUnit use reflection on these types, which NativeAOT only supports for what is kept
    // for it. NUnit reads the Key and Value of a KeyValuePair, and compares values it has no specific comparer for
    // with their IEquatable<T>.Equals, found with Type.GetInterfaceMap. Without this Assert.AreEqual(true, true) fails.
    // It also asks the expected value for it when the actual value is of another type, so for
    // Assert.AreNotEqual("text", pdfObject) the String entries are needed.
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(KeyValuePair<,>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(IEquatable<bool>))]
    [DynamicDependency("Equals(System.Boolean)", typeof(bool))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(IEquatable<String>))]
    [DynamicDependency("Equals(System.String)", typeof(String))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(IEquatable<char>))]
    [DynamicDependency("Equals(System.Char)", typeof(char))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(IEquatable<byte>))]
    [DynamicDependency("Equals(System.Byte)", typeof(byte))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(IEquatable<int>))]
    [DynamicDependency("Equals(System.Int32)", typeof(int))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(IEquatable<long>))]
    [DynamicDependency("Equals(System.Int64)", typeof(long))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(IEquatable<float>))]
    [DynamicDependency("Equals(System.Single)", typeof(float))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(IEquatable<double>))]
    [DynamicDependency("Equals(System.Double)", typeof(double))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(IEquatable<DateTime>))]
    [DynamicDependency("Equals(System.DateTime)", typeof(DateTime))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(IEquatable<TimeSpan>))]
    [DynamicDependency("Equals(System.TimeSpan)", typeof(TimeSpan))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(IEquatable<Guid>))]
    [DynamicDependency("Equals(System.Guid)", typeof(Guid))]
    // The algorithms SignedXml creates by name for the LOTL validation, as BUILDING.md (Building AOT) asks of an
    // application, see also itext.tests/AotTests.ILLink.Descriptors.xml
    [DynamicDependency(DynamicallyAccessedMemberTypes.All, "System.Security.Cryptography.SHA1Managed",
        "System.Security.Cryptography.Algorithms")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.All, "System.Security.Cryptography.SHA256Managed",
        "System.Security.Cryptography.Algorithms")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.All, "System.Security.Cryptography.SHA384Managed",
        "System.Security.Cryptography.Algorithms")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.All, "System.Security.Cryptography.SHA512Managed",
        "System.Security.Cryptography.Algorithms")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.All, "System.Security.Cryptography.RSAPKCS1SignatureFormatter",
        "System.Security.Cryptography.Algorithms")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.All, "System.Security.Cryptography.RSAPKCS1SignatureDeformatter",
        "System.Security.Cryptography.Algorithms")]
    public static int Main() {
        Assembly tests = typeof(AotTestRunner).Assembly;
        String name = tests.GetName().Name;
        NUnitTestAssemblyRunner runner = new NUnitTestAssemblyRunner(new FixtureAssemblyBuilder());
        // A test without a Timeout of its own fails when it takes longer than this (milliseconds)
        Dictionary<String, Object> settings = new Dictionary<String, Object> {
            { "DefaultTimeout", DEFAULT_TEST_TIMEOUT_MS },
        };
        runner.Load(tests, settings);
        ITestResult result = runner.Run(TestListener.NULL, TestFilter.Empty);

        PrintUnsuccessful(result);
        int skipped = result.SkipCount + result.InconclusiveCount;
        Console.WriteLine($"{result.ResultState.Status}! - Failed: {result.FailCount}, Passed: {result.PassCount}, "
            + $"Skipped: {skipped}, Total: {result.TotalCount}, Duration: {result.Duration:F1} s - "
            + $"{name} (NativeAOT)");
        // No tests at all means they were not found, not that they pass
        if (result.TotalCount == 0) {
            Console.WriteLine($"No tests found in {name}");
            return 1;
        }
        return result.ResultState.Status == TestStatus.Failed ? 1 : 0;
    }

    private static void PrintUnsuccessful(ITestResult result) {
        if (result.HasChildren) {
            foreach (ITestResult child in result.Children) {
                PrintUnsuccessful(child);
            }
        } else if (result.ResultState.Status == TestStatus.Failed) {
            Console.WriteLine($"  {result.ResultState} {result.FullName}");
            Console.WriteLine($"    {result.Message}");
            if (result.StackTrace != null) {
                Console.WriteLine(result.StackTrace);
            }
        }
    }

    /// <summary>
    /// Builds a fixture of every test class of the assembly, without asking for its file.
    /// Otherwise like the DefaultTestAssemblyBuilder of NUnit, which dotnet test uses: the fixtures are put in a tree
    /// of namespace suites (needed for SetUpFixture), the assembly attributes (like Timeout and Parallelizable) are
    /// applied and the tests are sorted. The tests then also run in the same order as with dotnet test, some of them
    /// only pass in that order.
    /// </summary>
    private sealed class FixtureAssemblyBuilder : ITestAssemblyBuilder {
        [UnconditionalSuppressMessage("Trimming", "IL2026",
            Justification = "The test assembly is a trimmer root, see itext.tests/Directory.Build.props")]
        public ITest Build(Assembly assembly, IDictionary<String, Object> options) {
            DefaultSuiteBuilder suiteBuilder = new DefaultSuiteBuilder();
            List<Test> fixtures = new List<Test>();
            foreach (Type type in assembly.GetTypes()) {
                NativeTypeInfo typeInfo = new NativeTypeInfo(new TypeWrapper(type));
                if (suiteBuilder.CanBuildFrom(typeInfo)) {
                    fixtures.Add(suiteBuilder.BuildFrom(typeInfo));
                }
            }

            TestSuite testAssembly = new TestAssembly(assembly, assembly.GetName().Name);
            if (fixtures.Count == 0) {
                testAssembly.MakeInvalid("No test fixtures were found.");
            } else {
                NamespaceTreeBuilder treeBuilder = new NamespaceTreeBuilder(testAssembly);
                treeBuilder.Add(fixtures);
                testAssembly = treeBuilder.RootSuite;
            }
            testAssembly.ApplyAttributesToTest(assembly);
            testAssembly.Sort();
            NotRunnableTests.Ignore(testAssembly);
            return testAssembly;
        }

        public ITest Build(String assemblyNameOrPath, IDictionary<String, Object> options) {
            throw new NotSupportedException("A native executable cannot load a test assembly from a file");
        }
    }

    /// <summary>
    /// The tests that cannot pass in a NativeAOT executable because of how the test is written, not because of iText.
    /// They are not run, but reported as ignored with the reason.
    /// </summary>
    /// <remarks>
    /// Do not add a test that fails because of iText: those failures are what this test run is for, as an application
    /// that uses iText runs into them too.
    /// </remarks>
    private static class NotRunnableTests {
        private const String REFLECTION_JSON = "Not run under NativeAOT: uses reflection based System.Text.Json "
            + "(JsonUtil without an IJsonTypeInfoResolver), which NativeAOT disables";

        private const String REFLECTION_FIELDS = "Not run under NativeAOT: reads the fields of iText classes with "
            + "reflection, which trimming removes";

        private static readonly Dictionary<String, String> REASONS = new Dictionary<String, String> {
            { "iText.Commons.Utils.ZipFileWriterTest.AddJsonEntryTest", REFLECTION_JSON },
            { "iText.Commons.Utils.ZipFileWriterTest.AddEntryWithSameFilePathTwiceTest", REFLECTION_JSON },
            { "iText.Commons.Utils.ZipFileWriterTest.AddSeveralEntriesToZipTest", REFLECTION_JSON },
            { "iText.Signatures.Sign.TwoPhaseSigningTest.TestWithCMS",
                "Not run under NativeAOT: reads its key with XmlSerializer, which needs runtime code generation" },
            { "Org.Jsoup.Parser.HtmlTreeBuilderStateTest.EnsureArraysAreSorted", REFLECTION_FIELDS },
            { "Org.Jsoup.Parser.HtmlTreeBuilderTest.EnsureSearchArraysAreSorted", REFLECTION_FIELDS },
        };

        /// <summary>Marks the not runnable tests among the given test and its descendants as ignored.</summary>
        public static void Ignore(ITest test) {
            if (test.HasChildren) {
                foreach (ITest child in test.Tests) {
                    Ignore(child);
                }
                return;
            }
            String reason = GetReason(test.ClassName, test.MethodName);
            if (reason != null) {
                ((Test)test).RunState = RunState.Ignored;
                test.Properties.Set(PropertyNames.SkipReason, reason);
            }
        }

        private static String GetReason(String className, String methodName) {
            if (className == null || methodName == null) {
                return null;
            }
            // The JsonUtil tests with a type resolver are named ...NonReflectionTest, those do run
            if (className == "iText.Commons.Utils.JsonUtilTest" && !methodName.EndsWith("NonReflectionTest")) {
                return REFLECTION_JSON;
            }
            String reason;
            REASONS.TryGetValue(className + "." + methodName, out reason);
            return reason;
        }
    }

    /// <summary>
    /// An assembly compiled into the native executable, located in the directory of the executable. NUnit reads the
    /// directory of a test from its code base, which such an assembly does not have.
    /// </summary>
    private sealed class NativeAssembly : Assembly {
        private readonly Assembly assembly;

        public NativeAssembly(Assembly assembly) {
            this.assembly = assembly;
        }

        public override String Location {
            get {
                return Path.Combine(AppContext.BaseDirectory, assembly.GetName().Name + ".dll");
            }
        }

        // A path and not a file URI, then NUnit takes the path from Location
        [Obsolete("Assembly.CodeBase is obsolete, but still read by NUnit")]
        public override String CodeBase {
            get {
                return Location;
            }
        }

        public override String FullName {
            get {
                return assembly.FullName;
            }
        }

        public override AssemblyName GetName(bool copiedName) {
            return assembly.GetName(copiedName);
        }

        public override Object[] GetCustomAttributes(bool inherit) {
            return assembly.GetCustomAttributes(inherit);
        }

        public override Object[] GetCustomAttributes(Type attributeType, bool inherit) {
            return assembly.GetCustomAttributes(attributeType, inherit);
        }

        public override bool IsDefined(Type attributeType, bool inherit) {
            return assembly.IsDefined(attributeType, inherit);
        }

        public override String ToString() {
            return assembly.ToString();
        }
    }

    /// <summary>A test class in a <see cref="NativeAssembly"/>, also as the class of its test methods.</summary>
    private sealed class NativeTypeInfo : ITypeInfo {
        private readonly ITypeInfo typeInfo;

        public NativeTypeInfo(ITypeInfo typeInfo) {
            this.typeInfo = typeInfo;
        }

        public Type Type {
            get {
                return typeInfo.Type;
            }
        }

        public ITypeInfo BaseType {
            get {
                return typeInfo.BaseType == null ? null : new NativeTypeInfo(typeInfo.BaseType);
            }
        }

        public String Name {
            get {
                return typeInfo.Name;
            }
        }

        public String FullName {
            get {
                return typeInfo.FullName;
            }
        }

        public Assembly Assembly {
            get {
                return new NativeAssembly(typeInfo.Assembly);
            }
        }

        public String Namespace {
            get {
                return typeInfo.Namespace;
            }
        }

        public bool IsAbstract {
            get {
                return typeInfo.IsAbstract;
            }
        }

        public bool IsGenericType {
            get {
                return typeInfo.IsGenericType;
            }
        }

        public bool ContainsGenericParameters {
            get {
                return typeInfo.ContainsGenericParameters;
            }
        }

        public bool IsGenericTypeDefinition {
            get {
                return typeInfo.IsGenericTypeDefinition;
            }
        }

        public bool IsSealed {
            get {
                return typeInfo.IsSealed;
            }
        }

        public bool IsStaticClass {
            get {
                return typeInfo.IsStaticClass;
            }
        }

        public bool IsType(Type type) {
            return typeInfo.IsType(type);
        }

        public String GetDisplayName() {
            return typeInfo.GetDisplayName();
        }

        public String GetDisplayName(Object[] args) {
            return typeInfo.GetDisplayName(args);
        }

        public Type GetGenericTypeDefinition() {
            return typeInfo.GetGenericTypeDefinition();
        }

        public ITypeInfo MakeGenericType(Type[] typeArgs) {
            return new NativeTypeInfo(typeInfo.MakeGenericType(typeArgs));
        }

        public bool HasMethodWithAttribute(Type attrType) {
            return typeInfo.HasMethodWithAttribute(attrType);
        }

        public IMethodInfo[] GetMethods(BindingFlags flags) {
            return Wrap(typeInfo.GetMethods(flags));
        }

        public IMethodInfo[] GetMethodsWithAttribute<T>(bool inherit) where T : class {
            return Wrap(typeInfo.GetMethodsWithAttribute<T>(inherit));
        }

        public ConstructorInfo GetConstructor(Type[] argTypes) {
            return typeInfo.GetConstructor(argTypes);
        }

        public bool HasConstructor(Type[] argTypes) {
            return typeInfo.HasConstructor(argTypes);
        }

        public Object Construct(Object[] args) {
            return typeInfo.Construct(args);
        }

        public T[] GetCustomAttributes<T>(bool inherit) where T : class {
            return typeInfo.GetCustomAttributes<T>(inherit);
        }

        public bool IsDefined<T>(bool inherit) where T : class {
            return typeInfo.IsDefined<T>(inherit);
        }

        public override String ToString() {
            return typeInfo.ToString();
        }

        private static IMethodInfo[] Wrap(IMethodInfo[] methods) {
            IMethodInfo[] result = new IMethodInfo[methods.Length];
            for (int i = 0; i < methods.Length; i++) {
                result[i] = new NativeMethodInfo(methods[i]);
            }
            return result;
        }
    }

    /// <summary>A method of a <see cref="NativeTypeInfo"/>.</summary>
    private sealed class NativeMethodInfo : IMethodInfo {
        private readonly IMethodInfo methodInfo;

        public NativeMethodInfo(IMethodInfo methodInfo) {
            this.methodInfo = methodInfo;
        }

        public ITypeInfo TypeInfo {
            get {
                return new NativeTypeInfo(methodInfo.TypeInfo);
            }
        }

        public MethodInfo MethodInfo {
            get {
                return methodInfo.MethodInfo;
            }
        }

        public String Name {
            get {
                return methodInfo.Name;
            }
        }

        public bool IsAbstract {
            get {
                return methodInfo.IsAbstract;
            }
        }

        public bool IsPublic {
            get {
                return methodInfo.IsPublic;
            }
        }

        public bool IsStatic {
            get {
                return methodInfo.IsStatic;
            }
        }

        public bool ContainsGenericParameters {
            get {
                return methodInfo.ContainsGenericParameters;
            }
        }

        public bool IsGenericMethod {
            get {
                return methodInfo.IsGenericMethod;
            }
        }

        public bool IsGenericMethodDefinition {
            get {
                return methodInfo.IsGenericMethodDefinition;
            }
        }

        public ITypeInfo ReturnType {
            get {
                return methodInfo.ReturnType;
            }
        }

        public IParameterInfo[] GetParameters() {
            return methodInfo.GetParameters();
        }

        public Type[] GetGenericArguments() {
            return methodInfo.GetGenericArguments();
        }

        public IMethodInfo MakeGenericMethod(params Type[] typeArguments) {
            return new NativeMethodInfo(methodInfo.MakeGenericMethod(typeArguments));
        }

        public Object Invoke(Object fixture, params Object[] args) {
            return methodInfo.Invoke(fixture, args);
        }

        public T[] GetCustomAttributes<T>(bool inherit) where T : class {
            return methodInfo.GetCustomAttributes<T>(inherit);
        }

        public bool IsDefined<T>(bool inherit) where T : class {
            return methodInfo.IsDefined<T>(inherit);
        }

        public override String ToString() {
            return methodInfo.ToString();
        }
    }
}
