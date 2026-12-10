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

    public class DescribeAgentDealsPriceDetailByDealNameRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 下单年份（订单创建时间归属年份）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DealCreatYear")]
        public ulong? DealCreatYear{ get; set; }

        /// <summary>
        /// 子订单号，每个请求最多查询100条
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DealNames")]
        public string[] DealNames{ get; set; }

        /// <summary>
        /// 订单归属代客uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DealCreatYear", this.DealCreatYear);
            this.SetParamArraySimple(map, prefix + "DealNames.", this.DealNames);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
        }
    }
}

