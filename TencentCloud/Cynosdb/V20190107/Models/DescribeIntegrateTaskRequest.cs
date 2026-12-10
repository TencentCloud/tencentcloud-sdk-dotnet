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

    public class DescribeIntegrateTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 大订单id，大订单id和子订单id必须二选一
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BigDealId")]
        public string BigDealId{ get; set; }

        /// <summary>
        /// 订单列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DealNames")]
        public string[] DealNames{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BigDealId", this.BigDealId);
            this.SetParamArraySimple(map, prefix + "DealNames.", this.DealNames);
        }
    }
}

