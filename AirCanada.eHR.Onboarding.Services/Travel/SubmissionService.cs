using AirCanada.Core.Interfaces.Logging;
using AirCanada.Core.Messaging.Interfaces;
using AirCanada.Core.Messaging.Templates;
using AirCanada.eHR.Onboarding.Entities.Travel;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AirCanada.eHR.Onboarding.Interfaces.Services.Travel;
using AirCanada.eHR.Onboarding.Services.Templates;
using AirCanada.eHR.Platform.EmployeeProfile.Base.Interfaces.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Services.Travel
{
    internal class SubmissionService : ISubmissionService
    {
        private readonly ISubmissionRepository _repository;
        private readonly IBaseEmployeeProfileService _baseEmployeeProfileService;
        private readonly IMailService _mailService;
        private readonly EmployeeTravelProfileEmail _employeeTravelProfileEmail;
        private readonly ILogger _fileLogger;

        public SubmissionService(ISubmissionRepository repository,
                                 IBaseEmployeeProfileService baseEmployeeProfileService,
                                 IMailService mailService,
                                 IOptions<EmployeeTravelProfileEmail> employeeTravelProfileEmail,
                                 IFileLoggerProvider provider)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _baseEmployeeProfileService = baseEmployeeProfileService ?? throw new ArgumentNullException(nameof(baseEmployeeProfileService));    
            _mailService = mailService ?? throw new ArgumentNullException(nameof(mailService));
            _employeeTravelProfileEmail = employeeTravelProfileEmail.Value;
            _fileLogger = provider?.CreateLogger(string.Empty) ?? throw new ArgumentNullException(nameof(provider));
        }

        public Task<IEnumerable<SubmissionSummary>> SearchAsync(string employeeId)
        {
            return _repository.SearchAsync(employeeId);
        }

        public Task<SubmissionDetails> GetSubmissionAsync(Guid id)
        {
            return _repository.GetSubmissionAsync(id);
        }

        public async Task<bool> CreateSubmissionAsync(string employeeId, ICollection<Guid> dependents, bool sendNotification = false)
        {
            _fileLogger.LogInformation("{0:yyyy-MM-dd HH:mm} DEBUG EHRK-1412: Creating travel dependents submission for employee {1}", DateTime.UtcNow, employeeId);

            var existing = await _repository.SearchAsync(employeeId);
            if (existing.Any())
            {
                _fileLogger.LogWarning("{0:yyyy-MM-dd HH:mm} DEBUG EHRK-1412: Previous travel depenent submissions detected for employee {1}, exiting", DateTime.UtcNow, employeeId);
                return false;
            }

            var submissionId = await _repository.CreateSubmissionAsync(employeeId, dependents);
            var success = submissionId != null;

            if (submissionId != null)
            {
                _fileLogger.LogInformation("{0:yyyy-MM-dd HH:mm} DEBUG EHRK-1412: Successfully created submission {1} for employee {2}", DateTime.UtcNow, submissionId, employeeId);
            }
            else
            {
                _fileLogger.LogWarning("{0:yyyy-MM-dd HH:mm} DEBUG EHRK-1412: Could not create travel dependents submission for employee {1}", DateTime.UtcNow, employeeId);
            }

            if (success && sendNotification)
            {
                _fileLogger.LogInformation("{0:yyyy-MM-dd HH:mm} DEBUG EHRK-1412: Sending travel submission {1} notification for employee {2}", DateTime.UtcNow, submissionId, employeeId);
                success = await NotifySubmissionAsync(employeeId, submissionId);
            }

            return success;
        }

        public Task<bool> ApproveSubmissionAsync(Guid id, string approverEmployeeId)
        {
            return _repository.ApproveSubmissionAsync(id, approverEmployeeId);
        }

        private async Task<bool> NotifySubmissionAsync(string employeeId, Guid submissionId)
        {
            _employeeTravelProfileEmail.Data["EmployeeID"] =  employeeId;
            _employeeTravelProfileEmail.Data["SubmissionID"] =  submissionId.ToString();
            var profile = await _baseEmployeeProfileService.GetBaseEmployeeProfileAsync(employeeId);
            _employeeTravelProfileEmail.Data["EmployeeName"] = profile.CommonName;
            _employeeTravelProfileEmail.Data["HireDate"] = profile.WorkInfo.StartDate.ToString("yyyy-MM-dd");

            var url = TemplateHelper.FillTemplate(_employeeTravelProfileEmail.Data["Url"], _employeeTravelProfileEmail.Data);
            _employeeTravelProfileEmail.Data["Url"] = url;

            var mail = TemplateHelper.BuildMailMessage(_employeeTravelProfileEmail);

            try
            {
                await _mailService.SendAsync(mail);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
