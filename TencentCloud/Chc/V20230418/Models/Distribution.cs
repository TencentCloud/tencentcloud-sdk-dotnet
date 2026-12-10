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

namespace TencentCloud.Chc.V20230418.Models
{
    using System.Collections.Generic;

    public class Distribution : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 机架编号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RackNumber")]
        public string RackNumber{ get; set; }

        /// <summary>
        /// 机架的用量分布
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RackUsageSet")]
        public RackUsage[] RackUsageSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RackNumber", this.RackNumber);
            this.SetParamArrayObj(map, prefix + "RackUsageSet.", this.RackUsageSet);
        }
    }
}

