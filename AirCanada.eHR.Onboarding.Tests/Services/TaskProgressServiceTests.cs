using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Personal;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AirCanada.eHR.Onboarding.Services.Checklist;
using AirCanada.eHR.Platform.Security.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Tests.Services
{
    [TestClass]
    public class TaskProgressServiceTests
    {
        private ITaskProgressRepository _taskProgressRepositoryMock;
        private ITaskRepository _taskRepositoryMock;
        private IEmployeeProfileRepository _employeeProfileRepositoryMock;

        private TaskProgressService _taskProgressService;
        private EmployeeProfile _testSecurityProfile;
            
        [TestInitialize]
        public void Init()
        {
            _testSecurityProfile = new EmployeeProfile
            {
                EmployeeId = string.Empty,
            };

            _taskProgressRepositoryMock = Substitute.For<ITaskProgressRepository>();
            _taskRepositoryMock = Substitute.For<ITaskRepository>();
            _employeeProfileRepositoryMock = Substitute.For<IEmployeeProfileRepository>();

            var tasks = new List<ChecklistTask>
            {
                new ChecklistTask
                {
                    Id = 1,
                    IsCompleted = false,
                    IsRequired = false,
                    IsToComplete = true,
                    SectionOrder = 2,
                    SortOrder = 1,
                },
                new ChecklistTask
                {
                    Id = 2,
                    IsCompleted = false,
                    IsRequired = true,
                    IsToComplete = true,
                    SectionOrder = 1,
                    SortOrder = 2,
                },
                new ChecklistTask
                {
                    Id = 3,
                    IsCompleted = false,
                    IsRequired = false,
                    IsToComplete = true,
                    SectionOrder = 1,
                    SortOrder= 1,
                },
            };

            _taskRepositoryMock.GetAllTasksAsync(Arg.Any<EmployeeProfile>()).Returns(Task.FromResult(tasks));
            _taskProgressRepositoryMock.MarkTaskCompletedAsync(Arg.Any<string>(), Arg.Any<int>()).Returns(Task.FromResult(true));

            _taskProgressService = new TaskProgressService(_taskProgressRepositoryMock, _taskRepositoryMock, _employeeProfileRepositoryMock);
        }

        [TestMethod]
        public async Task StartOnboarding_MarksFirstStartedAsync()
        {
            await _taskProgressService.StartOnboardingAsync(_testSecurityProfile);

            await _taskProgressRepositoryMock.Received().MarkTaskStartedAsync(Arg.Any<string>(), 3);
        }

        [TestMethod]
        public async Task StartOnboarding_SkipsStartedTaskAsync()
        {
            _taskRepositoryMock.GetAllTasksAsync(Arg.Any<EmployeeProfile>()).Returns(Task.FromResult(new List<ChecklistTask>
            {
                new ChecklistTask
                {
                    Id = 1,
                    IsStarted = true,
                    IsCompleted = false,
                    IsRequired = false,
                    IsToComplete = true,
                    SectionOrder = 2,
                    SortOrder = 1,
                },
            }));

            var success = await _taskProgressService.StartOnboardingAsync(_testSecurityProfile);

            await _taskProgressRepositoryMock.DidNotReceive().MarkTaskStartedAsync(Arg.Any<string>(), 1);

            Assert.IsTrue(success);
        }

        [TestMethod]
        public async Task MarkTaskCompleted_CompletesTaskAsync()
        {
            await _taskProgressService.MarkTaskCompletedAsync(_testSecurityProfile, 3);

            await _taskProgressRepositoryMock.Received().MarkTaskCompletedAsync(Arg.Any<string>(), 3);
            await _taskProgressRepositoryMock.Received().MarkTaskStartedAsync(Arg.Any<string>(), 2);
        }

        [TestMethod]
        public async Task MarkTaskCompleted_CompletesRequiredTaskAsync()
        {
            await _taskProgressService.MarkTaskCompletedAsync(_testSecurityProfile, 2);

            await _taskProgressRepositoryMock.Received().MarkTaskCompletedAsync(Arg.Any<string>(), 2);
            await _taskProgressRepositoryMock.Received().MarkTaskStartedAsync(Arg.Any<string>(), 1);
        }

        [TestMethod]
        public async Task MarkTaskCompleted_VerifiesRequiredTasksAsync()
        {
            await _taskProgressService.MarkTaskCompletedAsync(_testSecurityProfile, 1);

            await _taskProgressRepositoryMock.DidNotReceive().MarkTaskCompletedAsync(Arg.Any<string>(), 1);
        }

        [TestMethod]
        public async Task MarkTaskCompleted_AllowedIfRequiredTaskInSameSection()
        {
            var tasks = new List<ChecklistTask>
            {
                new ChecklistTask
                {
                    Id = 1,
                    IsCompleted = false,
                    IsRequired = false,
                    IsToComplete = true,
                    SectionOrder = 2,
                    SortOrder = 2,
                },
                new ChecklistTask
                {
                    Id = 2,
                    IsCompleted = false,
                    IsRequired = true,
                    IsToComplete = true,
                    SectionOrder = 2,
                    SortOrder = 1,
                },
                new ChecklistTask
                {
                    Id = 3,
                    IsCompleted = false,
                    IsRequired = false,
                    IsToComplete = true,
                    SectionOrder = 1,
                    SortOrder= 1,
                },
            };

            _taskRepositoryMock.GetAllTasksAsync(Arg.Any<EmployeeProfile>()).Returns(Task.FromResult(tasks));

            await _taskProgressService.MarkTaskCompletedAsync(_testSecurityProfile, 1);
            await _taskProgressRepositoryMock.Received().MarkTaskCompletedAsync(string.Empty, 1);
        }

        [TestMethod]
        public async Task MarkTaskCompleted_SkipsInformationTasks()
        {
            var tasks = new List<ChecklistTask>
            {
                new ChecklistTask
                {
                    Id = 1,
                    IsCompleted = false,
                    IsRequired = false,
                    IsToComplete = true,
                    SectionOrder = 1,
                    SortOrder = 1,
                },
                new ChecklistTask
                {
                    Id = 2,
                    IsCompleted = false,
                    IsRequired = false,
                    IsToComplete = false,
                    SectionOrder = 1,
                    SortOrder = 2,
                },
                new ChecklistTask
                {
                    Id = 3,
                    IsCompleted = false,
                    IsRequired = false,
                    IsToComplete = true,
                    SectionOrder = 1,
                    SortOrder= 3,
                },
            };

            _taskRepositoryMock.GetAllTasksAsync(Arg.Any<EmployeeProfile>()).Returns(Task.FromResult(tasks));

            await _taskProgressService.MarkTaskCompletedAsync(_testSecurityProfile, 1);

            await _taskProgressRepositoryMock.Received().MarkTaskStartedAsync(Arg.Any<string>(), 3);
            await _taskProgressRepositoryMock.DidNotReceive().MarkTaskStartedAsync(string.Empty, 2);
        }

        [TestMethod]
        public async Task StartOnboarding_CreatesEmployeeProfileAsync()
        {
            await _taskProgressService.StartOnboardingAsync(new EmployeeProfile { EmployeeId = "EMPLOYEE" });

            await _employeeProfileRepositoryMock.Received().AddProfileAsync(Arg.Is<OnboardingProfile>(ep => ep.EmployeeId == "EMPLOYEE"));
        }

        [TestMethod]
        public async Task StartOnboarding_SkipsEmployeeProfileIfExistsAsync()
        {
            var employeeId = "EMPLOYEE";

            _employeeProfileRepositoryMock.GetProfileAsync(employeeId).Returns(Task.FromResult(new OnboardingProfile()));

            await _taskProgressService.StartOnboardingAsync(new EmployeeProfile { EmployeeId = employeeId });

            await _employeeProfileRepositoryMock.DidNotReceive().AddProfileAsync(Arg.Is<OnboardingProfile>(ep => ep.EmployeeId == employeeId));
        }
    }
}
