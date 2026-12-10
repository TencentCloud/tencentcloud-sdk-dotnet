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

namespace TencentCloud.Partners.V20180321.Models
{
    using System.Collections.Generic;

    public class DealPriceDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 子订单号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DealName")]
        public string DealName{ get; set; }

        /// <summary>
        /// 订单归属人uin（代客uin）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// 子产品价格详情列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProductPriceDetail")]
        public SubProductPriceDetail[] SubProductPriceDetail{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DealName", this.DealName);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamArrayObj(map, prefix + "SubProductPriceDetail.", this.SubProductPriceDetail);
        }
    }
}

