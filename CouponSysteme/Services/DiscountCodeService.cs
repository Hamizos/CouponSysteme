using CouponSysteme.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace CouponSysteme.Services
{
    public class DiscountCodeService
    {
        private readonly DiscountDbContext _context;

        private const string Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        public DiscountCodeService(DiscountDbContext context)
        {
            _context = context;
        }


        public async Task<bool> GenerateCodesAsync(ushort count, byte length)
        {
            if (length < 7 || length > 8)
                return false;

            var codesToInsert = new List<DiscountCode>();
            var newCodes = new HashSet<string>();
            var totalCodesToGenerate = count;


            while (newCodes.Count < totalCodesToGenerate)
            {

                string generatedCode = GenerateRandomString(length);
                newCodes.Add(generatedCode);
            }


            var existingCodes = await _context.Codes
                .Where(c => newCodes.Contains(c.Code))
                .Select(c => c.Code)
                .ToListAsync();


            foreach (var code in newCodes)
            {
                if (!existingCodes.Contains(code))
                {
                    codesToInsert.Add(new DiscountCode { Code = code, IsUsed = false });
                }
            }

            if (codesToInsert.Count == 0)
                return true;


            await _context.Codes.AddRangeAsync(codesToInsert);
            await _context.SaveChangesAsync();

            return true;
        }


        private string GenerateRandomString(byte length)
        {
            var data = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(data);
            }
            var result = new StringBuilder(length);
            foreach (var b in data)
            {

                result.Append(Chars[b % Chars.Length]);
            }
            return result.ToString();
        }


        public async Task<byte> UseCodeAsync(string code)
        {

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {

                var discountCode = await _context.Codes
                    .SingleOrDefaultAsync(c => c.Code == code);


                if (discountCode == null)
                {
                    return 1;
                }


                if (discountCode.IsUsed)
                {
                    return 2;
                }


                discountCode.IsUsed = true;
                await _context.SaveChangesAsync();


                await transaction.CommitAsync();
                return 0;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return 3;
            }
        }
    }
}
