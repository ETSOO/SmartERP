using CRM.Server.Dto.Asset;
using CRM.Server.Dto.Customer;
using CRM.Server.Dto.Dept;
using CRM.Server.Dto.FinanceAccount;
using CRM.Server.Dto.FinanceTransaction;
using CRM.Server.Dto.Group;
using CRM.Server.Dto.Order;
using CRM.Server.Dto.OrderDelivery;
using CRM.Server.Dto.OrderLine;
using CRM.Server.Dto.OrderPayment;
using CRM.Server.Dto.Person;
using CRM.Server.Dto.PersonAddress;
using CRM.Server.Dto.PersonCategory;
using CRM.Server.Dto.PersonContact;
using CRM.Server.Dto.PersonProduct;
using CRM.Server.Dto.PersonProfile;
using CRM.Server.Dto.PO;
using CRM.Server.Dto.POLine;
using CRM.Server.Dto.Product;
using CRM.Server.Dto.ProductCategory;
using CRM.Server.Dto.Promotion;
using CRM.Server.Dto.Stock;
using CRM.Server.Dto.StockSite;
using CRM.Server.Dto.Supplier;
using CRM.Server.Dto.System;
using CRM.Server.Dto.Tag;
using CRM.Server.Dto.User;
using CRM.Server.RQ;
using CRM.Server.RQ.Asset;
using CRM.Server.RQ.Customer;
using CRM.Server.RQ.Dept;
using CRM.Server.RQ.FinanceAccount;
using CRM.Server.RQ.FinanceTransaction;
using CRM.Server.RQ.Group;
using CRM.Server.RQ.Order;
using CRM.Server.RQ.OrderDelivery;
using CRM.Server.RQ.OrderLine;
using CRM.Server.RQ.OrderPayment;
using CRM.Server.RQ.Person;
using CRM.Server.RQ.PersonAddress;
using CRM.Server.RQ.PersonCategory;
using CRM.Server.RQ.PersonContact;
using CRM.Server.RQ.PersonInfo;
using CRM.Server.RQ.PersonProduct;
using CRM.Server.RQ.PersonProfile;
using CRM.Server.RQ.PO;
using CRM.Server.RQ.POLine;
using CRM.Server.RQ.Product;
using CRM.Server.RQ.ProductCategory;
using CRM.Server.RQ.Promotion;
using CRM.Server.RQ.Stock;
using CRM.Server.RQ.StockSite;
using CRM.Server.RQ.Supplier;
using CRM.Server.RQ.System;
using CRM.Server.RQ.Tag;
using CRM.Server.RQ.User;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CRM.Server
{
    /// <summary>
    /// JSON serializer context
    /// JSON 序列化器上下文
    /// </summary>
    [JsonSourceGenerationOptions(
        PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
        DictionaryKeyPolicy = JsonKnownNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    )]

    // Asset
    [JsonSerializable(typeof(AssetListData[]))]
    [JsonSerializable(typeof(AssetQueryData[]))]
    [JsonSerializable(typeof(AssetUpdateReadData))]
    [JsonSerializable(typeof(AssetViewData))]

    [JsonSerializable(typeof(AssetCreateRQ))]
    [JsonSerializable(typeof(AssetListRQ))]
    [JsonSerializable(typeof(AssetUpdateRQ))]

    // Customer
    [JsonSerializable(typeof(CustomerListData[]))]
    [JsonSerializable(typeof(CustomerQueryData[]))]
    [JsonSerializable(typeof(CustomerReadForSaleData))]
    [JsonSerializable(typeof(CustomerUpdateReadData))]

    [JsonSerializable(typeof(CustomerCreateRQ))]
    [JsonSerializable(typeof(CustomerListRQ))]
    [JsonSerializable(typeof(CustomerReadForSaleRQ))]
    [JsonSerializable(typeof(CustomerUpdateRQ))]

    // Dept
    [JsonSerializable(typeof(DeptListData[]))]
    [JsonSerializable(typeof(DeptQueryData[]))]

    [JsonSerializable(typeof(DeptCreateRQ))]
    [JsonSerializable(typeof(DeptListRQ))]
    [JsonSerializable(typeof(DeptUpdateRQ))]

    // Group
    [JsonSerializable(typeof(GroupListData[]))]
    [JsonSerializable(typeof(GroupQueryData[]))]
    [JsonSerializable(typeof(GroupViewData))]

    [JsonSerializable(typeof(GroupListRQ))]

    // Finance account
    [JsonSerializable(typeof(FinanceAccountListData[]))]
    [JsonSerializable(typeof(FinanceAccountItem[]))]
    [JsonSerializable(typeof(FinanceAccountQueryData[]))]
    [JsonSerializable(typeof(FinanceAccountViewData))]

    [JsonSerializable(typeof(FinanceAccountCreateBulkRQ))]
    [JsonSerializable(typeof(FinanceAccountCreateCashRQ))]
    [JsonSerializable(typeof(FinanceAccountCreateRQ))]
    [JsonSerializable(typeof(FinanceAccountListRQ))]
    [JsonSerializable(typeof(FinanceAccountUpdateRQ))]

    // Finance transaction
    [JsonSerializable(typeof(FinanceTransactionListData[]))]
    [JsonSerializable(typeof(FinanceTransactionQueryData[]))]
    [JsonSerializable(typeof(FinanceTransactionViewData))]
    [JsonSerializable(typeof(FinanceTransactionViewOrderData))]
    [JsonSerializable(typeof(FinanceTransactionViewPOData))]

    [JsonSerializable(typeof(FinanceTransactionAdjustRQ))]
    [JsonSerializable(typeof(FinanceTransactionCurrencyExchangeRQ))]
    [JsonSerializable(typeof(FinanceTransactionListRQ))]
    [JsonSerializable(typeof(FinanceTransactionOffsetRQ))]
    [JsonSerializable(typeof(FinanceTransactionPayOrderRQ))]
    [JsonSerializable(typeof(FinanceTransactionPayPORQ))]
    [JsonSerializable(typeof(FinanceTransactionReimburseRQ))]
    [JsonSerializable(typeof(FinanceTransactionTransferRQ))]

    // Order delivery
    [JsonSerializable(typeof(OrderDeliveryListData[]))]
    [JsonSerializable(typeof(OrderDeliveryQueryData[]))]
    [JsonSerializable(typeof(OrderDeliveryUpdateReadData))]

    [JsonSerializable(typeof(OrderDeliveryCreateRQ))]
    [JsonSerializable(typeof(OrderDeliveryListRQ))]
    [JsonSerializable(typeof(OrderDeliveryUpdateRQ))]

    // Order line
    [JsonSerializable(typeof(OrderLineListData[]))]
    [JsonSerializable(typeof(OrderLineQueryData[]))]
    [JsonSerializable(typeof(OrderLineQueryAllData[]))]
    [JsonSerializable(typeof(OrderLineQueryAssetData[]))]
    [JsonSerializable(typeof(OrderLineViewData))]
    [JsonSerializable(typeof(OrderLineUpdateReadData))]

    [JsonSerializable(typeof(OrderLineCompleteRQ))]
    [JsonSerializable(typeof(OrderLineCreateRQ))]
    [JsonSerializable(typeof(OrderLineListRQ))]
    [JsonSerializable(typeof(OrderLineQueryRQ))]
    [JsonSerializable(typeof(OrderLineStartRQ))]
    [JsonSerializable(typeof(OrderLineUpdateRQ))]

    // Order payment
    [JsonSerializable(typeof(OrderPaymentListData[]))]
    [JsonSerializable(typeof(OrderPaymentQueryData[]))]
    [JsonSerializable(typeof(OrderPaymentUpdateReadData))]

    [JsonSerializable(typeof(OrderPaymentCreateRQ))]
    [JsonSerializable(typeof(OrderPaymentListRQ))]
    [JsonSerializable(typeof(OrderPaymentUpdateRQ))]

    // Order
    [JsonSerializable(typeof(OrderAgainData))]
    [JsonSerializable(typeof(OrderDuplicateTestData[]))]
    [JsonSerializable(typeof(OrderListData[]))]
    [JsonSerializable(typeof(OrderListAllData[]))]
    [JsonSerializable(typeof(OrderQueryData[]))]
    [JsonSerializable(typeof(OrderUpdateReadData))]
    [JsonSerializable(typeof(OrderViewData))]

    [JsonSerializable(typeof(OrderCreateRQ))]
    [JsonSerializable(typeof(OrderDuplicateTestRQ))]
    [JsonSerializable(typeof(OrderListRQ))]
    [JsonSerializable(typeof(OrderQueryRQ))]
    [JsonSerializable(typeof(OrderUpdateRQ))]

    // Person
    [JsonSerializable(typeof(ChoosePersonsData))]
    [JsonSerializable(typeof(PersonDuplicateTestData[]))]
    [JsonSerializable(typeof(IEnumerable<PersonQueryData>))]
    [JsonSerializable(typeof(PersonUpdateReadData))]
    [JsonSerializable(typeof(PersonViewData))]

    [JsonSerializable(typeof(ChoosePersonsRQ))]
    [JsonSerializable(typeof(PersonDuplicateTestRQ))]
    [JsonSerializable(typeof(PersonListRQ))]
    [JsonSerializable(typeof(PersonUpdateRQ))]

    // Person address
    [JsonSerializable(typeof(AddressListData[]))]
    [JsonSerializable(typeof(AddressQueryData[]))]
    [JsonSerializable(typeof(AddressUpdateReadData))]

    [JsonSerializable(typeof(AddressCreateRQ))]
    [JsonSerializable(typeof(AddressListRQ))]
    [JsonSerializable(typeof(AddressLocationCreateRQ))]
    [JsonSerializable(typeof(AddressUpdateRQ))]

    // Person contact
    [JsonSerializable(typeof(IEnumerable<ContactQueryData>))]

    [JsonSerializable(typeof(ContactCreateRQ))]
    [JsonSerializable(typeof(ContactListRQ))]
    [JsonSerializable(typeof(ContactRelationAddRQ))]
    [JsonSerializable(typeof(ContactRelationUpdateRQ))]

    // Person category
    [JsonSerializable(typeof(PersonCategoryDuplicateTestData[]))]
    [JsonSerializable(typeof(PersonCategoryListData[]))]
    [JsonSerializable(typeof(PersonCategoryQueryData[]))]
    [JsonSerializable(typeof(PersonCategoryUpdateReadData))]

    [JsonSerializable(typeof(PersonCategoryCreateRQ))]
    [JsonSerializable(typeof(PersonCategoryDuplicateTestRQ))]
    [JsonSerializable(typeof(PersonCategoryListRQ))]
    [JsonSerializable(typeof(PersonCategoryUpdateRQ))]

    // Person info
    [JsonSerializable(typeof(PersonInfoCreateRQ))]
    [JsonSerializable(typeof(PersonInfoQueryRQ))]
    [JsonSerializable(typeof(PersonInfoUpdateRQ))]

    // Person product
    [JsonSerializable(typeof(PersonProductQueryData[]))]
    [JsonSerializable(typeof(PersonProductUpdateReadData))]

    [JsonSerializable(typeof(PersonProductCreateRQ))]
    [JsonSerializable(typeof(PersonProductQueryRQ))]
    [JsonSerializable(typeof(PersonProductUpdateRQ))]

    // Person profile
    [JsonSerializable(typeof(PersonProfileInnerViewData))]
    [JsonSerializable(typeof(PersonProfileListData[]))]
    [JsonSerializable(typeof(PersonProfileQueryData[]))]
    [JsonSerializable(typeof(PersonProfileViewData))]

    [JsonSerializable(typeof(PersonProfileAttachmentUpdateRQ))]
    [JsonSerializable(typeof(PersonProfileCreateRQ))]
    [JsonSerializable(typeof(PersonProfileLinkCreateRQ))]
    [JsonSerializable(typeof(PersonProfileLinkUpdateRQ))]
    [JsonSerializable(typeof(PersonProfileListRQ))]
    [JsonSerializable(typeof(PersonProfileQueryRQ))]
    [JsonSerializable(typeof(PersonProfileUpdateRQ))]
    [JsonSerializable(typeof(PersonTaskCreateRQ))]

    // PO
    [JsonSerializable(typeof(POAgainData))]
    [JsonSerializable(typeof(POListData[]))]
    [JsonSerializable(typeof(POQueryData[]))]
    [JsonSerializable(typeof(POUpdateReadData))]
    [JsonSerializable(typeof(POViewData))]

    [JsonSerializable(typeof(POCreateRQ))]
    [JsonSerializable(typeof(POListRQ))]
    [JsonSerializable(typeof(POQueryRQ))]
    [JsonSerializable(typeof(POUpdateRQ))]

    // PO line
    [JsonSerializable(typeof(POLineListData[]))]
    [JsonSerializable(typeof(POLineQueryAllData[]))]
    [JsonSerializable(typeof(POLineQueryData[]))]
    [JsonSerializable(typeof(POLineViewData))]
    [JsonSerializable(typeof(POLineUpdateReadData))]

    [JsonSerializable(typeof(POLineCompleteRQ))]
    [JsonSerializable(typeof(POLineCreateRQ))]
    [JsonSerializable(typeof(POLineListRQ))]
    [JsonSerializable(typeof(POLineStartRQ))]
    [JsonSerializable(typeof(POLineUpdateRQ))]

    // Product
    [JsonSerializable(typeof(ProductDuplicateTestData[]))]
    [JsonSerializable(typeof(ProductListData[]))]
    [JsonSerializable(typeof(ProductQueryData[]))]
    [JsonSerializable(typeof(ProductReadCustomData))]
    [JsonSerializable(typeof(ProductUnitItem[]))]
    [JsonSerializable(typeof(ProductUpdateReadData))]
    [JsonSerializable(typeof(ProductViewData))]
    [JsonSerializable(typeof(QueryForPurchaseData[]))]
    [JsonSerializable(typeof(QueryForSaleData[]))]

    [JsonSerializable(typeof(ProductCreateRQ))]
    [JsonSerializable(typeof(ProductDuplicateTestRQ))]
    [JsonSerializable(typeof(ProductEditBomsRQ))]
    [JsonSerializable(typeof(ProductListRQ))]
    [JsonSerializable(typeof(ProductUnitUpdateRQ))]
    [JsonSerializable(typeof(ProductUpdateLogoRQ))]
    [JsonSerializable(typeof(ProductUpdateRQ))]
    [JsonSerializable(typeof(QueryForPurchaseRQ))]
    [JsonSerializable(typeof(QueryForSaleRQ))]

    // Product category
    [JsonSerializable(typeof(ProductCategoryDuplicateTestData[]))]
    [JsonSerializable(typeof(ProductCategoryListData[]))]
    [JsonSerializable(typeof(ProductCategoryQueryData[]))]
    [JsonSerializable(typeof(ProductCategoryUpdateReadData))]
    [JsonSerializable(typeof(ProductCategoryCreateRQ))]
    [JsonSerializable(typeof(ProductCategoryDuplicateTestRQ))]
    [JsonSerializable(typeof(ProductCategoryListRQ))]
    [JsonSerializable(typeof(ProductCategoryUpdateRQ))]

    // Promotion
    [JsonSerializable(typeof(PromotionListData[]))]
    [JsonSerializable(typeof(PromotionQueryData[]))]
    [JsonSerializable(typeof(PromotionUpdateReadData))]

    [JsonSerializable(typeof(PromotionCreateRQ))]
    [JsonSerializable(typeof(PromotionListRQ))]
    [JsonSerializable(typeof(PromotionUpdateRQ))]

    // Stock
    [JsonSerializable(typeof(StockListData[]))]
    [JsonSerializable(typeof(StockLineViewData))]
    [JsonSerializable(typeof(StockQueryData[]))]
    [JsonSerializable(typeof(StockQueryLineData[]))]
    [JsonSerializable(typeof(StockQueryOrderLineData[]))]
    [JsonSerializable(typeof(StockQueryProductLineData[]))]
    [JsonSerializable(typeof(StockQueryProductData[]))]
    [JsonSerializable(typeof(StockViewData))]

    [JsonSerializable(typeof(StockAssembleRQ))]
    [JsonSerializable(typeof(CheckStockRQ))]
    [JsonSerializable(typeof(StockCreateLineRQ))]
    [JsonSerializable(typeof(StockListRQ))]
    [JsonSerializable(typeof(StockLoseRQ))]
    [JsonSerializable(typeof(StockInitRQ))]
    [JsonSerializable(typeof(StockOrderOutRQ))]
    [JsonSerializable(typeof(StockPOInRQ))]
    [JsonSerializable(typeof(StockQueryLineRQ))]
    [JsonSerializable(typeof(StockQueryOrderLineRQ))]
    [JsonSerializable(typeof(StockQueryProductLineRQ))]
    [JsonSerializable(typeof(StockQueryProductRQ))]
    [JsonSerializable(typeof(StockReceiveRQ))]
    [JsonSerializable(typeof(StockTakeRQ))]
    [JsonSerializable(typeof(StockTransferRQ))]
    [JsonSerializable(typeof(StockUpdateRQ))]
    [JsonSerializable(typeof(StockUpdateLineRQ))]

    // Stock site
    [JsonSerializable(typeof(StockSiteQueryData[]))]
    [JsonSerializable(typeof(StockSiteViewProductData[]))]

    [JsonSerializable(typeof(StockSiteQueryRQ))]

    // Supplier
    [JsonSerializable(typeof(SupplierListData[]))]
    [JsonSerializable(typeof(SupplierQueryData[]))]
    [JsonSerializable(typeof(SupplierReadForPurchaseData))]
    [JsonSerializable(typeof(SupplierUpdateReadData))]

    [JsonSerializable(typeof(SupplierCreateRQ))]
    [JsonSerializable(typeof(SupplierListRQ))]
    [JsonSerializable(typeof(SupplierReadForPurchaseRQ))]
    [JsonSerializable(typeof(SupplierUpdateRQ))]

    // System
    [JsonSerializable(typeof(CustomCultureItem))]
    [JsonSerializable(typeof(PermissionItem[]))]
    [JsonSerializable(typeof(SystemSettings))]

    [JsonSerializable(typeof(ReadCultureRQ))]
    [JsonSerializable(typeof(UpdateCultureRQ))]
    [JsonSerializable(typeof(UpdateSettingsRQ))]

    // Tag
    [JsonSerializable(typeof(TagQueryData[]))]

    [JsonSerializable(typeof(TagListRQ))]
    [JsonSerializable(typeof(TagQueryRQ))]

    // User
    [JsonSerializable(typeof(UserListData[]))]
    [JsonSerializable(typeof(UserQueryData[]))]
    [JsonSerializable(typeof(UserUpdateReadData))]

    [JsonSerializable(typeof(UserListRQ))]
    [JsonSerializable(typeof(UserUpdateRQ))]

    [JsonSerializable(typeof(DocumentActionRQ))]

    // Results.ValidationProblem
    [JsonSerializable(typeof(HttpValidationProblemDetails))]
    [JsonSerializable(typeof(IFormFile))]
    [JsonSerializable(typeof(ProblemDetails))]
    [JsonSerializable(typeof(JsonDocument[]))]

    [JsonSerializable(typeof(Dictionary<int, short>))]

    [JsonSerializable(typeof(com.etsoo.Utils.Actions.ActionResult))]

    public partial class MyJsonSerializerContext : JsonSerializerContext
    {
    }
}
