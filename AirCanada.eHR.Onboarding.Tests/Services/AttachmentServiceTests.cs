using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AirCanada.eHR.Onboarding.Interfaces.FileStorage;
using AirCanada.eHR.Onboarding.Services.Checklist;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Tests.Services
{
    [TestClass]
    public class AttachmentServiceTests
    {
        private IAttachmentRepository _attachmentRepoMock;
        private IEncryptedFileRepository _fileRepositoryMock;

        private AttachmentService _attachmentService;

        [TestInitialize]
        public void Init()
        {
            _attachmentRepoMock = Substitute.For<IAttachmentRepository>();
            _fileRepositoryMock = Substitute.For<IEncryptedFileRepository>();
            _attachmentService = new AttachmentService(_attachmentRepoMock, _fileRepositoryMock);
        }

        [TestMethod]
        public async Task GetAttachmentAsync_ReturnAttachment_WhenAttachmentExists()
        {
            //Arrange
            var attachmentId = Guid.NewGuid();
            var expectedAttachment = new Attachment { Id = attachmentId };

            _attachmentRepoMock.GetAttachmentAsync(attachmentId).Returns(Task.FromResult(expectedAttachment));
            _fileRepositoryMock.GetFileBytesAsync(expectedAttachment).Returns(Task.FromResult(expectedAttachment));
            
            //Act
            var result = await _attachmentService.GetAttachmentAsync(attachmentId);

            //Assert
            Assert.IsNotNull(result);
            await _attachmentRepoMock.Received(1).GetAttachmentAsync(attachmentId);
            await _fileRepositoryMock.Received(1).GetFileBytesAsync(expectedAttachment);
        }

        [TestMethod]
        public async Task GetAttachmentAsync_ReturnNull_WhenAttachmentNotExists()
        {
            //Arrange 
            var attachmentId = Guid.NewGuid();
            _attachmentRepoMock.GetAttachmentAsync(attachmentId).Returns(Task.FromResult<Attachment>(null));

            //Act
            var result = await _attachmentService.GetAttachmentAsync(attachmentId);

            //Assert
            Assert.IsNull(result);
            await _attachmentRepoMock.Received(1).GetAttachmentAsync(attachmentId);
            await _fileRepositoryMock.DidNotReceive().GetFileBytesAsync(Arg.Any<Attachment>());
        }
    }
}
