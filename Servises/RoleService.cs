    using Project1.Models;

namespace Project1.Servises
{
    public class RoleService
    {
        private readonly RolesRepository _roleRepository;

        public RoleService(RolesRepository rolesRepository)
        {
            _roleRepository = rolesRepository;
        }
        public async Task<IEnumerable<RolesModel>> GetAllRoles()
        {
            return await _roleRepository.GetAllRoles();
        }
        public async Task<RolesModel> CreateRole(RolesModel role)
        {
            var roles = new RolesModel
            {
                Name = role.Name,
            };
            var createdroles=await _roleRepository.CreareRoles(roles);
            var result = new RolesModel
            {
                Name = createdroles.Name,
            };
            return result;
        }
        public async Task<RolesModel> UpdateRoles(int id, RolesModel role)
        {
            var roles = new RolesModel
            {
                Name = role.Name,
            };
            var updatedrole=await _roleRepository.UpdateRoles(id, role);
            var result = new RolesModel
            {
                Name = updatedrole.Name,
            };
            return result;
        }
        public async Task<RolesModel> GetRoleById(int id)
        {
            return await _roleRepository.GetById(id);
        }
        public async Task<bool> DeleteRole(int id)
        {
            var role = await _roleRepository.GetById(id);
            if (role == null)
                return false;
            await _roleRepository.DeleteRoles(id);
            return true;
        }
    } 
}
