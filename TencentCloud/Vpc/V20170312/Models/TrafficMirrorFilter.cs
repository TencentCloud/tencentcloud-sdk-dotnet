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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class TrafficMirrorFilter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 过滤规则的源网段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcNet")]
        public string SrcNet{ get; set; }

        /// <summary>
        /// 过滤规则的目的网段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstNet")]
        public string DstNet{ get; set; }

        /// <summary>
        /// 过滤规则的协议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// 过滤规则的源端口，默认值1-65535
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcPort")]
        public string SrcPort{ get; set; }

        /// <summary>
        /// 过滤规则的目的端口，默认值1-65535
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstPort")]
        public string DstPort{ get; set; }

        /// <summary>
        /// 流量镜像过滤规则唯一ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficMirrorFilterRuleId")]
        public string TrafficMirrorFilterRuleId{ get; set; }

        /// <summary>
        /// 流量镜像过滤规则优先级。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public ulong? Priority{ get; set; }

        /// <summary>
        /// 流量镜像过滤规则策略，支持类型："ACCEPT", "DROP"。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// 流量镜像过滤规则描述。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SrcNet", this.SrcNet);
            this.SetParamSimple(map, prefix + "DstNet", this.DstNet);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "SrcPort", this.SrcPort);
            this.SetParamSimple(map, prefix + "DstPort", this.DstPort);
            this.SetParamSimple(map, prefix + "TrafficMirrorFilterRuleId", this.TrafficMirrorFilterRuleId);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
        }
    }
}

