namespace CleanTeeth.API.Utilities
{
    public static class HttpContextExtensions
    {
        public static void InsertPaginationInformationHeader(this HttpContext context, int totalAmountOfRecords)
        {
            context.Response.Headers.Append("total-amount-of-records", totalAmountOfRecords.ToString());
        }
    }
}
