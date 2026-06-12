using AutoMapper;
using Milestonelaptop.Models;
using Milestonelaptop.ViewModels;
using System.Linq.Expressions;
using Milestonelaptop.Services.Interfaces;
using Milestonelaptop.Repositories.Interfaces;

namespace Milestonelaptop.Services.Implementations
{
    public class LaptopBrandService : IGenericService<LaptopBrandViewModel>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public LaptopBrandService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public Task<IEnumerable<LaptopBrandViewModel>> GetAll(Expression<Func<LaptopBrandViewModel, bool>>? expression = null,
            Func<IQueryable<LaptopBrandViewModel>, IOrderedQueryable<LaptopBrandViewModel>>? orderBy = null, List<string>? includes = null)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<LaptopBrandViewModel>> GetAllAsync()
        {
            var modelList = await _unitOfWork.GenericRepository<LaptopBrand>().GetAllAsync();
            return _mapper.Map<List<LaptopBrandViewModel>>(modelList);
        }

        public async Task<LaptopBrandViewModel> GetByIdAsync(int id)
        {
            var model = await _unitOfWork.GenericRepository<LaptopBrand>().GetByIdAsync(id);
            return _mapper.Map<LaptopBrandViewModel>(model);
        }

        public async Task<LaptopBrandViewModel> InsertAsync(LaptopBrandViewModel entity)
        {
            var model = _mapper.Map<LaptopBrand>(entity);
            await _unitOfWork.GenericRepository<LaptopBrand>().InsertAsync(model);
            await _unitOfWork.Save();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.GenericRepository<LaptopBrand>().DeleteAsync(id);
            await _unitOfWork.Save();
        }
        public async Task UpdateAsync(LaptopBrandViewModel entity)
        {
            var model = _mapper.Map<LaptopBrand>(entity);
            await _unitOfWork.GenericRepository<LaptopBrand>().UpdateAsync(model);
            await _unitOfWork.Save();
        }
    }
}
