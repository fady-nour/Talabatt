using AutoMapper;
using Domain.Contracts;
using Domain.Entities.ProductModule;
using Domain.Exceptions;
using Services.Abstraction.Contract;
using Services.Specifcations;
using Shared;
using Shared.Dtos;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementation
{
    public class ProductServices(IUnitOfWork _unitofwork,IMapper _mapper ) : IProductServices
    {
        public async Task<IEnumerable<BrandResultDto>> GetAllBrandAsync()
        {
            var brandResult=await _unitofwork.GetRepository<ProductBrand,int>().GetAllAsync();
            var brandDtoResult = _mapper.Map<IEnumerable<BrandResultDto>>(brandResult);
            return brandDtoResult;
            
        }

        public async Task<PaginatedResult<ProductResultDto>> GetAllProductAsync(ProductParameters parameters)
        {
            var spec=new ProductWithBrandAndTypeSpecifications(parameters);
            var productResult=await _unitofwork.GetRepository<Product,int>().GetAllAsync(spec);
            var productDtoResult = _mapper.Map<IEnumerable<ProductResultDto>>(productResult);
            var PageSize = productResult.Count();
            var countSpecification =new ProductCountSpecifications(parameters);
            var TotalCount = await _unitofwork.GetRepository<Product, int>().CountAsync(countSpecification);
            return new PaginatedResult<ProductResultDto>(parameters.PageIndex,PageSize,TotalCount, productDtoResult);
        }

        public async Task<IEnumerable<TypeResultDto>> GetAlltypeAsync()
        {
            var TypeResult = await _unitofwork.GetRepository<ProductType, int>().GetAllAsync();
            var TypeDtoResult = _mapper.Map<IEnumerable<TypeResultDto>>(TypeResult);
            return TypeDtoResult;
        }

        public async Task<ProductResultDto> GetByIdProductAsync(int id)
        {
            var spec = new ProductWithBrandAndTypeSpecifications(id);
            var productResult = await _unitofwork.GetRepository<Product, int>().GetByIdAsync(spec);
            //var productDtoResult = _mapper.Map<ProductResultDto>(productResult);
            //return productDtoResult;
            return productResult is  null?throw new ProductNotFoundException(id) : _mapper.Map<ProductResultDto>(productResult);
        }
    }
}
