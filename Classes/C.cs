
namespace made_api.Classes
{
    public static class C
    {
        public const string RoleAdmin = "Admin";
        public const string RoleFinance = "Finance";
        public const string RoleVet = "Veterinarian";
        public const string RoleParamedic = "Paramedic";
        public const string RoleGroomer = "Groomer";
        public const string RoleFrontDesk = "FrontDesk";

        public const string RoleAll = "Admin,Finance,Veterinarian,FrontDesk,Paramedic,Groomer";
        public const string RoleAdminFinance = "Admin,Finance";
        public const string RoleAdminVet = "Admin,Veterinarian";

        public const string SignalementActions_Outpatient = "Outpatient";
        public const string SignalementActions_Inpatient = "Inpatient";
        public const string SignalementActions_Lab = "Laboratory";
        public const string SignalementActions_Xray = "Xray";
        public const string SignalementActions_Usg = "Usg";
        public const string SignalementActions_Surgery = "Surgery";
    }
}