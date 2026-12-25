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

    public class InstanceConcurrencyConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否开启智能动态并发</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DynamicEnabled")]
        public string DynamicEnabled{ get; set; }

        /// <summary>
        /// <p>单实例并发数最大值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConcurrency")]
        public ulong? MaxConcurrency{ get; set; }

        /// <summary>
        /// <p>安全隔离开关</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIsolationEnabled")]
        public string InstanceIsolationEnabled{ get; set; }

        /// <summary>
        /// <p>基于会话：Session-Based ， 或者基于请求：Request-Based，二选一</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>动态并发参数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MixNodeConfig")]
        public MixNodeConfig[] MixNodeConfig{ get; set; }

        /// <summary>
        /// <p>会话配置参数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionConfig")]
        public SessionConfig SessionConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DynamicEnabled", this.DynamicEnabled);
            this.SetParamSimple(map, prefix + "MaxConcurrency", this.MaxConcurrency);
            this.SetParamSimple(map, prefix + "InstanceIsolationEnabled", this.InstanceIsolationEnabled);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "MixNodeConfig.", this.MixNodeConfig);
            this.SetParamObj(map, prefix + "SessionConfig.", this.SessionConfig);
        }
    }
}

