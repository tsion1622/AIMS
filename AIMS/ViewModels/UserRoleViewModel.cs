namespace AIMS.ViewModels
{
    public class UserRoleViewModel
    {
        public int Id { set; get; }
       
        public int RoleId { set; get; }

        public string RoleName { set; get; }

        public int UserId { set; get; }

        public bool IsSuperAdministrator { set; get; }
    }
}
