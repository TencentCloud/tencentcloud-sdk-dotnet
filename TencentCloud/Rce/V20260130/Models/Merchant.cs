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

namespace TencentCloud.Rce.V20260130.Models
{
    using System.Collections.Generic;

    public class Merchant : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>商家ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MerchantId")]
        public string MerchantId{ get; set; }

        /// <summary>
        /// <p>商家名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>商家的注册时间</p><p>参数格式：符合ISO 8601标准的带相对UTC时区偏移的毫秒级时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegisterTime")]
        public string RegisterTime{ get; set; }

        /// <summary>
        /// <p>商家类别代码</p><p>参数格式：符合ISO 18245标准的4位编号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// <p>商家电话</p><p>参数格式：符合E.164标准的带“+”、地区编码和号码的格式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Phone")]
        public string Phone{ get; set; }

        /// <summary>
        /// <p>商家邮件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// <p>商家店铺网址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URL")]
        public string URL{ get; set; }

        /// <summary>
        /// <p>商家地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public Address Address{ get; set; }

        /// <summary>
        /// <p>商家等级</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

        /// <summary>
        /// <p>经营类型</p><p>枚举值：</p><ul><li>person： 个人</li><li>company： 企业</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessType")]
        public string BusinessType{ get; set; }

        /// <summary>
        /// <p>商家在售商品数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GoodsQuantity")]
        public long? GoodsQuantity{ get; set; }

        /// <summary>
        /// <p>商家历史销售数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HistoricSalesQuantity")]
        public long? HistoricSalesQuantity{ get; set; }

        /// <summary>
        /// <p>商家历史销售总额</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HistoricSalesAmount")]
        public Amount HistoricSalesAmount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MerchantId", this.MerchantId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "RegisterTime", this.RegisterTime);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "Phone", this.Phone);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "URL", this.URL);
            this.SetParamObj(map, prefix + "Address.", this.Address);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "BusinessType", this.BusinessType);
            this.SetParamSimple(map, prefix + "GoodsQuantity", this.GoodsQuantity);
            this.SetParamSimple(map, prefix + "HistoricSalesQuantity", this.HistoricSalesQuantity);
            this.SetParamObj(map, prefix + "HistoricSalesAmount.", this.HistoricSalesAmount);
        }
    }
}

