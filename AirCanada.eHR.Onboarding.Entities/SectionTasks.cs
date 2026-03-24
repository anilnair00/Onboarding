using System.Collections.Generic;
using System.Linq;

namespace AirCanada.eHR.Onboarding.Entities
{
    public class SectionTasks : Enumeration<SectionTasks, SectionTask>
    {
        public static SectionTask OnboardingGuide = new SectionTask(nameof(OnboardingGuide), "Onboarding Guide", Sections.Onboarding);
        public static SectionTask CodeOfConduct = new SectionTask(nameof(CodeOfConduct), "Code of Conduct", Sections.Onboarding);
        public static SectionTask FlightPlanOrientation = new SectionTask(nameof(FlightPlanOrientation), "Flight Path Orientation", Sections.Onboarding);
        public static SectionTask HrPrivacyPolicyBranch18Only = new SectionTask(nameof(HrPrivacyPolicyBranch18Only), "Hr Privacy Policy Branch 18 Only", Sections.Onboarding);

        public static SectionTask PersonalInfo= new SectionTask(nameof(PersonalInfo), "Personal Info", Sections.PersonalInformation);
        public static SectionTask Covid19Vaccination = new SectionTask(nameof(Covid19Vaccination), "COVID-19 Vaccination", Sections.PersonalInformation);
        public static SectionTask DemographicCensus = new SectionTask(nameof(DemographicCensus), "Demographic census", Sections.PersonalInformation);

        public static SectionTask EmployeeIdCard= new SectionTask(nameof(EmployeeIdCard), "Employee ID Card", Sections.EmployeeIdCard);

        public static SectionTask DirectDeposit= new SectionTask(nameof(DirectDeposit), "Direct Deposit", Sections.PayInformation);
        public static SectionTask FederalAndProvincialTaxes = new SectionTask(nameof(FederalAndProvincialTaxes), "Federal and Provincial Taxes", Sections.PayInformation);
        public static SectionTask ViewPayStatements = new SectionTask(nameof(ViewPayStatements), "View Pay Statements", Sections.PayInformation);
        public static SectionTask TimeBank = new SectionTask(nameof(TimeBank), "Time Bank", Sections.PayInformation);
        public static SectionTask TimeBankManagementBandEOnly = new SectionTask(nameof(TimeBankManagementBandEOnly), "Time Bank Management Band EOnly", Sections.PayInformation);

        public static SectionTask BetterFitPrograms = new SectionTask(nameof(BetterFitPrograms), "BetterFit Programs", Sections.BenefitsPrograms);
        public static SectionTask BetterFitDescription = new SectionTask(nameof(BetterFitDescription), "BetterFit Description", Sections.BenefitsPrograms);
        public static SectionTask BetterFitDecisionGuide = new SectionTask(nameof(BetterFitDecisionGuide), "Decision Guide", Sections.BenefitsPrograms);
        public static SectionTask BetterFitSupplementaryHealthPlan = new SectionTask(nameof(BetterFitSupplementaryHealthPlan), "BetterFit Supplementary Health Plan", Sections.BenefitsPrograms);
        public static SectionTask BetterFitDentalPlan = new SectionTask(nameof(BetterFitDentalPlan), "BetterFit Dental Plan", Sections.BenefitsPrograms);
        public static SectionTask GroupDisabilityIncomeProtection = new SectionTask(nameof(GroupDisabilityIncomeProtection), "Group Disability", Sections.BenefitsPrograms);
        public static SectionTask GroupDisabilityIncomeProtection_CALDA_ACPA = new SectionTask(nameof(GroupDisabilityIncomeProtection_CALDA_ACPA), "Group Disability Income Protection", Sections.BenefitsPrograms);
        public static SectionTask BetterFitLifeAndAccidentalInsurancePlan = new SectionTask(nameof(BetterFitLifeAndAccidentalInsurancePlan), "BetterFit Life and Accidental Ins", Sections.BenefitsPrograms);
        public static SectionTask BasicGroupLifeInsurance = new SectionTask(nameof(BasicGroupLifeInsurance), "Basic Group Life Ins", Sections.BenefitsPrograms);
        public static SectionTask SupplementalLifeInsurance = new SectionTask(nameof(SupplementalLifeInsurance), "Supplemental Life Ins", Sections.BenefitsPrograms);
        public static SectionTask VoluntaryAccidentalDeathDismembermentLossOfUse = new SectionTask(nameof(VoluntaryAccidentalDeathDismembermentLossOfUse), "Voluntary Accidental Ins", Sections.BenefitsPrograms);
        public static SectionTask SupplementaryHealthPlan = new SectionTask(nameof(SupplementaryHealthPlan), "Supplementary Health Plan", Sections.BenefitsPrograms);
        public static SectionTask DentalPlan = new SectionTask(nameof(DentalPlan), "Dental Plan", Sections.BenefitsPrograms);
        public static SectionTask LifeAndAccidentalInsurancePlan = new SectionTask(nameof(LifeAndAccidentalInsurancePlan), "Life and Accidental Ins", Sections.BenefitsPrograms);

        public static SectionTask BenefitsTempMgmt = new SectionTask(nameof(BenefitsTempMgmt), "Benefits Temp Mgmt", Sections.BenefitsPrograms);
        public static SectionTask BenefitsIAMAW = new SectionTask(nameof(BenefitsIAMAW), "Benefits IAM IAC IAF", Sections.BenefitsPrograms);
        public static SectionTask BenefitsUniforAcpaCaldaCupe = new SectionTask(nameof(BenefitsUniforAcpaCaldaCupe), "Benefits Unifor ACPA CALDA CUPE", Sections.BenefitsPrograms);


        public static SectionTask PensionPlan= new SectionTask(nameof(PensionPlan), "Pension Plan", Sections.Pension);
        public static SectionTask PensionPlanSrManagement = new SectionTask(nameof(PensionPlanSrManagement), "Pension Plan Sr Management", Sections.Pension);
        public static SectionTask PensionPlanExecs = new SectionTask(nameof(PensionPlanExecs), "Pension Plan Execs", Sections.Pension);
        public static SectionTask PensionPlanTCC = new SectionTask(nameof(PensionPlanTCC), "Pension Plan TCC", Sections.Pension);
        public static SectionTask PensionPlanSrManagementTCC = new SectionTask(nameof(PensionPlanSrManagementTCC), "Pension Plan Sr Management TCC", Sections.Pension);
        public static SectionTask PensionPlanSrManagementMD = new SectionTask(nameof(PensionPlanSrManagementMD), "Pension Plan Sr Management MD", Sections.Pension);
        public static SectionTask PensionPlanSrManagementTCCMD = new SectionTask(nameof(PensionPlanSrManagementTCCMD), "Pension Plan Sr Management TCC MD", Sections.Pension);
        public static SectionTask PensionPlanCALDA = new SectionTask(nameof(PensionPlanCALDA), "Pension Plan CALDA", Sections.Pension);
        public static SectionTask PensionPlanCAWCAICFO = new SectionTask(nameof(PensionPlanCAWCAICFO), "Pension Plan CAW CAI CFO", Sections.Pension);
        public static SectionTask PensionPlanCUP = new SectionTask(nameof(PensionPlanCUP), "Pension Plan CUP", Sections.Pension);
        public static SectionTask PensionPlanCAE = new SectionTask(nameof(PensionPlanCAE), "Pension Plan CAE", Sections.Pension);


        public static SectionTask ETSSignIn= new SectionTask(nameof(ETSSignIn), "ETS SignIn", Sections.TravelPrivileges);
        public static SectionTask ETSSignInTCC = new SectionTask(nameof(ETSSignInTCC),"ETS SignIn TCC", Sections.TravelPrivileges);
        public static SectionTask EmployeeProfileAndFamilyMembers = new SectionTask(nameof(EmployeeProfileAndFamilyMembers), "Employee Profile", Sections.TravelPrivileges);
        public static SectionTask TravelEligibility = new SectionTask(nameof(TravelEligibility), "Travel Eligibility", Sections.TravelPrivileges);
        public static SectionTask TravelEligibilityTCC = new SectionTask(nameof(TravelEligibilityTCC), "Travel Eligibility TCC", Sections.TravelPrivileges);

        public static SectionTask Unisync= new SectionTask(nameof(Unisync), "Unisync Guide", Sections.Uniform);
        public static SectionTask UnisyncIAMCAW = new SectionTask(nameof(Unisync), "Unisync Guide IAM CAW", Sections.Uniform);
        public static SectionTask UnisyncCUP = new SectionTask(nameof(Unisync), "Unisync Guide CUP", Sections.Uniform);

        public static SectionTask SafetyManagementSystem= new SectionTask(nameof(SafetyManagementSystem), "Safety Management System", Sections.GovernanceDocuments);
        public static SectionTask ACLanguages = new SectionTask(nameof(ACLanguages), "Official Languages", Sections.GovernanceDocuments);
        public static SectionTask PolicySuspension = new SectionTask(nameof(PolicySuspension), "Policy Suspension", Sections.GovernanceDocuments);
        public static SectionTask WorkplaceSexualHarassmentActNewYorkCity = new SectionTask(nameof(WorkplaceSexualHarassmentActNewYorkCity), "Workplace Sexual Harassment Act NewYork City", Sections.GovernanceDocuments);
        public static SectionTask TravelPrivilegesPolicy = new SectionTask(nameof(TravelPrivilegesPolicy), "Travel Privileges Policy", Sections.GovernanceDocuments);
        public static SectionTask NewJerseyStateNoticeUSNewJerseyResidentsOnly = new SectionTask(nameof(NewJerseyStateNoticeUSNewJerseyResidentsOnly), "NewJersey State Notice US NewJersey", Sections.GovernanceDocuments);
        public static SectionTask NewJerseyStateNoticeMassachusettsBasedEmployees = new SectionTask(nameof(NewJerseyStateNoticeMassachusettsBasedEmployees), "NewJersey State Notice Massachusetts", Sections.GovernanceDocuments);
        public static SectionTask EmploymentEligibilityUSI9 = new SectionTask(nameof(EmploymentEligibilityUSI9), "Employment Eligibility USI9", Sections.GovernanceDocuments);
        public static SectionTask MandatoryWorkplaceHarassmentViolencePrevention = new SectionTask(nameof(MandatoryWorkplaceHarassmentViolencePrevention), "Workplace Harassment and Violence Prevention", Sections.GovernanceDocuments);
        public static SectionTask AbsenteeismAndAttendanceStandards = new SectionTask(nameof(AbsenteeismAndAttendanceStandards), "Absenteeism and Attendance Standards", Sections.GovernanceDocuments);
        public static SectionTask CelebrateEmployeeSuccess = new SectionTask(nameof(CelebrateEmployeeSuccess), "Celebrate Employee Success", Sections.Shine);
        public static SectionTask WheredoIstart = new SectionTask(nameof(WheredoIstart), "Where do I start", Sections.Shine);
        public IEnumerable<SectionTask> GetBySection(Section section)
        {
            return GetAll().Where(t => t.Section == section);
        }
    }

    public class SectionTask : EnumerationItem<SectionTask>
    {
        public Section Section { get; private set; }

        public SectionTask(string code, string name, Section section) : base(code, name)
        {
            Section = section;
        }

    }
}
