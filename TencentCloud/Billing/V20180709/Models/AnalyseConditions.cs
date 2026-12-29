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

    public class AnalyseConditions : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>产品名称代码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessCodes")]
        public string BusinessCodes{ get; set; }

        /// <summary>
        /// <p>子产品名称代码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductCodes")]
        public string ProductCodes{ get; set; }

        /// <summary>
        /// <p>组件类型代码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentCode")]
        public string ComponentCode{ get; set; }

        /// <summary>
        /// <p>可用区ID:资源所属可用区 ID</p><p>可通过控制台「地域与可用区」页面获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneIds")]
        public string ZoneIds{ get; set; }

        /// <summary>
        /// <p>地域 ID:资源所属地域 ID</p><p>可通过查询接口DescribeBillDetail的RegionId字段获取或控制台「地域与可用区」页面获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionIds")]
        public string RegionIds{ get; set; }

        /// <summary>
        /// <p>项目ID:资源所属项目ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectIds")]
        public string ProjectIds{ get; set; }

        /// <summary>
        /// <p>计费模式 prePay(表示包年包月)/postPay(表示按量计费)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayModes")]
        public string PayModes{ get; set; }

        /// <summary>
        /// <p>交易类型，查询交易类型（请使用交易类型code入参）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionTypes")]
        public string ActionTypes{ get; set; }

        /// <summary>
        /// <p>分账标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string Tags{ get; set; }

        /// <summary>
        /// <p>费用类型，查询费用类型（请使用费用类型code入参）入参枚举如下</p><p>枚举值：</p><ul><li>cashPayAmount： 现金</li><li>incentivePayAmount： 赠送金</li><li>voucherPayAmount： 优惠券</li><li>transferPayAmount： 分成金</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FeeType")]
        public string FeeType{ get; set; }

        /// <summary>
        /// <p>查询成本分析数据的用户UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayerUins")]
        public string PayerUins{ get; set; }

        /// <summary>
        /// <p>使用资源的用户UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUins")]
        public string OwnerUins{ get; set; }

        /// <summary>
        /// <p>消耗类型，查询消耗类型（请使用消耗类型code入参）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumptionTypes")]
        public string ConsumptionTypes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BusinessCodes", this.BusinessCodes);
            this.SetParamSimple(map, prefix + "ProductCodes", this.ProductCodes);
            this.SetParamSimple(map, prefix + "ComponentCode", this.ComponentCode);
            this.SetParamSimple(map, prefix + "ZoneIds", this.ZoneIds);
            this.SetParamSimple(map, prefix + "RegionIds", this.RegionIds);
            this.SetParamSimple(map, prefix + "ProjectIds", this.ProjectIds);
            this.SetParamSimple(map, prefix + "PayModes", this.PayModes);
            this.SetParamSimple(map, prefix + "ActionTypes", this.ActionTypes);
            this.SetParamSimple(map, prefix + "Tags", this.Tags);
            this.SetParamSimple(map, prefix + "FeeType", this.FeeType);
            this.SetParamSimple(map, prefix + "PayerUins", this.PayerUins);
            this.SetParamSimple(map, prefix + "OwnerUins", this.OwnerUins);
            this.SetParamSimple(map, prefix + "ConsumptionTypes", this.ConsumptionTypes);
        }
    }
}

