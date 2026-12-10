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

namespace TencentCloud.Svp.V20240125.Models
{
    using System.Collections.Generic;

    public class SavingPlanDeductDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 账号id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// 账号名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUinName")]
        public string OwnerUinName{ get; set; }

        /// <summary>
        /// 抵扣账号id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayerUin")]
        public string PayerUin{ get; set; }

        /// <summary>
        /// 抵扣账号名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayerUinName")]
        public string PayerUinName{ get; set; }

        /// <summary>
        /// 节省计划资源id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpId")]
        public string SpId{ get; set; }

        /// <summary>
        /// 产品编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductCode")]
        public string ProductCode{ get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// 子产品编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProductCode")]
        public string SubProductCode{ get; set; }

        /// <summary>
        /// 子产品名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProductName")]
        public string SubProductName{ get; set; }

        /// <summary>
        /// 交易ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutTradeNo")]
        public string OutTradeNo{ get; set; }

        /// <summary>
        /// 地域id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public long? RegionId{ get; set; }

        /// <summary>
        /// 地域名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// 地区id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public long? ZoneId{ get; set; }

        /// <summary>
        /// 地区名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneName")]
        public string ZoneName{ get; set; }

        /// <summary>
        /// 开始使用时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpStartTime")]
        public string SpStartTime{ get; set; }

        /// <summary>
        /// 结束使用时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpEndTime")]
        public string SpEndTime{ get; set; }

        /// <summary>
        /// 折扣时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeductTime")]
        public string DeductTime{ get; set; }

        /// <summary>
        /// 抵扣金额，单位分
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeductAmount")]
        public string DeductAmount{ get; set; }

        /// <summary>
        /// 抵扣折扣率
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeductDiscount")]
        public string DeductDiscount{ get; set; }

        /// <summary>
        /// 抵扣比率
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeductRate")]
        public string DeductRate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "OwnerUinName", this.OwnerUinName);
            this.SetParamSimple(map, prefix + "PayerUin", this.PayerUin);
            this.SetParamSimple(map, prefix + "PayerUinName", this.PayerUinName);
            this.SetParamSimple(map, prefix + "SpId", this.SpId);
            this.SetParamSimple(map, prefix + "ProductCode", this.ProductCode);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "SubProductCode", this.SubProductCode);
            this.SetParamSimple(map, prefix + "SubProductName", this.SubProductName);
            this.SetParamSimple(map, prefix + "OutTradeNo", this.OutTradeNo);
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "ZoneName", this.ZoneName);
            this.SetParamSimple(map, prefix + "SpStartTime", this.SpStartTime);
            this.SetParamSimple(map, prefix + "SpEndTime", this.SpEndTime);
            this.SetParamSimple(map, prefix + "DeductTime", this.DeductTime);
            this.SetParamSimple(map, prefix + "DeductAmount", this.DeductAmount);
            this.SetParamSimple(map, prefix + "DeductDiscount", this.DeductDiscount);
            this.SetParamSimple(map, prefix + "DeductRate", this.DeductRate);
        }
    }
}

