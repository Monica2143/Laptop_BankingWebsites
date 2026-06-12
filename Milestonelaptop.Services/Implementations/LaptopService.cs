using AutoMapper;
using Milestonelaptop.Services.Interfaces;
using Milestonelaptop.Models;
using Milestonelaptop.ViewModels;
using System.Linq.Expressions;
using Milestonelaptop.Repositories.Interfaces;

namespace Milestonelaptop.Services.Implementations
{
    public class LaptopService : IGenericService<LaptopViewModel>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public LaptopService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public Task<IEnumerable<LaptopViewModel>> GetAll(Expression<Func<LaptopViewModel, bool>>? expression = null,
            Func<IQueryable<LaptopViewModel>, IOrderedQueryable<LaptopViewModel>>? orderBy = null, List<string>? includes = null)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<LaptopViewModel>> GetAllAsync()
        {
            var modelList = await _unitOfWork.GenericRepository<Laptop>().GetAllAsync();
            return _mapper.Map<List<LaptopViewModel>>(modelList);
        }

        public async Task<LaptopViewModel> GetByIdAsync(int id)
        {
            var model = await _unitOfWork.GenericRepository<Laptop>().GetByIdAsync(id);
            return _mapper.Map<LaptopViewModel>(model);
        }

        public async Task<LaptopViewModel> InsertAsync(LaptopViewModel entity)
        {
            var model = _mapper.Map<Laptop>(entity);
            await _unitOfWork.GenericRepository<Laptop>().InsertAsync(model);
            await _unitOfWork.Save();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.GenericRepository<Laptop>().DeleteAsync(id);
            await _unitOfWork.Save();
        }
        public async Task UpdateAsync(LaptopViewModel entity)
        {
            var model = _mapper.Map<Laptop>(entity);
            await _unitOfWork.GenericRepository<Laptop>().UpdateAsync(model);
            await _unitOfWork.Save();
        }
    }
}
