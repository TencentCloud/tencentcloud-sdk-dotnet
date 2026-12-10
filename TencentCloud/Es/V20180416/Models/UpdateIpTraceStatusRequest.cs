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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class UpdateIpTraceStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群ID。该字段为必填字段。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>IP溯源配置开关。该字段为必填字段。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenIpTrace")]
        public bool? OpenIpTrace{ get; set; }

        /// <summary>
        /// <p>IP溯源开启持续时间，单位：秒。该字段为必填字段。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DurationTime")]
        public long? DurationTime{ get; set; }

        /// <summary>
        /// <p>IP溯源配置。该字段为必填字段。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpTraceConfig")]
        public IpTraceConfig IpTraceConfig{ get; set; }

        /// <summary>
        /// <p>是否过滤kibana节点IP。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterKibanaIp")]
        public bool? FilterKibanaIp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "OpenIpTrace", this.OpenIpTrace);
            this.SetParamSimple(map, prefix + "DurationTime", this.DurationTime);
            this.SetParamObj(map, prefix + "IpTraceConfig.", this.IpTraceConfig);
            this.SetParamSimple(map, prefix + "FilterKibanaIp", this.FilterKibanaIp);
        }
    }
}

