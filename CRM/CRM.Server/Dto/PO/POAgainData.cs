namespace CRM.Server.Dto.PO
{
    /// <summary>
    /// Purchase order again line data
    /// 采购再来一单行数据
    /// </summary>
    public record POAgainLineData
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
    /// Purchase order again data
    /// 采购再来一单数据
    /// </summary>
    public record POAgainData
    {
        /// <summary>
        /// Supplier id
        /// 供应商编号
        /// </summary>
        public long SupplierId { get; init; }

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
        public required POAgainLineData[] Lines { get; init; }
    }
}
