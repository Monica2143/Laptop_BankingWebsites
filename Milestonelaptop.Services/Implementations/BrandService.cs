using AutoMapper;
using Milestonelaptop.Models;
using Milestonelaptop.Repositories.Interfaces;
using Milestonelaptop.Services.Interfaces;
using Milestonelaptop.ViewModels;
using System.Linq.Expressions;
namespace Milestonelaptop.Services.Implementations
{
           public class BrandService : IGenericService<BrandViewModel>
             {
            private readonly IUnitOfWork _unitOfWork;
            private readonly IMapper _mapper;

            public BrandService(IUnitOfWork unitOfWork, IMapper mapper)
            {
                _unitOfWork = unitOfWork;
                _mapper = mapper;
            }

            public Task<IEnumerable<BrandViewModel>> GetAll(Expression<Func<BrandViewModel, bool>>? expression = null,
            Func<IQueryable<BrandViewModel>, IOrderedQueryable<BrandViewModel>>? orderBy = null, List<string>? includes = null)
            {
                throw new NotImplementedException();
            }

            public async Task<IEnumerable<BrandViewModel>> GetAllAsync()
            {
                var modelList = await _unitOfWork.GenericRepository<Brand>().GetAllAsync();
                return _mapper.Map<List<BrandViewModel>>(modelList);
            }

        public async Task<BrandViewModel> GetByIdAsync(int id)
        {
            var model = await _unitOfWork.GenericRepository<Brand>().GetByIdAsync(id);
            return _mapper.Map<BrandViewModel>(model);
        }

        public async Task<BrandViewModel> InsertAsync(BrandViewModel entity)
        {
            var model = _mapper.Map<Brand>(entity);
            await _unitOfWork.GenericRepository<Brand>().InsertAsync(model);
            await _unitOfWork.Save();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.GenericRepository<Brand>().DeleteAsync(id);
            await _unitOfWork.Save();
           
        }

        public async Task UpdateAsync(BrandViewModel entity)
        {
            var model = _mapper.Map<Brand>(entity);
            await _unitOfWork.GenericRepository<Brand>().UpdateAsync(model);
            await _unitOfWork.Save();
        }

    }
}
