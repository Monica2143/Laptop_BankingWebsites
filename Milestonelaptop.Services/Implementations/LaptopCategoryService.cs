using AutoMapper;
using Milestonelaptop.Services.Interfaces;
using Milestonelaptop.Models;
using Milestonelaptop.ViewModels;
using System.Linq.Expressions;
using Milestonelaptop.Repositories.Interfaces;

namespace Milestonelaptop.Services.Implementations
{
    public class LaptopCategoryService : IGenericService<LaptopCategoryViewModel>
    {
     
            private readonly IUnitOfWork _unitOfWork;
            private readonly IMapper _mapper;

            public LaptopCategoryService(IUnitOfWork unitOfWork, IMapper mapper)
            {
                _unitOfWork = unitOfWork;
                _mapper = mapper;
            }

            public Task<IEnumerable<LaptopCategoryViewModel>> GetAll(Expression<Func<LaptopCategoryViewModel, bool>>? expression = null,
                Func<IQueryable<LaptopCategoryViewModel>, IOrderedQueryable<LaptopCategoryViewModel>>? orderBy = null, List<string>? includes = null)
            {
                throw new NotImplementedException();
            }

            public async Task<IEnumerable<LaptopCategoryViewModel>> GetAllAsync()
            {
                var modelList = await _unitOfWork.GenericRepository<LaptopCategory>().GetAllAsync();
                return _mapper.Map<List<LaptopCategoryViewModel>>(modelList);
            }

            public async Task<LaptopCategoryViewModel> GetByIdAsync(int id)
            {
                var model = await _unitOfWork.GenericRepository<LaptopCategory>().GetByIdAsync(id);
                return _mapper.Map<LaptopCategoryViewModel>(model);
            }

            public async Task<LaptopCategoryViewModel> InsertAsync(LaptopCategoryViewModel entity)
            {
                var model = _mapper.Map<LaptopCategory>(entity);
                await _unitOfWork.GenericRepository<LaptopCategory>().InsertAsync(model);
                await _unitOfWork.Save();
                return entity;
            }

            public async Task DeleteAsync(int id)
            {
                await _unitOfWork.GenericRepository<LaptopCategory>().DeleteAsync(id);
                await _unitOfWork.Save();
            }
            public async Task UpdateAsync(LaptopCategoryViewModel entity)
            {
                var model = _mapper.Map<LaptopCategory>(entity);
                await _unitOfWork.GenericRepository<LaptopCategory>().UpdateAsync(model);
                await _unitOfWork.Save();
            }
        }
}
