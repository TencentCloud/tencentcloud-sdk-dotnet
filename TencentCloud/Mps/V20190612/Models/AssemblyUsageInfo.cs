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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class AssemblyUsageInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 频道线性组装用量明细
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssemblyUsageDetails")]
        public AssemblyUsageDetail[] AssemblyUsageDetails{ get; set; }

        /// <summary>
        /// Basic频道类型总时长
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SumBasicChannelDuration")]
        public long? SumBasicChannelDuration{ get; set; }

        /// <summary>
        /// Standard频道类型总时长
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SumStandardChannelDuration")]
        public long? SumStandardChannelDuration{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "AssemblyUsageDetails.", this.AssemblyUsageDetails);
            this.SetParamSimple(map, prefix + "SumBasicChannelDuration", this.SumBasicChannelDuration);
            this.SetParamSimple(map, prefix + "SumStandardChannelDuration", this.SumStandardChannelDuration);
        }
    }
}

