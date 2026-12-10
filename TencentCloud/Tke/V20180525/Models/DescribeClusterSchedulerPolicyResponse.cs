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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class DescribeClusterSchedulerPolicyResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>调度策略json字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Policy")]
        public string Policy{ get; set; }

        /// <summary>
        /// <p>SchedulerPolicy配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchedulerPolicyConfig")]
        public SchedulerPolicyConfig[] SchedulerPolicyConfig{ get; set; }

        /// <summary>
        /// <p>客户端连接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientConnection")]
        public ClientConnection ClientConnection{ get; set; }

        /// <summary>
        /// <p>扩展调度器</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extenders")]
        public Extenders[] Extenders{ get; set; }

        /// <summary>
        /// <p>高性能模式</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighPerformance")]
        public bool? HighPerformance{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Policy", this.Policy);
            this.SetParamArrayObj(map, prefix + "SchedulerPolicyConfig.", this.SchedulerPolicyConfig);
            this.SetParamObj(map, prefix + "ClientConnection.", this.ClientConnection);
            this.SetParamArrayObj(map, prefix + "Extenders.", this.Extenders);
            this.SetParamSimple(map, prefix + "HighPerformance", this.HighPerformance);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

