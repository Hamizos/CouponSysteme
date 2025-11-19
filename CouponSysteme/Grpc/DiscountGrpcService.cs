using CouponSysteme.Services;
using DiscountServer;
using Grpc.Core;

namespace CouponSysteme.Grpc
{
    public class DiscountGrpcService : DiscountService.DiscountServiceBase
    {
        private readonly DiscountCodeService _discountService;

        public DiscountGrpcService(DiscountCodeService discountService)
        {
            _discountService = discountService;
        }

        public override async Task<GenerateResponse> GenerateCodes(GenerateRequest request, ServerCallContext context)
        {

            ushort count = (ushort)request.Count;
            byte length = (byte)request.Length;

            bool success = await _discountService.GenerateCodesAsync(count, length);

            return new GenerateResponse { Result = success };
        }

        public override async Task<UseCodeResponse> UseCode(UseCodeRequest request, ServerCallContext context)
        {

            byte resultCode = await _discountService.UseCodeAsync(request.Code);

            return new UseCodeResponse { Result = resultCode };
        }
    }
}
