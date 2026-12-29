using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.ServicesInterfaces;
using DomainLayer.Interfaces;
using DomainLayer.Models;

namespace ApplicationLayer.Services
{
    public class DepartmentsService : IDepartmentsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Department> GetDepartment(int id)
        {
            return await _unitOfWork.Departments.GetById(id);
        }

        public async Task<Department> GetDepartment(string name)
        {
            return await _unitOfWork.Departments.GetByPredicate(d => d.Name == name);
        }

        public async Task<IEnumerable<Department>> GetDepartments()
        {
            return await _unitOfWork.Departments.GetAll();
        }

        public async Task<IEnumerable<Category>> GetAllDepartmentsCategories(IEnumerable<Department> departments)
        {
            var allCategories = new List<Category>();

            foreach (var department in departments)
            {
                var categoriesID = (await _unitOfWork.CategoryDepartments.GetAllByPredicate(cd => cd.DepartmentId == department.ID))
                    .Select(cd => cd.CategoryId);

                var categories = await _unitOfWork.Categories.GetAllByPredicate(c => categoriesID.Contains(c.ID));

                allCategories.AddRange(categories);
            }

            allCategories = allCategories.DistinctBy(c => c.ID).ToList();

            return allCategories.Any() ? allCategories : Enumerable.Empty<Category>();
        }

        public async Task<IEnumerable<Item>> GetDepartmentItems(Department department)
        {
            var items = new List<Item>();

            switch (department.Name)
            {
                case "Appliances":
                    var appliancesCategoriesID = (await _unitOfWork.CategoryDepartments.GetAllByPredicate(cd => cd.DepartmentId == department.ID))
                        .Select(cd => cd.CategoryId);

                    var airConditioners = await _unitOfWork.AirConditioners.GetAllByPredicate(x => appliancesCategoriesID.Contains(x.ID));

                    items.AddRange(airConditioners);

                    var cookers = await _unitOfWork.Cookers.GetAllByPredicate(x => appliancesCategoriesID.Contains(x.ID));

                    items.AddRange(cookers);

                    var fridges = await _unitOfWork.Fridges.GetAllByPredicate(x => appliancesCategoriesID.Contains(x.ID));

                    items.AddRange(fridges);

                    var washingMachines = await _unitOfWork.WashingMachines.GetAllByPredicate(x => appliancesCategoriesID.Contains(x.ID));

                    items.AddRange(washingMachines);

                    break;

                case "Electronics":
                    var electronicsCategoriesID = (await _unitOfWork.CategoryDepartments.GetAllByPredicate(cd => cd.DepartmentId == department.ID))
                        .Select(cd => cd.CategoryId);

                    var laptops = await _unitOfWork.Laptops.GetAllByPredicate(x => electronicsCategoriesID.Contains(x.ID));

                    items.AddRange(laptops);

                    var tvs = await _unitOfWork.TVs.GetAllByPredicate(x => electronicsCategoriesID.Contains(x.ID));

                    items.AddRange(tvs);

                    var headphones = await _unitOfWork.HeadPhones.GetAllByPredicate(x => electronicsCategoriesID.Contains(x.ID));

                    items.AddRange(headphones);

                    break;

                case "Mobile Phones":
                    var mobilePhonesCategoriesID = (await _unitOfWork.CategoryDepartments.GetAllByPredicate(cd => cd.DepartmentId == department.ID))
                        .Select(cd => cd.CategoryId);

                    var mobilePhones = await _unitOfWork.MobilePhones.GetAllByPredicate(x => mobilePhonesCategoriesID.Contains(x.ID));

                    items.AddRange(mobilePhones);

                    break;

                case "Video Games":
                    var videoGamesCategoriesID = (await _unitOfWork.CategoryDepartments.GetAllByPredicate(cd => cd.DepartmentId == department.ID))
                        .Select(cd => cd.CategoryId);

                    var videoGames = await _unitOfWork.VideoGames.GetAllByPredicate(x => videoGamesCategoriesID.Contains(x.ID));
                    items.AddRange(videoGames);

                    break;

                default:
                    break;
            }

            return items.Any() ? items : Enumerable.Empty<Item>();
        }

        public async Task<Result> Add(Department department)
        {
            var addedDepartment = await _unitOfWork.Departments.Add(department);

            var result = await _unitOfWork.Commit();

            return addedDepartment is not null && result > 0 ? new Result() { Success = true } :
                new Result() { Success = false, Error = "An error occured while adding." };
        }

        public async Task<Result> Update(Department department)
        {
            var updatedDepartment = _unitOfWork.Departments.Update(department);

            var result = await _unitOfWork.Commit();

            return updatedDepartment is not null && result > 0 ? new Result() { Success = true } :
               new Result() { Success = false, Error = "An error occured while updating." };
        }

        public async Task<Result> Delete(Department department)
        {
            var deletedDepartment = _unitOfWork.Departments.Delete(department);

            var result = await _unitOfWork.Commit();

            return deletedDepartment is not null && result > 0 ? new Result() { Success = true } :
               new Result() { Success = false, Error = "An error occured while deleting." };
        }
    }
}