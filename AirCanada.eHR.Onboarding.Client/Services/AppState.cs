using AirCanada.eHR.Onboarding.Client.Helpers;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AirCanada.eHR.Onboarding.Entities;

namespace AirCanada.eHR.Onboarding.Client.Services
{
    public class AppState
    {
        public EmployeeType EmployeeType
        {
            get => _EmployeeType;
            set
            {
                _EmployeeType = value;
                NotifyStateChanged();
            }
        }

        public List<ChecklistSection> ChecklistSections;

        public List<ChecklistTask> ChecklistTasks;

        public bool IsInitialized { get; private set; } = false;

        public Section CurrentSection { get; private set; }

        private EmployeeType _EmployeeType;

        public void Initialize()
        {
            EmployeeType = EmployeeType.MGMT;
            ChecklistSections = Sections.GetAll().Select(s => new ChecklistSection() { Name = s.Name, Tasks = new List<ChecklistTask>() }).ToList();
            ChecklistTasks = new List<ChecklistTask>();
        }

        internal Section GetPrevSection(Section selectedSection)
        {
            var selected = ChecklistSections.SingleOrDefault(s => s.Section == selectedSection);
            var prevSection = ChecklistSections.OrderByDescending(s => s.SortOrder).FirstOrDefault(s => s.SortOrder < selected.SortOrder);
            return prevSection != null ? prevSection.Section : Sections.Start;
        }

        internal Section GetNextSection(Section selectedSection)
        {
            var selected = ChecklistSections.SingleOrDefault(s => s.Section == selectedSection);
            var nextSection = ChecklistSections.OrderBy(s => s.SortOrder).FirstOrDefault(s => s.SortOrder > selected.SortOrder);
            return nextSection != null ? nextSection.Section : (_AllTasksCompleted ? Sections.Completed : null);
        }

        public async Task InitializeWithDataAsync(List<ChecklistSection> sections, EmployeeType employeeType)
        {
            if (IsInitialized)
            {
                return;
            }

            EmployeeType = employeeType;
            ChecklistSections = sections;
            ChecklistTasks = ChecklistSections.SelectMany(s => s.Tasks).ToList();

            if (_NoStartedTask)
            {
                await SaveOnboardingStartAsync();
                ChangeCurrentSection(Sections.Start);
            }

            IsInitialized = true;
            NotifyStateChanged();
        }

        private bool _NoStartedTask => ChecklistSections == null ? true : ChecklistSections.All(s => s.Tasks.Where(t => t.IsToComplete).All(t => !t.IsCompleted && !t.IsStarted));
        private bool _AllTasksCompleted => ChecklistSections == null ? false : ChecklistSections.All(s => s.Tasks.Where(t => t.IsToComplete).All(t => t.IsCompleted));

        public Section GetFirstIncompleteSection()
        {
            if (_NoStartedTask) return Sections.Start;
            var incompleteSections = ChecklistSections.Where(s => s.Tasks.Any(t => t.IsToComplete && !t.IsCompleted));

            return incompleteSections.OrderBy(s => s.SortOrder).FirstOrDefault()?.Section ?? Sections.Completed;
        }

        private ITaskProgressService _TaskProgressService { get; set; }

        public AppState(ITaskProgressService taskProgressService, NavigationManager navigationManager)
        {
            _TaskProgressService = taskProgressService;
        }

        public bool IsTaskLocked(SectionTask task)
        {
            if (IsSectionLocked(task.Section)) return true;

            var checklistSection = ChecklistSections.SingleOrDefault(s => s.Section == task.Section);

            var checklistTask = checklistSection.Tasks.SingleOrDefault(t => t.Task == task);
            var prevRequiredTasks = checklistSection.Tasks.Where(t => t.IsRequired && t.SortOrder < checklistTask.SortOrder);
            var incompleteRequiredTasks = prevRequiredTasks.Any(t => !t.IsCompleted);
            return incompleteRequiredTasks;
        }

        /// <summary>
        /// 1. All sections are locked until the user completes the first one
        /// 2. The last section is locked until the user completes all previous ones
        /// 3. Sections are locked if any previous section has incomplete required tasks
        /// </summary>
        /// <param name="section">The Sections enumeration section to check</param>
        /// <returns>true if a section is locked, false otherwise</returns>
        public bool IsSectionLocked(Section section)
        {
            if (section == Sections.Start) return false;

            var firstIncompleteSection = GetFirstIncompleteSection();

            if (firstIncompleteSection == Sections.Start) return true;
            if (section == Sections.Completed) return !_AllTasksCompleted;

            var checklisSection = ChecklistSections.SingleOrDefault(s => s.Section == section);

            if (checklisSection == null) return true;

            var prevSections = ChecklistSections.Where(s => s.SortOrder < checklisSection.SortOrder);
            var prevRequiredTasks = prevSections.SelectMany(s => s.Tasks).Where(t => t.IsRequired);

            var incompleteRequiredTasks = prevRequiredTasks.Any(t => t == null || !t.IsCompleted);

            return incompleteRequiredTasks;
        }

        public bool ChangeCurrentSection(Section section)
        {
            if (IsSectionLocked(section))
            {
                return false;
            }

            CurrentSection = section;

            OnSectionChange?.Invoke();
            return true;
        }

        public TaskProgressStatus TaskProgressStatus
        {
            get
            {
                var allTasks = ChecklistSections.SelectMany(s => s.Tasks);

                return new TaskProgressStatus
                {
                    Completed = allTasks.Count(t => t.IsCompleted),
                    Total = allTasks.Count(t => t.IsToComplete),
                };
            }
        }

        public async Task MarkAsCompletedAsync(ChecklistTask task, bool isCompleted)
        {
            task.IsCompleted = isCompleted;
            NotifyStateChanged();

            var tasks = await (isCompleted
                ? _TaskProgressService.MarkTaskCompletedAsync(task.Id)
                : _TaskProgressService.MarkTaskIncompleteAsync(task.Id));
            UpdateStartedTasks(tasks);

            if (_AllTasksCompleted) ChangeCurrentSection(Sections.Completed);
        }

        private async Task SaveOnboardingStartAsync()
        {
            var tasks = await _TaskProgressService.StartOnboardingAsync();
            UpdateStartedTasks(tasks);
        }

        private void UpdateStartedTasks(IEnumerable<ChecklistTask> tasks)
        {
            foreach (var task in tasks)
            {
                var checklistTask = ChecklistTasks.FirstOrDefault(t => t.Id == task.Id);
                if (checklistTask != null)
                {
                    checklistTask.IsStarted = task.IsStarted;
                }
            }
        }

        public event Action OnChange;

        public event Action OnSectionChange;

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
