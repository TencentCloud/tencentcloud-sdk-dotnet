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

namespace TencentCloud.Hai.V20230812.Models
{
    using System.Collections.Generic;

    public class ItemPriceDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 实例价格详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstancePrice")]
        public ItemPrice InstancePrice{ get; set; }

        /// <summary>
        /// 磁盘价格详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudDiskPrice")]
        public ItemPrice CloudDiskPrice{ get; set; }

        /// <summary>
        /// 该实例的总价钱
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTotalPrice")]
        public ItemPrice InstanceTotalPrice{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamObj(map, prefix + "InstancePrice.", this.InstancePrice);
            this.SetParamObj(map, prefix + "CloudDiskPrice.", this.CloudDiskPrice);
            this.SetParamObj(map, prefix + "InstanceTotalPrice.", this.InstanceTotalPrice);
        }
    }
}

