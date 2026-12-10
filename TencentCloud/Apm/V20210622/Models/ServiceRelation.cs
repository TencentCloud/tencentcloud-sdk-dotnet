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

namespace TencentCloud.Apm.V20210622.Models
{
    using System.Collections.Generic;

    public class ServiceRelation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// 上游应用集合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamServices")]
        public string[] UpstreamServices{ get; set; }

        /// <summary>
        /// 下游应用集合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DownstreamServices")]
        public string[] DownstreamServices{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamArraySimple(map, prefix + "UpstreamServices.", this.UpstreamServices);
            this.SetParamArraySimple(map, prefix + "DownstreamServices.", this.DownstreamServices);
        }
    }
}

