using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Travel;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AirCanada.eHR.Onboarding.Interfaces.FileStorage;
using AirCanada.eHR.Onboarding.Services.Travel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Tests.Services
{
    [TestClass]
    public class DependentServiceTests
    {
        private IDependentRepository _repositoryMock = Substitute.For<IDependentRepository>();
        private IAttachmentRepository _attachmentRepoMock = Substitute.For<IAttachmentRepository>();
        private IEncryptedFileRepository _fileRepositoryMock = Substitute.For<IEncryptedFileRepository>();
        
        private DependentService _dependentService;

        [TestInitialize]
        public void Init()
        {
            _dependentService = new DependentService(_repositoryMock, _attachmentRepoMock, _fileRepositoryMock);
        }

        [TestMethod]
        public async Task UpdateDependent_ValidatesRelation()
        {
            var dependent = new Dependent
            {
                Id = Guid.NewGuid(),
                Relation = "invalid"
            };

            var success = await _dependentService.UpdateDependentAsync(string.Empty, dependent);

            Assert.IsFalse(success);
            await _repositoryMock.DidNotReceive().SaveDependentAsync(Arg.Any<string>(), Arg.Any<Dependent>());
        }

        [TestMethod]
        public async Task UpdateDependent_Saves()
        {
            var dependent = new Dependent
            {
                Id = Guid.NewGuid(),
                Relation = "SON"
            };

            await _dependentService.UpdateDependentAsync(string.Empty, dependent);

            await _repositoryMock.Received().SaveDependentAsync(string.Empty, dependent);
        }

        [TestMethod]
        public async Task AddDependent_ValidatesRelation()
        {
            var dependent = new Dependent
            {
                Id = Guid.Empty,
                Relation = "invalid"
            };

            var success = await _dependentService.AddDependentAsync(string.Empty, dependent);

            Assert.IsFalse(success);
            await _repositoryMock.DidNotReceive().SaveDependentAsync(Arg.Any<string>(), Arg.Any<Dependent>());
        }

        [TestMethod]
        public async Task AddDependent_Saves()
        {
            var dependent = new Dependent
            {
                Id = Guid.Empty,
                Relation = "SON"
            };

            await _dependentService.AddDependentAsync(string.Empty, dependent);

            await _repositoryMock.Received().SaveDependentAsync(string.Empty, dependent);
        }

        [TestMethod]
        public async Task AddDependent_SavesFile()
        {
            var attachment = new Attachment
            {
                Id = Guid.Empty,
                AttachmentType = AttachmentTypes.BirthCertificate.Code,
                Content = new byte[0],
                FileName = String.Empty,
            };

            var dependent = new Dependent
            {
                Id = Guid.Empty,
                Relation = "SON",
                Attachment = attachment
            };

            _attachmentRepoMock.AddAttachmentAsync(attachment).Returns(Task.FromResult(attachment));

            await _dependentService.AddDependentAsync(string.Empty, dependent);

            await _attachmentRepoMock.Received().AddAttachmentAsync(attachment);
            await _fileRepositoryMock.Received().SaveFileAsync(attachment);

            await _repositoryMock.Received().SaveDependentAsync(string.Empty, dependent);
            Assert.IsNotNull(attachment.EmployeeId);
        }

        [TestMethod]
        public async Task UpdateDependent_SavesFile()
        {
            var attachment = new Attachment
            {
                Id = Guid.Empty,
                AttachmentType = AttachmentTypes.BirthCertificate.Code,
                Content = new byte[0],
                FileName = String.Empty,
            };

            var dependent = new Dependent
            {
                Id = Guid.Empty,
                Relation = "SON",
                Attachment = attachment
            };

            _attachmentRepoMock.AddAttachmentAsync(attachment).Returns(Task.FromResult(attachment));

            await _dependentService.UpdateDependentAsync(string.Empty, dependent);

            await _attachmentRepoMock.Received().AddAttachmentAsync(attachment);
            await _fileRepositoryMock.Received().SaveFileAsync(attachment);

            await _repositoryMock.Received().SaveDependentAsync(string.Empty, dependent);

            Assert.IsNotNull(attachment.EmployeeId);
        }

        [TestMethod]
        public async Task UpdateDependent_ReplacesFile()
        {
            var existingAttachment = new Attachment
            {
                Id = Guid.NewGuid(),
                AttachmentType = AttachmentTypes.BirthCertificate.Code,
                Content = new byte[0],
                FileName = String.Empty,
            };

            var newAttachment = new Attachment
            {
                Id = Guid.Empty,
                AttachmentType = AttachmentTypes.BirthCertificate.Code,
                Content = new byte[0],
                FileName = String.Empty,
            };

            var existingDependent = new Dependent
            {
                Id = Guid.Empty,
                Relation = "SON",
                Attachment = existingAttachment
            };

            var newDependent = new Dependent
            {
                Id = Guid.Empty,
                Relation = "SON",
                Attachment = newAttachment
            };

            _repositoryMock.GetAllDependentsAsync(string.Empty).Returns(Task.FromResult(new List<Dependent> { existingDependent }.AsEnumerable()));
            _attachmentRepoMock.UpdateAttachmentAsync(newAttachment).Returns(Task.FromResult(newAttachment));

            await _dependentService.UpdateDependentAsync(string.Empty, newDependent);
            await _attachmentRepoMock.Received().UpdateAttachmentAsync(newAttachment);

            _fileRepositoryMock.Received().DeleteFile(existingAttachment);
            await _fileRepositoryMock.Received().SaveFileAsync(newAttachment);

            await _repositoryMock.Received().SaveDependentAsync(string.Empty, newDependent);
        }
    }
}
