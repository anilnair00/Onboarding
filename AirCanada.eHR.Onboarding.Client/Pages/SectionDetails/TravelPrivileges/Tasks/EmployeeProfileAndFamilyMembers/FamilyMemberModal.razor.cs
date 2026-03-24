using AirCanada.eHR.Core.UI.Forms;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Travel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.TravelPrivileges.Tasks.EmployeeProfileAndFamilyMembers
{
    public partial class FamilyMemberModal//: IDisposable
    {
        [Parameter]
        public EventCallback OnModalClose { get; set; }

        [Parameter]
        public EventCallback<Dependent> FamilyMemberSave { get; set; }

        [Parameter]
        public Dependent FamilyMember { get; set; } = new Dependent();

        [Inject]
        public IStringLocalizer<Resources.SectionResources> _sectionLocalizer { get; set; }

        private bool _HasNewFileUpload = false;
        private bool _IsRequiredNotSetFamilyMemberType = false;
        private bool _IsRequiredNotSetDateOfBirth = false;
        private bool _IsRequiredNotSetAttachment = false;
        public IEnumerable<string> MemberRelations = new List<string>();
        public Dictionary<string, IEnumerable<string>> FamilyMemberTypeToRelation = Relations.GetAllByCategory();
        public List<Relation> BirthCertificateRequiredRelations = Relations.GetChildRelationsWithBirthCertificateRequired();

        private bool _isSubmitting = false;

        private string _FamilyMemberType;
        public string FamilyMemberType
        {
            get
            {
                return _FamilyMemberType;
            }
            set
            {
                _FamilyMemberType = value;
                FamilyMember.Relation = null;
                MemberRelations = value != null && FamilyMemberTypeToRelation.ContainsKey(value) ? 
                    FamilyMemberTypeToRelation[value] : new List<string>();

                if (MemberRelations.Any())
                {
                    FamilyMemberRelationData = MemberRelations.ToDictionary(relation => relation,
                                                                                        relation => (string)_sectionLocalizer[$"FamilyMemberRelation_{relation}"]);
                }

                StateHasChanged();
            }
        }

        private DateTime DateOfBirth
        {
            get
            {
                return FamilyMember.DateOfBirth;
            }
            set
            {
                _IsRequiredNotSetDateOfBirth = value == default;
                FamilyMember.DateOfBirth = value;
                StateHasChanged();
            }
        }

        private bool IsFileUploadRequired =>
            FamilyMemberType == FamilyMemberCategories.Child.Code
            || FamilyMemberType == FamilyMemberCategories.NDepChild.Code
            || FamilyMember.Relation == Relations.StepMother.Code
            || FamilyMember.Relation == Relations.StepFather.Code;

        public List<string> Genders = new List<string>
        {
            "Male",
            "Female",
        };

        public FamilyMemberModal()
        {
            _FamilyMemberType = null;
        }

        private IDictionary<string, string> FamilyMemberTypeData = new Dictionary<string, string>();
        private IDictionary<string, string> FamilyMemberRelationData = new Dictionary<string, string>();
        private IDictionary<string, string> FamilyMemberGenderData = new Dictionary<string, string>();

        protected override void OnInitialized()
        {
            FamilyMember = new Dependent();
            FamilyMemberTypeData = FamilyMemberTypeToRelation.Keys.ToDictionary(type => type,
                                                                                type => (string)_sectionLocalizer[$"FamilyMemberType_{type}"]);
            FamilyMemberGenderData = Genders.ToDictionary(gender => gender,
                                                          gender => (string)_sectionLocalizer[$"ProfileFamilyMembers_gender_{@gender}"]);
            base.OnInitialized();
        }

        public override async Task SetParametersAsync(ParameterView parameters)
        {
            if (parameters.TryGetValue<Dependent>(nameof(FamilyMember), out var value))
            {
                FamilyMemberType = !string.IsNullOrEmpty(value?.Relation) ? GetFamilyMemberType(value.Relation) : null;
                _HasNewFileUpload = false;
            }
            await base.SetParametersAsync(parameters);
        }

        private string GetFamilyMemberType(string relation)
        {
            return FamilyMemberTypeToRelation.FirstOrDefault(x => x.Value.Contains(relation)).Key;
        }

        public async Task OnSave()
        {
            if (HasInvalidFieldsNonHandledByEditFormValidation()) return;

            if (_isSubmitting)
                return;

            _isSubmitting = true;
            try
            {
                await FamilyMemberSave.InvokeAsync(FamilyMember);
            }
            finally
            {
                _isSubmitting = false;
            }
        }

        private bool HasInvalidFieldsNonHandledByEditFormValidation()
        {
            _IsRequiredNotSetFamilyMemberType = _FamilyMemberType == null;
            _IsRequiredNotSetDateOfBirth = FamilyMember.DateOfBirth == default;
            _IsRequiredNotSetAttachment = ((_FamilyMemberType == "Child" 
                && BirthCertificateRequiredRelations.Any(r => r.Code == FamilyMember.Relation)) || _FamilyMemberType == "NDepChild" || FamilyMember.Relation == Relations.StepMother.Code || FamilyMember.Relation == Relations.StepFather.Code)
                && FamilyMember?.Attachment == null;
            return _IsRequiredNotSetFamilyMemberType || _IsRequiredNotSetDateOfBirth || _IsRequiredNotSetAttachment;
        }

        public void OnFileUploadChange(FileUploadEventArgs args)
        {
            _IsRequiredNotSetAttachment = false;

            FamilyMember.Attachment = new Attachment
            {
                AttachmentType = (FamilyMemberType == FamilyMemberCategories.Child.Code || FamilyMemberType == FamilyMemberCategories.NDepChild.Code) ? AttachmentTypes.BirthCertificate.Code : AttachmentTypes.MarriageCertificate.Code,
                FileName = args.FileName,
                Content = args.Content,
            };

            _HasNewFileUpload = true;
            StateHasChanged();
        }

        private bool DisableSave(EditContext context)
        {
            return (!_HasNewFileUpload && !context.IsModified()) || !context.Validate() || HasInvalidFieldsNonHandledByEditFormValidation();
        }
    }
}
