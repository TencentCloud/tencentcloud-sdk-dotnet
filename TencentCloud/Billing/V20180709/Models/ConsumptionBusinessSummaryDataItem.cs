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

namespace TencentCloud.Billing.V20180709.Models
{
    using System.Collections.Generic;

    public class ConsumptionBusinessSummaryDataItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>产品名称代码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessCode")]
        public string BusinessCode{ get; set; }

        /// <summary>
        /// <p>产品名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessCodeName")]
        public string BusinessCodeName{ get; set; }

        /// <summary>
        /// <p>折后总价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealTotalCost")]
        public string RealTotalCost{ get; set; }

        /// <summary>
        /// <p>费用趋势</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Trend")]
        public ConsumptionSummaryTrend Trend{ get; set; }

        /// <summary>
        /// <p>现金</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CashPayAmount")]
        public string CashPayAmount{ get; set; }

        /// <summary>
        /// <p>赠送金</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncentivePayAmount")]
        public string IncentivePayAmount{ get; set; }

        /// <summary>
        /// <p>代金券</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoucherPayAmount")]
        public string VoucherPayAmount{ get; set; }

        /// <summary>
        /// <p>分成金</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransferPayAmount")]
        public string TransferPayAmount{ get; set; }

        /// <summary>
        /// <p>地域名称（仅在地域汇总中展示）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// <p>待分摊金额</p><p>剩余待分摊的折后总金额</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LeftRealTotalCost")]
        public string LeftRealTotalCost{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BusinessCode", this.BusinessCode);
            this.SetParamSimple(map, prefix + "BusinessCodeName", this.BusinessCodeName);
            this.SetParamSimple(map, prefix + "RealTotalCost", this.RealTotalCost);
            this.SetParamObj(map, prefix + "Trend.", this.Trend);
            this.SetParamSimple(map, prefix + "CashPayAmount", this.CashPayAmount);
            this.SetParamSimple(map, prefix + "IncentivePayAmount", this.IncentivePayAmount);
            this.SetParamSimple(map, prefix + "VoucherPayAmount", this.VoucherPayAmount);
            this.SetParamSimple(map, prefix + "TransferPayAmount", this.TransferPayAmount);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamSimple(map, prefix + "LeftRealTotalCost", this.LeftRealTotalCost);
        }
    }
}

