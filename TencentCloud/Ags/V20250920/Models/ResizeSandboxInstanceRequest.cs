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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class ResizeSandboxInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>待变配的自定义沙箱实例 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>主容器的目标规格。需同时指定 CPU 和内存。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resources")]
        public ResizeResources Resources{ get; set; }

        /// <summary>
        /// <p>是否保留进程内存。当前仅支持传入 false，运行中的实例会重启，进程内存不会保留。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreserveMemory")]
        public bool? PreserveMemory{ get; set; }

        /// <summary>
        /// <p>用于保证请求幂等性的客户端令牌，区分大小写，最长 64 个字符。重试同一请求时请保持令牌和请求参数不变。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientToken")]
        public string ClientToken{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamObj(map, prefix + "Resources.", this.Resources);
            this.SetParamSimple(map, prefix + "PreserveMemory", this.PreserveMemory);
            this.SetParamSimple(map, prefix + "ClientToken", this.ClientToken);
        }
    }
}

