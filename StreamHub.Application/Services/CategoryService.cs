using AutoMapper;
using StreamHub.Application.Common.Interfaces;
using StreamHub.Application.DTOs.Category;
using StreamHub.Domain.Entities;
using StreamHub.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StreamHub.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork unitOfWork, IMapper _mapper)
        {
            _unitOfWork = unitOfWork;
            this._mapper = _mapper;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.Repository<Category>().GetAllAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<CategoryDto> GetCategoryByIdAsync(Guid id)
        {
            var category = await _unitOfWork.Repository<Category>().GetByIdAsync(id);
            if (category == null) throw new NotFoundException(nameof(Category), id);
            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            var repo = _unitOfWork.Repository<Category>();
            if ((await repo.FindAsync(c => c.Name == createCategoryDto.Name)).Any())
            {
                throw new BadRequestException("Category with this name already exists.");
            }

            var category = _mapper.Map<Category>(createCategoryDto);
            await repo.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task UpdateCategoryAsync(Guid id, UpdateCategoryDto updateCategoryDto)
        {
            var repo = _unitOfWork.Repository<Category>();
            var category = await repo.GetByIdAsync(id);
            if (category == null) throw new NotFoundException(nameof(Category), id);

            if ((await repo.FindAsync(c => c.Name == updateCategoryDto.Name && c.Id != id)).Any())
            {
                throw new BadRequestException("Another category with this name already exists.");
            }

            _mapper.Map(updateCategoryDto, category);
            repo.Update(category);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(Guid id)
        {
            var repo = _unitOfWork.Repository<Category>();
            var category = await repo.GetByIdAsync(id);
            if (category == null) throw new NotFoundException(nameof(Category), id);

            repo.Remove(category);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
