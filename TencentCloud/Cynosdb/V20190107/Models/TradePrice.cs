/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class TradePrice : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>预付费模式下资源总价，不包含优惠，单位:分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalPrice")]
        public long? TotalPrice{ get; set; }

        /// <summary>
        /// <p>总的折扣，100表示100%不打折</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Discount")]
        public float? Discount{ get; set; }

        /// <summary>
        /// <p>预付费模式下的优惠后总价, 单位: 分,例如用户享有折扣 =TotalPrice × Discount</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalPriceDiscount")]
        public long? TotalPriceDiscount{ get; set; }

        /// <summary>
        /// <p>后付费模式下的单位资源价格，不包含优惠，单位:分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnitPrice")]
        public long? UnitPrice{ get; set; }

        /// <summary>
        /// <p>优惠后，后付费模式下的单位资源价格, 单位: 分,例如用户享有折扣=UnitPrice × Discount</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnitPriceDiscount")]
        public long? UnitPriceDiscount{ get; set; }

        /// <summary>
        /// <p>计费价格单位</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeUnit")]
        public string ChargeUnit{ get; set; }

        /// <summary>
        /// <p>高精度下不包含优惠价格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnitPriceHighPrecision")]
        public string UnitPriceHighPrecision{ get; set; }

        /// <summary>
        /// <p>高精度下优惠后价格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnitPriceDiscountHighPrecision")]
        public string UnitPriceDiscountHighPrecision{ get; set; }

        /// <summary>
        /// <p>货币单位</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AmountUnit")]
        public string AmountUnit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalPrice", this.TotalPrice);
            this.SetParamSimple(map, prefix + "Discount", this.Discount);
            this.SetParamSimple(map, prefix + "TotalPriceDiscount", this.TotalPriceDiscount);
            this.SetParamSimple(map, prefix + "UnitPrice", this.UnitPrice);
            this.SetParamSimple(map, prefix + "UnitPriceDiscount", this.UnitPriceDiscount);
            this.SetParamSimple(map, prefix + "ChargeUnit", this.ChargeUnit);
            this.SetParamSimple(map, prefix + "UnitPriceHighPrecision", this.UnitPriceHighPrecision);
            this.SetParamSimple(map, prefix + "UnitPriceDiscountHighPrecision", this.UnitPriceDiscountHighPrecision);
            this.SetParamSimple(map, prefix + "AmountUnit", this.AmountUnit);
        }
    }
}

