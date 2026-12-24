using com.dakshata.constants.trading;
using com.dakshata.data.model.autotrader.service;
using com.dakshata.data.model.common;
using com.dakshata.trading.model.platform;
using System;
using System.Collections.Generic;

namespace com.dakshata.autotrader.api
{

    /// <summary>
    /// AutoTrader API instance.
    /// 
    /// @author Stocks Developer
    /// 
    /// </summary>
    public interface IAutoTrader
    {

        /// <summary>
        /// Provides live pseudo accounts available under your user.
        /// </summary>
        /// <returns> live pseudo accounts </returns>
        IOperationResponse<ISet<String>> FetchLivePseudoAccounts();

        /// <summary>
        /// Provides every trading account under your user, with its broker, platform, nickname and
        /// licence details. Never returns credentials or any other sensitive field.
        /// </summary>
        /// <returns> the trading accounts under your user </returns>
        IOperationResponse<ISet<TradingAccountPublic>> FetchAllTradingAccounts();

        /// <summary>
        /// Adds a new broker trading account. The keys your account needs depend on the broker and
        /// platform - see the Create or Update Trading Account api docs.
        /// </summary>
        /// <param name="account"> the account fields, as documented for your broker </param>
        /// <returns> the id of the trading account that was created </returns>
        IOperationResponse<long?> CreateTradingAccount(IDictionary<string, string> account);

        /// <summary>
        /// Updates an existing broker trading account. Takes the same fields as
        /// CreateTradingAccount.
        /// </summary>
        /// <param name="account"> the account fields, as documented for your broker </param>
        /// <returns> the id of the trading account that was updated </returns>
        IOperationResponse<long?> UpdateTradingAccount(IDictionary<string, string> account);

        /// <summary>
        /// Checks whether a set of broker credentials is valid, without saving an account.
        /// </summary>
        /// <param name="account"> the account fields, as documented for your broker </param>
        /// <returns> true when the credentials are valid </returns>
        IOperationResponse<bool?> ValidateCredentials(IDictionary<string, string> account);

        /// <summary>
        /// Checks whether an account you have already saved can still log in to the broker. Useful
        /// every morning before the market opens, to find expired credentials early.
        /// </summary>
        /// <param name="tradingAccountId"> the trading account id </param>
        /// <returns> true when the account can log in </returns>
        IOperationResponse<bool?> ValidateAccount(long tradingAccountId);

        /// <summary>
        /// Checks every trading account under your user in one call, reporting each separately.
        /// </summary>
        /// <returns> one result per trading account </returns>
        IOperationResponse<IList<AccountValidationPublic>> ValidateAllAccounts();

        /// <summary>
        /// Places a regular order. For more information, please see <a href=
        /// "https://stocksdeveloper.in/documentation/api/place-regular-order/">api
        /// docs</a>.
        /// </summary>
        /// <param name="pseudoAccount"> pseudo account </param>
        /// <param name="exchange">      exchange </param>
        /// <param name="symbol">        symbol </param>
        /// <param name="tradeType">     trade type </param>
        /// <param name="orderType">     order type </param>
        /// <param name="productType">   product type </param>
        /// <param name="quantity">      quantity </param>
        /// <param name="price">         price </param>
        /// <param name="triggerPrice">  trigger price </param>
        /// <returns> the order id given by your stock broker </returns>
        IOperationResponse<String> PlaceRegularOrder(string pseudoAccount, string exchange, string symbol, 
            TradeType tradeType, OrderType orderType, ProductType productType, int quantity, 
            float price, float triggerPrice);

        /// <summary>
        /// Places a bracket order. For more information, please see <a href=
        /// "https://stocksdeveloper.in/documentation/api/place-bracket-order/">api
        /// docs</a>.
        /// </summary>
        /// <param name="pseudoAccount">    pseudo account </param>
        /// <param name="exchange">         exchange </param>
        /// <param name="symbol">           symbol </param>
        /// <param name="tradeType">        trade type </param>
        /// <param name="orderType">        order type </param>
        /// <param name="quantity">         quantity </param>
        /// <param name="price">            price </param>
        /// <param name="triggerPrice">     trigger price </param>
        /// <param name="target">           target </param>
        /// <param name="stoploss">         stoploss </param>
        /// <param name="trailingStoploss"> trailing stoploss </param>
        /// <returns> the order id given by your stock broker </returns>
        IOperationResponse<String> PlaceBracketOrder(string pseudoAccount, string exchange, string symbol, 
            TradeType tradeType, OrderType orderType, int quantity, float price, float triggerPrice, 
            float target, float stoploss, float trailingStoploss);

        /// <summary>
        /// Places a cover order. For more information, please see <a href=
        /// "https://stocksdeveloper.in/documentation/api/place-cover-order/">api
        /// docs</a>.
        /// </summary>
        /// <param name="pseudoAccount"> pseudo account </param>
        /// <param name="exchange">      exchange </param>
        /// <param name="symbol">        symbol </param>
        /// <param name="tradeType">     trade type </param>
        /// <param name="orderType">     order type </param>
        /// <param name="quantity">      quantity </param>
        /// <param name="price">         price </param>
        /// <param name="triggerPrice">  trigger price </param>
        /// <returns> the order id given by your stock broker </returns>
        IOperationResponse<String> PlaceCoverOrder(string pseudoAccount, string exchange, string symbol,
            TradeType tradeType, OrderType orderType, int quantity, float price, float triggerPrice);

        /// <summary>
        /// Places an AutoTrader bracket order — our own bracket order, which works with every
        /// broker we support, including brokers that do not offer bracket orders of their own.
        /// For more information, please see <a href=
        /// "https://stocksdeveloper.in/documentation/api/place-autotrader-bracket-order/">api
        /// docs</a>.
        /// <para>
        /// The entry goes to your broker as an ordinary intraday order and we watch the levels
        /// for you. target, stoploss and trailingStoploss are distances in rupees away from your
        /// entry price, the same as they are for PlaceBracketOrder. The trailingStoploss is the
        /// step the stop moves in, so it needs a stoploss alongside it.
        /// </para>
        /// </summary>
        /// <param name="pseudoAccount">    pseudo account </param>
        /// <param name="exchange">         exchange </param>
        /// <param name="symbol">           symbol </param>
        /// <param name="tradeType">        trade type </param>
        /// <param name="orderType">        order type </param>
        /// <param name="quantity">         quantity </param>
        /// <param name="price">            price </param>
        /// <param name="triggerPrice">     trigger price (entry trigger; pass zero otherwise) </param>
        /// <param name="target">           target, in rupees away from your entry price </param>
        /// <param name="stoploss">         stoploss, in rupees away from your entry price </param>
        /// <param name="trailingStoploss"> trailing stoploss step, in rupees </param>
        /// <returns> the order id given by your stock broker </returns>
        IOperationResponse<String> PlaceAutoTraderBracketOrder(string pseudoAccount, string exchange, string symbol,
            TradeType tradeType, OrderType orderType, int quantity, float price, float triggerPrice,
            float target, float stoploss, float trailingStoploss);

        /// <summary>
        /// Places an AutoTrader cover order — a stoploss without a target, which works with every
        /// broker we support. For more information, please see <a href=
        /// "https://stocksdeveloper.in/documentation/api/place-autotrader-cover-order/">api
        /// docs</a>.
        /// <para>
        /// Note the difference from PlaceCoverOrder: a broker cover order carries its stop as an
        /// absolute price in triggerPrice, whereas an AutoTrader cover order carries it as a
        /// distance in rupees away from your entry price in stoploss. There is no trigger price.
        /// </para>
        /// </summary>
        /// <param name="pseudoAccount">    pseudo account </param>
        /// <param name="exchange">         exchange </param>
        /// <param name="symbol">           symbol </param>
        /// <param name="tradeType">        trade type </param>
        /// <param name="orderType">        order type </param>
        /// <param name="quantity">         quantity </param>
        /// <param name="price">            price </param>
        /// <param name="stoploss">         stoploss, in rupees away from your entry price </param>
        /// <param name="trailingStoploss"> trailing stoploss step, in rupees </param>
        /// <returns> the order id given by your stock broker </returns>
        IOperationResponse<String> PlaceAutoTraderCoverOrder(string pseudoAccount, string exchange, string symbol,
            TradeType tradeType, OrderType orderType, int quantity, float price, float stoploss,
            float trailingStoploss);

        /// <summary>
        /// Places an advanced order. For more information, please see <a href=
        /// "https://stocksdeveloper.in/documentation/api/place-advanced-order/">api
        /// docs</a>.
        /// </summary>
        /// <param name="variety"> variety </param>
        /// <param name="pseudoAccount"> pseudo account </param>
        /// <param name="exchange">      exchange </param>
        /// <param name="symbol">        symbol </param>
        /// <param name="tradeType">     trade type </param>
        /// <param name="orderType">     order type </param>
        /// <param name="productType">   product type </param>
        /// <param name="quantity">      quantity </param>
        /// <param name="price">         price </param>
        /// <param name="triggerPrice">  trigger price </param>
        /// <param name="target"> target (Bracket order) </param>
        /// <param name="stoploss"> stoploss (Bracket order) </param>
        /// <param name="trailingStoploss"> trailingStoploss (Bracket order) </param>
        /// <param name="disclosedQuantity"> disclosedQuantity </param>
        /// <param name="validity"> validity </param>
        /// <param name="amo"> amo (indicates an After Market Order) </param>
        /// <param name="strategyId"> strategyId (kept for future use) </param>
        /// <param name="comments"> comments (optional) </param>
        /// <param name="publisherId"> publisherId (optional) </param>
        /// <returns> the order id given by your stock broker </returns>
        IOperationResponse<String> PlaceAdvancedOrder(Variety variety, string pseudoAccount, string exchange, 
            string symbol, TradeType tradeType, OrderType orderType, ProductType productType, int quantity, 
            float price, float triggerPrice, float target, float stoploss, float trailingStoploss, 
            int disclosedQuantity, Validity validity, bool amo, string strategyId, string comments, string publisherId);

        /// <summary>
        /// Modifies the order as per the parameters passed.
        /// </summary>
        /// <param name="pseudoAccount"> pseudo account </param>
        /// <param name="platformId">    platform id (id given to order by trading platform) </param>
        /// <param name="orderType">     order type (pass null if you do not want to modify order
        ///                      type) </param>
        /// <param name="quantity">      quantity (pass null or zero if you do not want to modify
        ///                      quantity) </param>
        /// <param name="price">         price (pass null or zero if you do not want to modify price) </param>
        /// <param name="triggerPrice">  trigger price (pass null or zero if you do not want to modify
        ///                      trigger price) </param>
        /// <returns> <code>true</code> on success, <code>false</code> otherwise </returns>
        IOperationResponse<bool?> ModifyOrderByPlatformId(string pseudoAccount, string platformId, OrderType? orderType, int? quantity, float? price, float? triggerPrice);

        /// <summary>
        /// Cancels all open orders for the given account. For more information, please
        /// see
        /// <a href="https://stocksdeveloper.in/documentation/api/cancel-all-orders/">api
        /// docs</a>.
        /// </summary>
        /// <param name="pseudoAccount"> pseudo account </param>
        /// <returns> <code>true</code> on success, <code>false</code> otherwise </returns>
        IOperationResponse<bool?> CancelAllOrders(string pseudoAccount);

        /// <summary>
        /// Cancels an order. For more information, please see
        /// <a href="https://stocksdeveloper.in/documentation/api/cancel-order/">api
        /// docs</a>.
        /// </summary>
        /// <param name="pseudoAccount"> pseudo account </param>
        /// <param name="platformId">    platform id (id given to order by trading platform) </param>
        /// <returns> <code>true</code> on success, <code>false</code> otherwise </returns>
        IOperationResponse<bool?> CancelOrderByPlatformId(string pseudoAccount, string platformId);

        /// <summary>
        /// Used for exiting an open Bracket order or Cover order position. Cancels the
        /// child orders for the given parent order. For more information, please see
        /// <a href=
        /// "https://stocksdeveloper.in/documentation/api/cancel-child-orders/">api
        /// docs</a>.
        /// </summary>
        /// <param name="pseudoAccount"> pseudo account </param>
        /// <param name="platformId">    platform id (id given to order by trading platform) </param>
        /// <returns> <code>true</code> on success, <code>false</code> otherwise </returns>
        IOperationResponse<bool?> CancelChildOrdersByPlatformId(string pseudoAccount, string platformId);

        /// <summary>
        /// Submits a square-off position request.
        /// </summary>
        /// <param name="pseudoAccount"> pseudo account </param>
        /// <param name="category">      position category </param>
        /// <param name="type">          position type </param>
        /// <param name="exchange">      position exchange (broker independent exchange) </param>
        /// <param name="symbol">        position symbol (broker independent symbol) </param>
        /// <returns> true on successful acceptance of square-off request, false otherwise </returns>
        IOperationResponse<bool?> SquareOffPosition(string pseudoAccount, PositionCategory category, PositionType type, string exchange, string symbol);

        /// <summary>
        /// Submits a square-off position request that can close part of the position.
        /// The share is worked out from the position's own size and rounded down to whole lots
        /// (whole shares for most stocks); a share that comes to less than one lot is refused
        /// and nothing is sent. Not available for bracket (BO) or cover (CO) order positions.
        /// </summary>
        /// <param name="pseudoAccount">    pseudo account </param>
        /// <param name="category">         position category </param>
        /// <param name="type">             position type </param>
        /// <param name="exchange">         position exchange (broker independent exchange) </param>
        /// <param name="symbol">           position symbol (broker independent symbol) </param>
        /// <param name="cancelOpenOrders"> cancel any open orders for this position first </param>
        /// <param name="exitPercent">      share of the position to close, a whole number from 1 to 100; null or 100 closes all of it </param>
        /// <returns> true on successful acceptance of square-off request, false otherwise </returns>
        IOperationResponse<bool?> SquareOffPosition(string pseudoAccount, PositionCategory category, PositionType type, string exchange, string symbol, bool cancelOpenOrders, int? exitPercent);

        /// <summary>
        /// Submits a square-off portfolio request.
        /// </summary>
        /// <param name="pseudoAccount"> pseudo account </param>
        /// <param name="category">      position category (DAY or NET portfolio to consider) </param>
        /// <returns> true on successful acceptance of square-off request, false otherwise </returns>
        IOperationResponse<bool?> SquareOffPortfolio(string pseudoAccount, PositionCategory category);

        /// <summary>
        /// Read trading platform orders from the trading account mapped to the given
        /// pseudo account.
        /// </summary>
        /// <param name="pseudoAccount"> pseudo account id </param>
        /// <returns> orders trading platform orders </returns>
        IOperationResponse<ISet<PlatformOrder>> ReadPlatformOrders(string pseudoAccount);

        /// <summary>
        /// Read trading platform positions from the trading account mapped to the given
        /// pseudo account.
        /// </summary>
        /// <param name="pseudoAccount"> pseudo account id </param>
        /// <returns> positions trading platform positions </returns>
        IOperationResponse<ISet<PlatformPosition>> ReadPlatformPositions(string pseudoAccount);

        /// <summary>
        /// Read trading platform holdings from the trading account mapped to the given
        /// pseudo account.
        /// </summary>
        /// <param name="pseudoAccount"> pseudo account id </param>
        /// <returns> holdings trading platform holdings </returns>
        IOperationResponse<ISet<PlatformHolding>> ReadPlatformHoldings(string pseudoAccount);

        /// <summary>
        /// Read trading platform margins from the trading account mapped to the given
        /// pseudo account.
        /// </summary>
        /// <param name="pseudoAccount"> pseudo account id </param>
        /// <returns> margins trading platform margins </returns>
        IOperationResponse<ISet<PlatformMargin>> ReadPlatformMargins(string pseudoAccount);

        /// <summary>
        /// Graceful shutdown. Call when your application is about to exit.
        /// </summary>
        void Shutdown();

    }
}
