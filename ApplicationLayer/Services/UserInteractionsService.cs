using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.ServicesInterfaces;
using DomainLayer.Interfaces;
using DomainLayer.Models;

namespace ApplicationLayer.Services
{
    public class UserInteractionsService : IUserInteractionsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServicesInstanceProvider _servicesInstanceProvider;

        public UserInteractionsService(IUnitOfWork unitOfWork, IServicesInstanceProvider servicesInstanceProvider)
        {
            _unitOfWork = unitOfWork;
            _servicesInstanceProvider = servicesInstanceProvider;
        }

        public async Task<Result> AddComment(Comment comment)
        {
            var addedCOmment = await _unitOfWork.Comments.Add(comment);

            var result = await _unitOfWork.Commit();

            return addedCOmment is not null && result > 0 ? new Result() { Success = true } :
                new Result() { Success = false, Error = "An Error occured while making comment." };
        }

        public async Task<Result> AddRate(Rate rate)
        {
            var newRate = await _unitOfWork.Rates.GetByPredicate(r => r.UserId == rate.UserId && r.ItemId == rate.ItemId && r.ItemType == rate.ItemType);

            if (newRate != null)
                _unitOfWork.Rates.Delete(newRate);

            var addedRate = await _unitOfWork.Rates.Add(rate);

            var commitResult = await _unitOfWork.Commit();

            var result = await _servicesInstanceProvider.GetItemsServiceInstance().SetRate(rate);

            return addedRate != null && commitResult > 0 && result ? new Result() { Success = true } :
                new Result() { Success = false, Error = "An error occured while setting rate." };
        }
    }
}
