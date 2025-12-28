using CarRepairShop.AppSettings.CurrentUser.Service;
using CarRepairShop.CRM.DTO;
using CarRepairShop.Domain.Entities;
using CarRepairShop.MainForm.Models.Tabs.CRM;
using CarRepairShop.MainForm.Presenters.Tabs.CRM;
using CarRepairShop.MainForm.Views.Tabs.CRM;
using CarRepairShop.Repositories;
using FluentAssertions;
using Moq;
using System.Windows.Forms;
using Translations = CarRepairShop.Library.Texts;

namespace CarRepairShop.UnitTests.CRMTests
{
    [TestFixture]
    public class CRMPresenterTests
    {
        private Mock<ICRMTab> _mockView;
        private Mock<IGenericRepository> _mockRepo;
        private Mock<ICurrentUserService> _mockUserService;

        [SetUp]
        public void SetUp()
        {
            _mockView = new Mock<ICRMTab>();
            _mockRepo = new Mock<IGenericRepository>();
            _mockUserService = new Mock<ICurrentUserService>();

            SetupMockRepository();
        }

        private void SetupMockRepository()
        {
            var sampleCrms = new List<CRM_Task>
            {
                new CRM_Task { TaskID = 1, Comment = "Test Task", StartDate = DateTime.Now, MechanicID = 1, ContractorID = 1, CarID = 1, Price = 100, Completed = false },
                new CRM_Task { TaskID = 2, Comment = "Test Task 2", StartDate = DateTime.Now, EndDate = DateTime.Now, MechanicID = 1, ContractorID = 1, CarID = 1, Price = 150, Completed = true }
            };

            var sampleServices = new List<CRM_Services>
            {
                new CRM_Services { TaskID = 1, ServiceID = 1, Quantity = 2 }
            };

            _mockRepo.Setup(r => r.GetAll<CRM_Task>()).Returns(sampleCrms.AsQueryable());
            _mockRepo.Setup(r => r.GetAll<CRM_Services>()).Returns(sampleServices.AsQueryable());
            _mockRepo.Setup(r => r.GetAll<Domain.Entities.Contractors>()).Returns(
                new List<Domain.Entities.Contractors>
                {
                    new Domain.Entities.Contractors { ID = 1, Name = "Jan", Surname = "Kowalski" }
                }.AsQueryable());

            _mockRepo.Setup(r => r.GetAll<ContractorsCars>()).Returns(
                new List<ContractorsCars>
                {
                    new ContractorsCars { ID = 1, BrandName = "Toyota", ModelName = "Corolla", Year = 2020 }
                }.AsQueryable());

            _mockRepo.Setup(r => r.GetAll<Domain.Entities.Users>()).Returns(
                new List<Domain.Entities.Users>
                {
                    new Domain.Entities.Users { ID = 1, Name = "Mechanik", Surname = "Samochodowy" }
                }.AsQueryable());

            _mockRepo.Setup(r => r.GetAll<Domain.Entities.Services>()).Returns(
                new List<Domain.Entities.Services>
                {
                    new Domain.Entities.Services { ID = 1, Name = "Wymiana oleju" }
                }.AsQueryable());
        }

        [Test]
        public void Constructor_ShouldInitializeDataCorrectly()
        {
            // Act
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            // Assert
            _mockRepo.Verify(r => r.GetAll<CRM_Task>(), Times.Once());
            _mockRepo.Verify(r => r.GetAll<CRM_Services>(), Times.Once());
            _mockRepo.Verify(r => r.GetAll<Domain.Entities.Contractors>(), Times.Once());
            _mockRepo.Verify(r => r.GetAll<ContractorsCars>(), Times.Once());
            _mockRepo.Verify(r => r.GetAll<Domain.Entities.Users>(), Times.Once());
            _mockRepo.Verify(r => r.GetAll<Domain.Entities.Services>(), Times.Once());
        }

        [Test]
        public void LoadData_ShouldSetCurrentWeekAndPopulateGrid()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            _mockUserService.Setup(
                s => s.HasPermission(
                    It.IsAny<Utilities.Permissions.PermissionTabs>(),
                    It.IsAny<Utilities.Permissions.PermissionType>()))
                .Returns(true);

            // Act
            _mockView.Raise(v => v.FormIsLoaded += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockView.VerifySet(v => v.FilterDateFrom = It.IsAny<DateTime>(), Times.Once());
            _mockView.Verify(v => v.PopulateCRMTasksGrid(It.IsAny<List<CRM_Model>>()), Times.Once());
            _mockView.Verify(v => v.ChangeButtonAccess(true), Times.Once());
        }

        [Test]
        public void LoadData_NoEditPermission_ShouldDisableButtons()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            _mockUserService.Setup(
                s => s.HasPermission(
                    Utilities.Permissions.PermissionTabs.CRM,
                    Utilities.Permissions.PermissionType.AllowEdit))
                .Returns(false);

            // Act
            _mockView.Raise(v => v.FormIsLoaded += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockView.Verify(v => v.ChangeButtonAccess(false), Times.Once());
        }

        [Test]
        public void LoadData_HasEditPermission_ShouldNotDisableButtons()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            _mockUserService.Setup(
                s => s.HasPermission(
                    Utilities.Permissions.PermissionTabs.CRM,
                    Utilities.Permissions.PermissionType.AllowEdit))
                .Returns(true);

            // Act
            _mockView.Raise(v => v.FormIsLoaded += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockView.Verify(v => v.ChangeButtonAccess(false), Times.Never());
        }

        [Test]
        public void OnAddButtonClicked_NoPermission_ShouldReturnEarly()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            _mockUserService.Setup(
                s => s.HasPermission(
                    It.IsAny<Utilities.Permissions.PermissionTabs>(),
                    It.IsAny<Utilities.Permissions.PermissionType>()))
                .Returns(false);

            // Act
            _mockView.Raise(v => v.AddButtonClicked += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockRepo.Verify(r => r.Insert(It.IsAny<CRM_Task>()), Times.Never());
        }

        [Test]
        public void OnAddButtonClicked_ValidData_ShouldInsertAndUpdateGrid()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            _mockUserService.Setup(
                s => s.HasPermission(
                    It.IsAny<Utilities.Permissions.PermissionTabs>(),
                    It.IsAny<Utilities.Permissions.PermissionType>()))
                .Returns(true);

            var sampleTask = new CRM_Task { TaskID = 1, Comment = "New Task", MechanicID = 1, ContractorID = 1, CarID = 1 };
            var sampleServices = new List<CRM_Services> { new CRM_Services() { TaskID = 1, Quantity = 1, ServiceID = 1 } };
            var crmFormResult = new CRMFormResult
            {
                OperationConfirmed = DialogResult.Yes,
                CRM_Task = sampleTask,
                CRM_Services = sampleServices
            };

            _mockView.Setup(v => v.OpenCRMForm()).Returns(crmFormResult);
            _mockRepo.Setup(r => r.Insert(sampleTask)).Returns(1);
            _mockRepo.Setup(r => r.Insert(sampleServices)).Returns(1);

            // Act
            _mockView.Raise(v => v.AddButtonClicked += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockRepo.Verify(r => r.Insert(sampleTask), Times.Once());
            _mockRepo.Verify(r => r.Insert(sampleServices), Times.Once());
            _mockView.Verify(v => v.PopulateCRMTasksGrid(It.IsAny<List<CRM_Model>>()), Times.Once());
        }

        [Test]
        public void OnAddButtonClicked_InsertFailed_ShouldShowError()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            _mockUserService.Setup(
                s => s.HasPermission(
                    It.IsAny<Utilities.Permissions.PermissionTabs>(),
                    It.IsAny<Utilities.Permissions.PermissionType>()))
                .Returns(true);

            var sampleTask = new CRM_Task();
            var crmFormResult = new CRMFormResult
            {
                OperationConfirmed = DialogResult.Yes,
                CRM_Task = sampleTask,
                CRM_Services = null
            };

            _mockView.Setup(v => v.OpenCRMForm()).Returns(crmFormResult);
            _mockRepo.Setup(r => r.Insert(sampleTask)).Returns(-1);

            // Act
            _mockView.Raise(v => v.AddButtonClicked += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockView.Verify(v => v.ShowMessage(It.IsAny<string>()), Times.Once());
            _mockRepo.Verify(r => r.Insert(It.IsAny<List<CRM_Services>>()), Times.Never());
        }

        [Test]
        public void OnEditButtonClicked_NoPermission_ShouldReturnEarly()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            _mockUserService.Setup(
                s => s.HasPermission(
                    It.IsAny<Utilities.Permissions.PermissionTabs>(),
                    It.IsAny<Utilities.Permissions.PermissionType>()))
                .Returns(false);
            _mockView.Setup(v => v.SelectedCRMTaskID).Returns(1);

            // Act
            _mockView.Raise(v => v.EditButtonClicked += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockRepo.Verify(r => r.Update(It.IsAny<CRM_Task>()), Times.Never());
        }

        [Test]
        public void OnEditButtonClicked_CompletedTask_ShouldNotUpdate()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            _mockUserService.Setup(
                s => s.HasPermission(
                    It.IsAny<Utilities.Permissions.PermissionTabs>(),
                    It.IsAny<Utilities.Permissions.PermissionType>()))
                .Returns(true);
            _mockView.Setup(v => v.SelectedCRMTaskID).Returns(2);

            var task = new CRM_Task { TaskID = 2, CarID = 1, ContractorID = 1, EndDate = DateTime.Now, Completed = true };
            var crmFormResult = new CRMFormResult
            {
                OperationConfirmed = DialogResult.Yes,
                CRM_Task = task,
                CRM_Services = new List<CRM_Services>()
            };

            _mockView.Setup(v => v.OpenCRMForm(2)).Returns(crmFormResult);
            _mockRepo.Setup(r => r.GetAll<CRM_Task>()).Returns(new List<CRM_Task> { task }.AsQueryable());

            // Act
            _mockView.Raise(v => v.EditButtonClicked += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockRepo.Verify(r => r.Update(It.IsAny<CRM_Task>()), Times.Never());
        }

        [Test]
        public void OnEditButtonClicked_SuccessfulUpdate_ShouldRefreshGrid()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            _mockUserService
                .Setup(
                    s => s.HasPermission(
                        It.IsAny<Utilities.Permissions.PermissionTabs>(),
                        It.IsAny<Utilities.Permissions.PermissionType>()))
                .Returns(true);
            _mockView.Setup(v => v.SelectedCRMTaskID).Returns(1);
            var task = new CRM_Task { TaskID = 1, EndDate = null, MechanicID = 1, CarID = 1, ContractorID = 1 };
            var crmFormResult = new CRMFormResult
            {
                OperationConfirmed = DialogResult.Yes,
                CRM_Task = task,
                CRM_Services = new List<CRM_Services>()
            };

            _mockRepo.Setup(r => r.GetAll<CRM_Task>()).Returns(new List<CRM_Task> { task }.AsQueryable());
            _mockView.Setup(v => v.ConfirmAction(It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            _mockView.Setup(v => v.OpenCRMForm(1)).Returns(crmFormResult);
            _mockRepo.Setup(r => r.Update(task)).Returns(true);
            _mockRepo.Setup(r => r.UseRawSql(It.IsAny<string>())).Returns(true);
            _mockRepo.Setup(r => r.Insert(It.IsAny<List<CRM_Services>>())).Returns(1);

            // Act
            _mockView.Raise(v => v.EditButtonClicked += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockView.Verify(v => v.PopulateCRMTasksGrid(It.IsAny<List<CRM_Model>>()), Times.Once());
            _mockView.Verify(v => v.ShowMessage(Translations.MainView.CRM.UpdateSuccess), Times.Once());
        }

        [Test]
        public void OnDeleteButtonClicked_NotAdmin_ShouldShowError()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            _mockUserService.Setup(s => s.IsAdmin).Returns(false);
            _mockView.Setup(v => v.SelectedCRMTaskID).Returns(1);

            // Act
            _mockView.Raise(v => v.DeleteButtonClicked += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockView.Verify(v => v.ShowMessage(Translations.MainView.CRM.MissingSuperAdminPermissions), Times.Once());
            _mockRepo.Verify(r => r.Delete(It.IsAny<CRM_Task>()), Times.Never());
        }

        [Test]
        public void OnDeleteButtonClicked_UserCancels_ShouldNotDelete()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            _mockUserService.Setup(s => s.IsAdmin).Returns(true);
            _mockView.Setup(v => v.SelectedCRMTaskID).Returns(1);
            _mockView.Setup(v => v.ConfirmAction(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            // Act
            _mockView.Raise(v => v.DeleteButtonClicked += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockRepo.Verify(r => r.Delete(It.IsAny<CRM_Task>()), Times.Never());
        }

        [Test]
        public void OnDeleteButtonClicked_Successful_ShouldRemoveFromGrid()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            _mockUserService.Setup(s => s.IsAdmin).Returns(true);
            _mockView.Setup(v => v.SelectedCRMTaskID).Returns(1);
            _mockView.Setup(v => v.ConfirmAction(It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            var task = new CRM_Task { TaskID = 1 };
            _mockRepo.Setup(r => r.GetAll<CRM_Task>()).Returns(new List<CRM_Task> { task }.AsQueryable());
            _mockRepo.Setup(r => r.Delete(It.IsAny<CRM_Task>())).Returns(true);

            // Act
            _mockView.Raise(v => v.DeleteButtonClicked += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockRepo.Verify(r => r.Delete(It.IsAny<CRM_Task>()), Times.Once());
            _mockView.Verify(v => v.PopulateCRMTasksGrid(It.IsAny<List<CRM_Model>>()), Times.Once());
            _mockView.Verify(v => v.ShowMessage(Translations.MainView.CRM.DeleteSuccess), Times.Once());
        }

        [Test]
        public void GetModels_DateRangeInvalid_ShouldReturnEmptyList()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);
            _mockView.Setup(v => v.FilterDateFrom).Returns(DateTime.Now.AddDays(1));
            _mockView.Setup(v => v.FilterDateTo).Returns(DateTime.Now);

            // Act
            _mockView.Raise(v => v.DebounceElapsed += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockView.Verify(v => v.PopulateCRMTasksGrid(new List<CRM_Model>()), Times.Once);
        }

        [Test]
        public void GetModels_ValidDateRangeWithFilters_ShouldFilterCorrectly()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            _mockView.Setup(v => v.FilterDateFrom).Returns(DateTime.Now.AddDays(-7));
            _mockView.Setup(v => v.FilterDateTo).Returns(DateTime.Now.AddDays(1));
            _mockView.Setup(v => v.FilterContractorFullName).Returns("Kowalski");
            _mockView.Setup(v => v.FilterMechanicFullName).Returns("");
            _mockView.Setup(v => v.FilterShowAllChecked).Returns(false);
            _mockView.Setup(v => v.FilterShowCompletedChecked).Returns(false);
            _mockView.Setup(v => v.FilterShowNotCompletedChecked).Returns(true);

            List<CRM_Model> capturedModels = null;
            _mockView.Setup(v => v.PopulateCRMTasksGrid(It.IsAny<List<CRM_Model>>()))
                     .Callback<List<CRM_Model>>(models => capturedModels = models);

            var expectedModel = new CRM_Model
            {
                ID = 1,
                Description = "Test Task",
                CustomerFullname = "Jan Kowalski",
                TaskCreatorFullname = "Mechanik Samochodowy",
                VehicleDetails = "Toyota Corolla 2020",
                Services = "Wymiana oleju x 2",
                StartDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                EndDate = string.Empty,
                Completed = false,
                Price = 100m
            };

            // Act
            _mockView.Raise(v => v.DebounceElapsed += null, _mockView.Object, EventArgs.Empty);

            // Assert
            capturedModels.Should().HaveCount(1);
            capturedModels.Should().ContainEquivalentOf(expectedModel);
            capturedModels[0].CustomerFullname.Should().Contain("Kowalski");
            capturedModels[0].Completed.Should().BeFalse();
        }

        [Test]
        public void FilterData_ShouldStopDebounceAndRefreshGrid()
        {
            // Arrange
            var presenter = new CRMTabPresenter(_mockView.Object, _mockRepo.Object, _mockUserService.Object);

            // Act
            _mockView.Raise(v => v.DebounceElapsed += null, _mockView.Object, EventArgs.Empty);

            // Assert
            _mockView.Verify(v => v.StopDebounce(), Times.Once());
            _mockView.Verify(v => v.PopulateCRMTasksGrid(It.IsAny<List<CRM_Model>>()), Times.Once());
        }
    }
}
