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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class CurveDataItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>资源id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceID")]
        public string ResourceID{ get; set; }

        /// <summary>
        /// <p>子资源id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubresourceID")]
        public string SubresourceID{ get; set; }

        /// <summary>
        /// <p>监控曲线数值列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Values")]
        public float?[] Values{ get; set; }

        /// <summary>
        /// <p>监控曲线对应的时间戳列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public long?[] Time{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceID", this.ResourceID);
            this.SetParamSimple(map, prefix + "SubresourceID", this.SubresourceID);
            this.SetParamArraySimple(map, prefix + "Values.", this.Values);
            this.SetParamArraySimple(map, prefix + "Time.", this.Time);
        }
    }
}

