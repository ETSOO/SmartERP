namespace CRM.Server.Dto.Order
{
    /// <summary>
    /// Order again line data
    /// 再来一单行数据
    /// </summary>
    public record OrderAgainLineData
    {
        /// <summary>
        /// Product id
        /// 产品编号
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Title
        /// 标题
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// Description
        /// 描述
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Price
        /// 价格
        /// </summary>
        public decimal? Price { get; set; }

        /// <summary>
        /// Qty
        /// 数量
        /// </summary>
        public decimal Qty { get; set; }
    }

    /// <summary>
    /// Order again data
    /// 再来一单数据
    /// </summary>
    public record OrderAgainData
    {
        /// <summary>
        /// Customer id
        /// 客户编号
        /// </summary>
        public long CustomerId { get; init; }

        /// <summary>
        /// Currency
        /// 币种
        /// </summary>
        public required string Currency { get; init; }

        /// <summary>
        /// Culture
        /// 文化
        /// </summary>
        public required string Culture { get; init; }

        /// <summary>
        /// Lines
        /// 行数据
        /// </summary>
        public required OrderAgainLineData[] Lines { get; init; }
    }
}
