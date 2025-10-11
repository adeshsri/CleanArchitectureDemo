using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyAppcoreCA;
using NetArchTest.Rules;
using Shouldly;

namespace MyTestCA
{
    public class ArchitectureTests
    {
        public const string DomainNameSpace = "MyAppcoreCA";
        public const string ApplicationNameSpace = "MyApplicationCA";
        public const string PresentationNameSpace = "MyApiCA";
        public const string InfrastructureNameSpace = "MyInfrastructureCA";
        [Fact]
        public void Domain_Should_Not_Have_Dependency_On_OtherProjects()
        {
            //Arrange
            var assembly = typeof(MyAppcoreCA.DependencyInjectionAppCore).Assembly;
            var otherProjects = new[] { ApplicationNameSpace , PresentationNameSpace , InfrastructureNameSpace };
            //Act
            var testResults = Types
                            .InAssembly(assembly)
                            .ShouldNot()
                            .HaveDependencyOnAll(otherProjects)
                            .GetResult();

            //Assert
            testResults.IsSuccessful.ShouldBe(true);
        }
        [Fact]
        public void Application_Should_Not_Have_Dependency_On_OtherProjects()
        {
            //Arrange
            var assembly = typeof(MyAppcoreCA.DependencyInjectionAppCore).Assembly;
            var otherProjects = new[] {  PresentationNameSpace, InfrastructureNameSpace };
            //Act
            var testResults = Types
                            .InAssembly(assembly)
                            .ShouldNot()
                            .HaveDependencyOnAll(otherProjects)
                            .GetResult();

            //Assert
            testResults.IsSuccessful.ShouldBe(true);
        }
        [Fact]
        public void Infrastructure_Should_Not_Have_Dependency_On_OtherProjects()
        {
            //Arrange
            var assembly = typeof(MyAppcoreCA.DependencyInjectionAppCore).Assembly;
            var otherProjects = new[] { PresentationNameSpace };
            //Act
            var testResults = Types
                            .InAssembly(assembly)
                            .ShouldNot()
                            .HaveDependencyOnAll(otherProjects)
                            .GetResult();

            //Assert
            testResults.IsSuccessful.ShouldBe(true);
        }
        [Fact]
        public void Handler_Should_Have__Dependency_On_Domain()
        {
            var assembly = typeof(MyApplicationCA.DependencyInjectionApplication).Assembly;
            var testResult = Types
                           .InAssembly(assembly)
                           .That()
                           .HaveNameEndingWith("Handler")
                           .Should()
                           .HaveDependencyOn(DomainNameSpace)
                           .GetResult();
            testResult.IsSuccessful.ShouldBeTrue();
                           
        }
        [Fact]
        public void Controoler_Should_Have__Dependency_On_MediatR()
        {
            var assembly = typeof(MyApiCA.DependencyInjection).Assembly;
            var testResult = Types
                           .InAssembly(assembly)
                           .That()
                           .HaveNameEndingWith("Controller")
                           .Should()
                           .HaveDependencyOn("MediatR")
                           .GetResult();


            testResult.IsSuccessful.ShouldBeTrue();

        }
    }
}
