<h1>Unit Testing with MSTest & VSCode</h1>
<h3>Calculator Application</h3>

> Code to accompany Echo360 walkthrough Microsoft Testing Framework

### Important Configuration
Refers to fail to build MSTest Project due to Assert method
```
Assert.ThrowsExactly<DivideByZeroException>....
```
Update the MSTest Project csproj file to include the following Package References
```
<ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="18.0.1" />
    <PackageReference Include="MSTest" Version="4.1.0" />
  </ItemGroup>
```

### Unit tests for Calculator Application Covering
* Creating MSTest Project
* Creating Reference to Application under test
* Basic annotations - TestClass, TestInitialize, TestMethod
* Exception testing
* Basic Debug operations
* Use of VSCode IDE for creating and running tests

